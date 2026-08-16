
using LegalFlow.Core.Features.Documents.Queries.Results;
using LegalFlow.Core.Features.DocumentsManage.DocumentImprovement.Command.DTOs;
using LegalFlow.Core.Features.DocumentsManage.DocumentImprovement.Query.Models;
using LegalFlow.Infrastructure.AI.Constants;
using Microsoft.Extensions.Logging;
using Qdrant.Client;
using Qdrant.Client.Grpc;

namespace LegalFlow.Core.Features.DocumentsManage.DocumentImprovement.Query.Handles;

public class SearchCasesQueryHandler : ResponseHandler,
    IRequestHandler<SearchCasesQuery, Response<List<CaseSearchResultDto>>>,
    IRequestHandler<SearchDocumentsQuery, Response<PagedResult<CaseDocumentResponse>>>
{
    private readonly AppDbContext _context;
    private readonly IMediator _mediator;
    private readonly IAIManager _aIManager;
    private readonly QdrantClient _qdrantClient;
    private readonly ILogger<SearchCasesQueryHandler> _logger;

    public SearchCasesQueryHandler(
        IStringLocalizer<SharedResources> stringLocalizer,
        AppDbContext context,
        IAIManager embeddingService,
        QdrantClient qdrantClient,
        ILogger<SearchCasesQueryHandler> logger,
        IMediator mediator) : base(stringLocalizer)
    {
        _context = context;
        _aIManager = embeddingService;
        _qdrantClient = qdrantClient;
        _logger = logger;
        _mediator = mediator;
    }

    public async Task<Response<List<CaseSearchResultDto>>> Handle(SearchCasesQuery request, CancellationToken cancellationToken)
    {
        var UserId = (await _mediator.Send(new GetUserIdQuery())).Data;

        if (string.IsNullOrWhiteSpace(request.QueryText))
            return Success(new List<CaseSearchResultDto>(), "نص البحث فارغ");

        // 1. Convert user's query text into an Embedding Vector
        var queryVector = await _aIManager.Embedding.GetEmbeddingsAsync(request.QueryText);

        // 2. Build filter condition: Match LawyerId to secure multi-tenancy data
        var filter = new Filter();
        filter.Must.Add(Conditions.MatchKeyword(PayloadKeys.LawyerId, UserId.ToString()));


        // 3. Search Qdrant vector database
        var searchResults = await _qdrantClient.SearchAsync(
            collectionName: "lawyer-client-documents",
            vector: queryVector,
            filter: filter,
            scoreThreshold: 0/*request.MinimumScore*/,
            limit: (ulong)(request.Limit * 3), // Fetch additional matches to account for grouping
            cancellationToken: cancellationToken
        );

        if (!searchResults.Any())
            return Success(new List<CaseSearchResultDto>(), "لم يتم العثور على قضايا مطابقة");

        // 4. Group matches by CaseId to eliminate duplicates (pick highest score match per case)
        var groupedMatches = searchResults
            .Where(r => r.Payload.ContainsKey(PayloadKeys.CaseId))
            .GroupBy(r => Guid.Parse(r.Payload[PayloadKeys.CaseId].StringValue))
            .Select(g => new
            {
                CaseId = g.Key,
                BestMatch = g.OrderByDescending(x => x.Score).First()
            })
            .Take(request.Limit)
            .ToList();

        var caseIds = groupedMatches.Select(m => m.CaseId).ToList();

        // 5. Hydrate case metadata from relational database (SQL Server)
        var casesDb = await _context.Cases
            .Include(c => c.Court)
            .Where(c => caseIds.Contains(c.Id))
            .ToDictionaryAsync(c => c.Id, cancellationToken);

        // 6. Map to DTO output
        var finalResult = new List<CaseSearchResultDto>();

        foreach (var match in groupedMatches)
        {
            if (!casesDb.TryGetValue(match.CaseId, out var caseEntity))
                continue;

            var payload = match.BestMatch.Payload;

            finalResult.Add(new CaseSearchResultDto
            {
                CaseId = caseEntity.Id,
                CaseNumber = caseEntity.Number,
                CaseTitle = caseEntity.Title,
                CaseStatus = caseEntity.Status.ToString(),
                CourtName = caseEntity.Court?.Name ?? "غير محدد",
                MatchingScore = Math.Round(match.BestMatch.Score * 100, 2), // Percentage score
                MatchedSnippet = payload.ContainsKey(PayloadKeys.TextContent) ? payload[PayloadKeys.TextContent].StringValue : string.Empty,
                MatchedSourceType = payload.ContainsKey(PayloadKeys.TextType) ? payload[PayloadKeys.TextType].StringValue : "CaseSummary"
            });
        }

        return Success(finalResult, "تم جلب قضايا البحث بنجاح");
    }

    public async Task<Response<PagedResult<CaseDocumentResponse>>> Handle(SearchDocumentsQuery request, CancellationToken cancellationToken)
    {
        // جلب معرف المحامي لضمان أمان البيانات (Multi-tenancy)
        var userId = (await _mediator.Send(new GetUserIdQuery(), cancellationToken)).Data;

        if (string.IsNullOrWhiteSpace(request.QueryText))
            return Success(new PagedResult<CaseDocumentResponse>(new List<CaseDocumentResponse>(), 0, request.PageNumber, request.PageSize), "نص البحث فارغ");

        // 1. تحويل نص البحث إلى Vector Embedding
        var queryVector = await _aIManager.Embedding.GetEmbeddingsAsync(request.QueryText);

        // 2. تصفية البيانات في Qdrant حسب المحامي
        var filter = new Filter();
        filter.Must.Add(Conditions.MatchKeyword(PayloadKeys.LawyerId, userId.ToString()));

        // 3. البحث في قاعدة بيانات Qdrant Vector DB
        // نحدد حد أقصى للبحث لاستخراج كافة المستندات المطابقة وحساب العدد الكلي
        var searchResults = await _qdrantClient.SearchAsync(
            collectionName: "lawyer-client-documents",
            vector: queryVector,
            filter: filter,
            scoreThreshold: 0,
            limit: 1000, // حد أقصى لجلب جميع النتائج الممكنة لتطبيق الترقيم بدقة
            cancellationToken: cancellationToken
        );

        if (!searchResults.Any())
            return Success(new PagedResult<CaseDocumentResponse>(new List<CaseDocumentResponse>(), 0, request.PageNumber, request.PageSize), "لم يتم العثور على مستندات مطابقة");

        // 4. تجميع النتائج حسب DocumentId لأخذ أفضل نتيجة مطابقة لكل مستند
        var allGroupedMatches = searchResults
            .Where(r => r.Payload.ContainsKey(PayloadKeys.DocumentId))
            .GroupBy(r => Guid.Parse(r.Payload[PayloadKeys.DocumentId].StringValue))
            .Select(g => new
            {
                DocumentId = g.Key,
                BestMatch = g.OrderByDescending(x => x.Score).First()
            })
            .OrderByDescending(x => x.BestMatch.Score)
            .ToList();

        // 5. حساب الإحصائيات الخاصة بالـ Pagination
        var totalCount = allGroupedMatches.Count;

        // تطبيق الترقيم (Skip & Take)
        var pagedMatches = allGroupedMatches
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToList();

        var documentIds = pagedMatches.Select(m => m.DocumentId).ToList();

        // 6. جلب بيانات المستندات لصفحة البحث الحالية فقط من SQL Server
        var documentsDb = await _context.Documents
            .Include(d => d.Case)
            .Include(d => d.DocumentCategory)
            .Where(d => documentIds.Contains(d.Id))
            .ToDictionaryAsync(d => d.Id, cancellationToken);

        // 7. تحويل وتعبئة النتائج إلى الـ DTO
        var items = new List<CaseDocumentResponse>();

        foreach (var match in pagedMatches)
        {
            if (!documentsDb.TryGetValue(match.DocumentId, out var docEntity))
                continue;

            items.Add(new CaseDocumentResponse
            {
                Id = docEntity.Id,
                FileName = docEntity.FileName ?? "مستند بدون اسم",
                Extention = docEntity.ContentType ?? string.Empty,
                FilePath = docEntity.FilePath ?? string.Empty,
                CaseName = docEntity.Case?.Title ?? docEntity.Case?.Number ?? "غير مرتبط بقضية",
                FileSize = docEntity.FileSize,
                DocumentCategoryName = docEntity.DocumentCategory?.Name,
                CreatedAt = docEntity.CreatedAt
            });
        }

        // 8. إنشاء كائن PagedResult وإرجاعه
        var pagedResult = new PagedResult<CaseDocumentResponse>(items, totalCount, request.PageNumber, request.PageSize);

        return Success(pagedResult, "تم جلب المستندات المطابقة بنجاح");
    }
}