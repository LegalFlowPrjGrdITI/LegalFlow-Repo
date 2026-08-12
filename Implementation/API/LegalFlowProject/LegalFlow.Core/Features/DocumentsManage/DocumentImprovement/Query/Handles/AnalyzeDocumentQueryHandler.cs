using global::LegalFlow.Core.Features.DocumentsManage.DocumentImprovement.Query.Models;
using global::LegalFlow.Infrastructure.AI.Constants;
using LegalFlow.Core.Features.AI.Structering.Queries.Models;


namespace LegalFlow.Core.Features.DocumentsManage.DocumentImprovement.Query.Handles;

public class AnalyzeDocumentQueryHandler : ResponseHandler,
    IRequestHandler<DocumentAnalysisQuery, Response<DocumentAnalysisResultDTO>>
{
    #region Fields
    private readonly IAIManager _aiManager;
    private readonly IMediator _mediator;
    private readonly IEmbedding _embedding;
    private const float Threshold = 0.45f;
    private int TopK = 3;

    #endregion

    #region Constructors
    public AnalyzeDocumentQueryHandler(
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
    public async Task<Response<DocumentAnalysisResultDTO>> Handle(
        DocumentAnalysisQuery request,
        CancellationToken cancellationToken)
    {
        try
        {
            var DocumentText = (await _mediator.Send(new OCRExtractFileTextQuery(request.FormFile))).Data.Text;
            if (string.IsNullOrWhiteSpace(DocumentText))
            {
                return BadRequest<DocumentAnalysisResultDTO>("نص المستند مطلوب للتحليل.");
            }

            var userId = (await _mediator.Send(new GetUserIdQuery(), cancellationToken)).Data;

            // 1. البحث عن المواد والقوانين المرجعية من Qdrant عبر الـ Vector Search
            var supportingChunks = await ExecuteQdrantSearchAsync(
                categoryId: request.CategoryId,
                documentText: DocumentText,
                lawyerPrompt: request.LawyerPrompt,
                userId: userId,
                topK: TopK);

            // 2. تفعيل الـ LLM Agent لتحليل الثغرات بالاستناد للـ Qdrant Context والـ Prompt
            var analysisResult = await _aiManager.LLModel.AnalyzeDocumentFlawsAsync(
                documentText: DocumentText,
                lawyerPrompt: request.LawyerPrompt,
                context: supportingChunks);

            // 3. إضافة الأسانيد القانونية المسترجعة للنتيجة
            analysisResult.SupportingChunks = supportingChunks;

            return Success(analysisResult, null, "تم تحليل المستند بنجاح");
        }
        catch (Exception ex)
        {
            return BadRequest<DocumentAnalysisResultDTO>(ex.Message);
        }
    }
    #endregion

    #region Helpers
    private async Task<List<string>> ExecuteQdrantSearchAsync(
        Guid categoryId,
        string documentText,
        string lawyerPrompt,
        Guid userId,
        int topK)
    {
        var cleanValue = _aiManager.TextCleaner.Clean($"{lawyerPrompt} {documentText}");

        var vector = await _embedding.GetEmbeddingsAsync(cleanValue);

        var stringCategoryId = categoryId.ToString().ToLower();
        var stringUserId = userId.ToString().ToLower();

        var searches = new List<CollectionSearchDTO>();

        // 1. إضافة كولكشن Admin (بحث قانوني عام)
        if (categoryId != Guid.Empty)
        {
            searches.Add(new CollectionSearchDTO
            {
                CollectionName = QdrantCollections.Admin,
                Filter = QdrantFilterBuilder.Build(new List<FilterItemDTO>
                {
                    new() { Key = PayloadKeys.CategroyId, Value = stringCategoryId }
                })
            });
        }
        else
        {
            searches.Add(new CollectionSearchDTO { CollectionName = QdrantCollections.Admin });
        }

        // 2. إضافة كولكشن Lawyer (مستندات وسوابق المحامي الخاصة)
        if (userId != Guid.Empty)
        {
            var lawyerFilters = new List<FilterItemDTO>
            {
                new() { Key = PayloadKeys.LawyerId, Value = stringUserId }
            };

            if (categoryId != Guid.Empty)
            {
                lawyerFilters.Add(new() { Key = PayloadKeys.CategroyId, Value = stringCategoryId });
            }

            searches.Add(new CollectionSearchDTO
            {
                CollectionName = QdrantCollections.Lawyer,
                Filter = QdrantFilterBuilder.Build(lawyerFilters)
            });
        }

        var searchRequest = new SearchRequestDTO
        {
            Vector = vector,
            TopKPerSection = topK,
            Collections = searches
        };

        var searchResult = await _aiManager.QdrantIndexer.SearchAsync(searchRequest);

        if (searchResult == null || !searchResult.Any())
        {
            return new List<string>();
        }

        return searchResult
            .Where(x => x.Score >= Threshold)
            .OrderByDescending(x => x.Score)
            .Select(x => x.Text)
            .Where(t => !string.IsNullOrWhiteSpace(t))
            .Distinct()
            .Take(topK)
            .ToList();
    }
    #endregion
}