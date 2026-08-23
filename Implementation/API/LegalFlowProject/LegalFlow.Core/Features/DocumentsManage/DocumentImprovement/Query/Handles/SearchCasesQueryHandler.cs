
using LegalFlow.Core.Features.Documents.Queries.Results;
using LegalFlow.Core.Features.DocumentsManage.DocumentImprovement.Command.DTOs;
using LegalFlow.Core.Features.DocumentsManage.DocumentImprovement.Query.Models;
using LegalFlow.Entities.Helpers;
using LegalFlow.Infrastructure.AI.Constants;
using Microsoft.Extensions.Logging;
using Qdrant.Client;
using Qdrant.Client.Grpc;

namespace LegalFlow.Core.Features.DocumentsManage.DocumentImprovement.Query.Handles;

/// <summary>
/// بحث هجين (Hybrid Search): بيدمج نتيجتين
///   1) بحث دلالي (Vector) في Qdrant — بيفهم المعنى حتى لو الكلمات مختلفة.
///   2) بحث حرفي (Lexical) على بيانات SQL بعد تطبيع النص العربي — بيمسك
///      الأسماء الصريحة زي اسم المحكمة أو اسم القاضي أو رقم القضية.
///
/// البحث الدلالي لوحده كان بيضيّع المطابقات الحرفية (اسم محكمة وسط نص طويل
/// بيدي درجة تشابه منخفضة)، والحرفي لوحده بيفشل مع إعادة الصياغة.
/// دمج الاتنين هو اللي بيدي نتايج دقيقة.
/// </summary>
public class SearchCasesQueryHandler : ResponseHandler,
    IRequestHandler<SearchCasesQuery, Response<List<CaseSearchResultDto>>>,
    IRequestHandler<SearchDocumentsQuery, Response<PagedResult<CaseDocumentResponse>>>
{
    private const string CollectionName = "lawyer-client-documents";

    /// <summary>
    /// المطابقة الحرفية الكاملة بتاخد 0.95، والجزئية بتنزل بالتناسب لحد 0.55.
    /// النطاق ده فوق أغلب درجات الـ vector عشان الأسماء الصريحة تطلع الأول.
    /// </summary>
    private const double LexicalFloor = 0.55d;
    private const double LexicalCeiling = 0.95d;

    /// <summary>أقل نسبة كلمات لازم تتطابق عشان نعتبرها نتيجة حرفية.</summary>
    private const double MinimumLexicalRatio = 0.5d;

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

    // =====================================================================
    // بحث القضايا
    // =====================================================================
    public async Task<Response<List<CaseSearchResultDto>>> Handle(
        SearchCasesQuery request,
        CancellationToken cancellationToken)
    {
        var userId = (await _mediator.Send(new GetUserIdQuery(), cancellationToken)).Data;

        if (string.IsNullOrWhiteSpace(request.QueryText))
            return Success(new List<CaseSearchResultDto>(), "نص البحث فارغ");

        // القاموس اللي بنجمّع فيه أعلى درجة لكل قضية من المصدرين
        var scores = new Dictionary<Guid, (double Score, string Snippet, string SourceType)>();

        // ---------- 1) الطبقة الدلالية ----------
        var vectorHits = await SearchVectorsAsync(
            request.QueryText,
            userId,
            request.MinimumScore,
            limit: (ulong)Math.Max(request.Limit * 3, 30),
            cancellationToken);

        foreach (var hit in vectorHits)
        {
            if (!hit.Payload.TryGetValue(PayloadKeys.CaseId, out var caseIdValue))
                continue;

            // المستندات المش مربوطة بقضية بتتخزّن بـ caseId فاضي — بنتخطاها هنا
            if (!Guid.TryParse(caseIdValue.StringValue, out var caseId) || caseId == Guid.Empty)
                continue;

            var snippet = hit.Payload.TryGetValue(PayloadKeys.TextContent, out var text)
                ? text.StringValue
                : string.Empty;

            var sourceType = hit.Payload.TryGetValue(PayloadKeys.TextType, out var type)
                ? type.StringValue
                : "CaseSummary";

            Merge(scores, caseId, hit.Score, snippet, sourceType);
        }

        // ---------- 2) الطبقة الحرفية ----------
        var tokens = ArabicText.Tokenize(request.QueryText);

        if (tokens.Count > 0)
        {
            var candidates = await _context.Cases
                .AsNoTracking()
                .Where(c => c.CreatedByUserId == userId)
                .Select(c => new
                {
                    c.Id,
                    c.Number,
                    c.Title,
                    c.Type,
                    c.Description,
                    c.Notes,
                    CourtName = c.Court != null ? c.Court.Name : null,
                    CourtLocation = c.Court != null ? c.Court.Location : null,
                    Parties = c.CaseParties.Select(p => p.Name),
                    Claims = c.Claims.Select(cl => cl.Subject),
                    SessionTitles = c.Sessions.Select(s => s.Title),
                    SessionNotes = c.Sessions.Select(s => s.Notes),
                    SessionLocations = c.Sessions.Select(s => s.Location)
                })
                .ToListAsync(cancellationToken);

            foreach (var candidate in candidates)
            {
                var haystack = ArabicText.Normalize(string.Join(" ", new[]
                    {
                        candidate.Number,
                        candidate.Title,
                        candidate.Type,
                        candidate.Description,
                        candidate.Notes,
                        candidate.CourtName,
                        candidate.CourtLocation
                    }
                    .Concat(candidate.Parties)
                    .Concat(candidate.Claims)
                    .Concat(candidate.SessionTitles)
                    .Concat(candidate.SessionNotes)
                    .Concat(candidate.SessionLocations)
                    .Where(v => !string.IsNullOrWhiteSpace(v))));

                var ratio = ArabicText.MatchRatio(tokens, haystack);

                if (ratio < MinimumLexicalRatio)
                    continue;

                var lexicalScore = LexicalFloor + ((LexicalCeiling - LexicalFloor) * ratio);

                Merge(
                    scores,
                    candidate.Id,
                    lexicalScore,
                    BuildLexicalSnippet(candidate.Title, candidate.CourtName, candidate.Description ?? candidate.Notes),
                    "KeywordMatch");
            }
        }

        if (scores.Count == 0)
            return Success(new List<CaseSearchResultDto>(), "لم يتم العثور على قضايا مطابقة");

        // ---------- 3) الترتيب ----------
        var ranked = scores
            .OrderByDescending(kv => kv.Value.Score)
            .Take(request.Limit)
            .ToList();

        var caseIds = ranked.Select(r => r.Key).ToList();

        var casesDb = await _context.Cases
            .AsNoTracking()
            .Include(c => c.Court)
            .Where(c => caseIds.Contains(c.Id))
            .ToDictionaryAsync(c => c.Id, cancellationToken);

        var finalResult = new List<CaseSearchResultDto>();

        foreach (var entry in ranked)
        {
            if (!casesDb.TryGetValue(entry.Key, out var caseEntity))
                continue;

            finalResult.Add(new CaseSearchResultDto
            {
                CaseId = caseEntity.Id,
                CaseNumber = caseEntity.Number,
                CaseTitle = caseEntity.Title,
                CaseStatus = caseEntity.Status.ToString(),
                CourtName = caseEntity.Court?.Name ?? "غير محدد",
                MatchingScore = Math.Round(Math.Min(entry.Value.Score, 1d) * 100, 2),
                MatchedSnippet = entry.Value.Snippet,
                MatchedSourceType = entry.Value.SourceType
            });
        }

        return Success(finalResult, "تم جلب قضايا البحث بنجاح");
    }

    // =====================================================================
    // بحث المستندات
    // =====================================================================
    public async Task<Response<PagedResult<CaseDocumentResponse>>> Handle(
        SearchDocumentsQuery request,
        CancellationToken cancellationToken)
    {
        var userId = (await _mediator.Send(new GetUserIdQuery(), cancellationToken)).Data;

        if (string.IsNullOrWhiteSpace(request.QueryText))
        {
            return Success(
                new PagedResult<CaseDocumentResponse>(new List<CaseDocumentResponse>(), 0, request.PageNumber, request.PageSize),
                "نص البحث فارغ");
        }

        var scores = new Dictionary<Guid, double>();

        // ---------- 1) الطبقة الدلالية (محتوى الملفات) ----------
        var vectorHits = await SearchVectorsAsync(
            request.QueryText,
            userId,
            request.MinimumScore,
            limit: 200,
            cancellationToken);

        foreach (var hit in vectorHits)
        {
            if (!hit.Payload.TryGetValue(PayloadKeys.DocumentId, out var docIdValue))
                continue;

            if (!Guid.TryParse(docIdValue.StringValue, out var documentId))
                continue;

            if (!scores.TryGetValue(documentId, out var existing) || hit.Score > existing)
                scores[documentId] = hit.Score;
        }

        // ---------- 2) الطبقة الحرفية (اسم الملف / التصنيف / القضية) ----------
        var tokens = ArabicText.Tokenize(request.QueryText);

        if (tokens.Count > 0)
        {
            var candidates = await _context.Documents
                .AsNoTracking()
                .Where(d => d.CreatedByUserId == userId)
                .Select(d => new
                {
                    d.Id,
                    d.FileName,
                    CategoryName = d.DocumentCategory != null ? d.DocumentCategory.Name : null,
                    CaseTitle = d.Case != null ? d.Case.Title : null,
                    CaseNumber = d.Case != null ? d.Case.Number : null
                })
                .ToListAsync(cancellationToken);

            foreach (var candidate in candidates)
            {
                var haystack = ArabicText.Normalize(string.Join(" ", new[]
                {
                    candidate.FileName,
                    candidate.CategoryName,
                    candidate.CaseTitle,
                    candidate.CaseNumber
                }.Where(v => !string.IsNullOrWhiteSpace(v))));

                var ratio = ArabicText.MatchRatio(tokens, haystack);

                if (ratio < MinimumLexicalRatio)
                    continue;

                var lexicalScore = LexicalFloor + ((LexicalCeiling - LexicalFloor) * ratio);

                if (!scores.TryGetValue(candidate.Id, out var existing) || lexicalScore > existing)
                    scores[candidate.Id] = lexicalScore;
            }
        }

        if (scores.Count == 0)
        {
            return Success(
                new PagedResult<CaseDocumentResponse>(new List<CaseDocumentResponse>(), 0, request.PageNumber, request.PageSize),
                "لم يتم العثور على مستندات مطابقة");
        }

        var ordered = scores.OrderByDescending(kv => kv.Value).ToList();

        var totalCount = ordered.Count;

        var pagedIds = ordered
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(kv => kv.Key)
            .ToList();

        var documentsDb = await _context.Documents
            .AsNoTracking()
            .Include(d => d.Case)
            .Include(d => d.DocumentCategory)
            .Where(d => pagedIds.Contains(d.Id))
            .ToDictionaryAsync(d => d.Id, cancellationToken);

        var items = new List<CaseDocumentResponse>();

        foreach (var documentId in pagedIds)
        {
            if (!documentsDb.TryGetValue(documentId, out var docEntity))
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

        var pagedResult = new PagedResult<CaseDocumentResponse>(items, totalCount, request.PageNumber, request.PageSize);

        return Success(pagedResult, "تم جلب المستندات المطابقة بنجاح");
    }

    // =====================================================================
    // Helpers
    // =====================================================================

    /// <summary>
    /// بحث Qdrant مع فلتر المحامي. لو Qdrant وقع، البحث الحرفي لوحده بيكمّل
    /// بدل ما الصفحة كلها ترجع error.
    /// </summary>
    private async Task<IReadOnlyList<ScoredPoint>> SearchVectorsAsync(
        string queryText,
        Guid userId,
        float minimumScore,
        ulong limit,
        CancellationToken cancellationToken)
    {
        try
        {
            var queryVector = await _aIManager.Embedding.GetEmbeddingsAsync(queryText);

            var filter = new Filter();
            filter.Must.Add(Conditions.MatchKeyword(PayloadKeys.LawyerId, userId.ToString()));

            var results = await _qdrantClient.SearchAsync(
                collectionName: CollectionName,
                vector: queryVector,
                filter: filter,
                scoreThreshold: minimumScore,
                limit: limit,
                cancellationToken: cancellationToken);

            return results;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "فشل البحث الدلالي في Qdrant، هيتم الاعتماد على البحث الحرفي فقط.");
            return Array.Empty<ScoredPoint>();
        }
    }

    private static void Merge(
        IDictionary<Guid, (double Score, string Snippet, string SourceType)> scores,
        Guid key,
        double score,
        string snippet,
        string sourceType)
    {
        if (scores.TryGetValue(key, out var existing) && existing.Score >= score)
            return;

        scores[key] = (score, snippet, sourceType);
    }

    private static string BuildLexicalSnippet(string title, string? courtName, string? details)
    {
        var parts = new List<string> { $"عنوان القضية: {title}" };

        if (!string.IsNullOrWhiteSpace(courtName))
            parts.Add($"المحكمة: {courtName}");

        if (!string.IsNullOrWhiteSpace(details))
            parts.Add(details.Length > 300 ? details[..300] + "…" : details);

        return string.Join("\n", parts);
    }
}
