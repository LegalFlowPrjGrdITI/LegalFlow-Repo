using LegalFlow.Core.Features.Documents.Queries.Results;
using LegalFlow.Core.Features.DocumentsManage.DocumentImprovement.Command.DTOs;

namespace LegalFlow.Core.Features.DocumentsManage.DocumentImprovement.Query.Models;

/// <summary>
/// MinimumScore = أقل درجة تشابه مقبولة (cosine).
/// نموذج text-embedding-3-small بيدي للنصوص المترابطة نطاق 0.30–0.60 غالبًا،
/// فـ 0.35 توازن بين دقة النتائج وعدم رجوع قائمة فاضية.
/// </summary>
public record SearchCasesQuery(string QueryText, float MinimumScore = 0.35f, int Limit = 10)
    : IRequest<Response<List<CaseSearchResultDto>>>;


public class SearchDocumentsQuery : IRequest<Response<PagedResult<CaseDocumentResponse>>>
{
    public string QueryText { get; set; } = string.Empty;
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 8;

    public float MinimumScore { get; set; } = 0.35f;
}