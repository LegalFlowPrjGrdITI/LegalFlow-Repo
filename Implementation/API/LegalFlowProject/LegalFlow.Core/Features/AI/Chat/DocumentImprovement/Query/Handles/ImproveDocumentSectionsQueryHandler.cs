using LegalFlow.Core.Features.AI.Chat.DocumentImprovement.Command.Models;
using LegalFlow.Infrastructure.AI.Qdrant.Constants;
using LegalFlow.Infrastructure.AI.Qdrant.QdrantFilters;
using LegalFlow.Infrastructure.AI.Results;

namespace LegalFlow.Core.Features.AI.Chat.DocumentImprovement.Command.Handlers;

public class ImproveDocumentSectionsQueryHandler : ResponseHandler,
    IRequestHandler<ImproveDocumentSectionsQuery, Response<DocumentImprovementResponseDTO>>
{
    #region Fields
    private readonly IAIManager _aiManager;
    private readonly IEmbedding _embedding;
    private const string CollectionName = QdrantCollections.LegalDocuments;

    #endregion

    #region Constructors
    public ImproveDocumentSectionsQueryHandler(
        IStringLocalizer<SharedResources> stringLocalizer,
        IAIManager aiManager,
        IEmbedding embedding) : base(stringLocalizer)
    {
        _aiManager = aiManager;
        _embedding = embedding;
    }
    #endregion

    #region Handle Functions
    public async Task<Response<DocumentImprovementResponseDTO>> Handle(
      ImproveDocumentSectionsQuery request,
      CancellationToken cancellationToken)
    {
        var qdrantFilter = QdrantFilterBuilder.Build(request.Filters);

        var sectionResults = await Task.WhenAll(
            request.Sections.Select(async section =>
            {
                var fieldResults = await Task.WhenAll(
                    section.SectionDatas.Select(async field =>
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

                        // Clean text
                        var cleanValue = _aiManager.TextCleaner.Clean(field.Value);

                        // Embedding
                        var vector = await _embedding.GetEmbeddingsAsync(cleanValue);

                        // Vector Search
                        var searchResult = await _aiManager.QdrantIndexer.SearchAsync(
                            collectionName: CollectionName,
                            vector: vector,
                            filters: qdrantFilter,
                            topKPerSection: request.TopKPerSection);

                        var contextChunks = searchResult
                            .Select(x => x.Text)
                            .ToList();

                        // LLM Improvement
                        var suggestion = await _aiManager.LLModel.SuggestSectionImprovementAsync(
                            sectionTitle: field.Key,
                            originalText: field.Value,
                            context: contextChunks);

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
                    SectionName = section.SectionName,
                    Fields = fieldResults.ToList()
                };
            }));

        var response = new DocumentImprovementResponseDTO
        {
            Sections = sectionResults.ToList()
        };

        return Success(response, null, "Success");
    }

    #endregion
}