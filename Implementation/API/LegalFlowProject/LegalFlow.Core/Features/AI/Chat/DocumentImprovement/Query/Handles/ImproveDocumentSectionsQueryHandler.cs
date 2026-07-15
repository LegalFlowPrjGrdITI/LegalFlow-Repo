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
    public async Task<Response<DocumentImprovementResponseDTO>> Handle(ImproveDocumentSectionsQuery request, CancellationToken cancellationToken)
    {
        try
        {
            var qdrantFilter = QdrantFilterBuilder.Build(request.Filters);

            var response = new DocumentImprovementResponseDTO();

            // ممكن تشغلهم بالتوازي عشان السرعة (خصوصًا لو عدد الأجزاء كبير
            var tasks = request.Sections.Select(async section =>
            {
                // فلترة النصوص الفاضية أو القصيرة جدًا (زي عنوان بس بدون محتوى
                if (string.IsNullOrWhiteSpace(section.Value))
                {
                    return new SectionImprovementResultDTO
                    {
                        Key = section.Key,
                        OriginalText = section.Value,
                        SuggestedText = section.Value,
                        SupportingChunks = new List<string>()
                    };
                }

                // 1) get embedding for value of section
                var cleanValue = _aiManager.TextCleaner.Clean(section.Value);
                var vector = await _embedding.GetEmbeddingsAsync(cleanValue);

                var searchResult = await _aiManager.QdrantIndexer.SearchAsync(
                    collectionName: CollectionName,
                    vector: vector,
                    filters: qdrantFilter,
                    topKPerSection: (long)request.TopKPerSection
                );

                var contextChunks = searchResult
                    .Select(p => p.Text)
                    .ToList();

                var suggestion = await _aiManager.LLModel.SuggestSectionImprovementAsync(
                    sectionTitle: section.Key,
                    originalText: section.Value,
                    context: contextChunks
                );

                return new SectionImprovementResultDTO
                {
                    Key = section.Key,
                    OriginalText = section.Value,
                    SuggestedText = suggestion,
                    SupportingChunks = contextChunks
                };
            });

            response.Sections = (await Task.WhenAll(tasks)).ToList();

            return Success(response, null, "Success");

        }
        catch (Exception)
        {

            throw;
        }
    }


    #endregion
}