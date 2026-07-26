using LegalFlow.Infrastructure.AI.Constants;
using LegalFlow.Infrastructure.AI.Helpers;

namespace LegalFlow.Core.Features.AI.Chat.DocumentImprovement.Command.Handlers;

// layer use this handler to improve generate document
public class ImproveDocumentSectionsQueryHandler : ResponseHandler,
    IRequestHandler<ImproveDocumentSectionsQuery, Response<DocumentImprovementResponseDTO>>
{
    #region Fields
    private readonly IAIManager _aiManager;
    private readonly IMediator _mediator;
    private readonly IEmbedding _embedding;
    private const float Threshold = 0.75f;

    #endregion

    #region Constructors
    public ImproveDocumentSectionsQueryHandler(
        IStringLocalizer<SharedResources> stringLocalizer,
        IAIManager aiManager,
        IEmbedding embedding,
        IMediator mediator) : base(stringLocalizer)
    {
        _aiManager = aiManager;
        _embedding = embedding;
        _mediator = mediator;
    }
    #endregion

    #region Handle Functions
    public async Task<Response<DocumentImprovementResponseDTO>> Handle(ImproveDocumentSectionsQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var userId = await _mediator.Send(new GetUserIdQuery());

            var qdrantFilter = QdrantFilterBuilder.Build(request.Filters);

            var sectionResults = await Task.WhenAll(
                request.Sections.Select(async section =>
                {
                    var fieldResults = await Task.WhenAll(
                        section.Fields.Select(async field =>
                        {
                            if (string.IsNullOrWhiteSpace(field.Value))
                            {
                                return new SectionImprovementResultDTO
                                {
                                    Key = field.Key,
                                    OriginalText = field.Value,
                                    SuggestedText = field.Value,
                                    SupportingChunks = new List<string>()
                                };
                            }

                            if (RagBypassFields.SimpleFields.Contains(field.Key))
                            {
                                var suggestionField =
                                    await _aiManager.LLModel.SuggestSectionImprovementAsync(
                                        sectionTitle: PromptFieldNames.ToArabic(field.Key),
                                        originalText: field.Value,
                                        context: []);

                                return new SectionImprovementResultDTO
                                {
                                    Key = field.Key,
                                    OriginalText = field.Value,
                                    SuggestedText = suggestionField,
                                    SupportingChunks = []
                                };
                            }


                            // Clean text
                            var cleanValue = _aiManager.TextCleaner.Clean(field.Value);

                            //retrievalQuery
                            var retrievalQuery = $"""
                                نوع المستند:
                                {section.Title}

                                اسم الحقل:
                                {PromptFieldNames.ToArabic(field.Key)}

                                القيمة الحالية:
                                {cleanValue}
                                """;


                            // Embedding
                            var vector = await _embedding.GetEmbeddingsAsync(retrievalQuery);

                            // Vector Search
                            var searches = new List<CollectionSearchDTO>{
                                new()
                                {
                                    CollectionName = QdrantCollections.Admin,
                                    Filter = null
                                },
                                new()
                                {
                                    CollectionName = QdrantCollections.Lawyer,
                                    Filter = QdrantFilterBuilder.Build(new List<FilterItemDTO>
                                    {
                                        new()
                                        {
                                            Key = PayloadKeys.LawyerId,
                                            Value = userId.ToString()
                                        }
                                    })
                                }
                            };

                            var searchRequest = new SearchRequestDTO
                            {
                                Vector = vector,
                                TopKPerSection = request.TopKPerSection,
                                Collections = searches
                            };

                            var searchResult = await _aiManager
                            .QdrantIndexer
                            .SearchAsync(searchRequest);

                            var contextChunks = searchResult
                                .Where(x => x.Score >= Threshold)
                                .OrderByDescending(x => x.Score)
                                .Select(x => x.Text)
                                .Distinct()
                                .Take(5)
                                .ToList();

                            // LLM Improvement
                            var suggestion =
                               await _aiManager.LLModel
                               .SuggestSectionImprovementAsync(
                                   sectionTitle: PromptFieldNames.ToArabic(field.Key),
                                   originalText: field.Value,
                                  context: contextChunks.Any()
                                  ? contextChunks : []);

                            Console.WriteLine("-------------");
                            Console.WriteLine(field.Key);
                            Console.WriteLine(contextChunks.Count());
                            Console.WriteLine("-------------");
                            return new SectionImprovementResultDTO
                            {
                                Key = field.Key,
                                OriginalText = field.Value,
                                SuggestedText = suggestion,
                                SupportingChunks = contextChunks
                            };
                        }));

                    return new DocumentSectionImprovementDTO
                    {
                        Title = section.Title,
                        Fields = fieldResults.ToList()
                    };
                }));

            var response = new DocumentImprovementResponseDTO
            {
                Sections = sectionResults.ToList()
            };

            return Success(response, null, "Success");

        }
        catch (Exception ex)
        {
            return BadRequest<DocumentImprovementResponseDTO>(ex.Message);

            throw;
        }
    }

    #endregion
}
