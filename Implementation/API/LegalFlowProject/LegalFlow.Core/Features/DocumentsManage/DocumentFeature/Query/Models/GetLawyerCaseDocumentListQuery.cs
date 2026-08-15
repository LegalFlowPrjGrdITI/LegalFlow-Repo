

using LegalFlow.Core.Features.Documents.Queries.Results;

namespace LegalFlow.Core.Features.Documents.Queries.Models;

public class GetLawyerCaseDocumentListQuery : IRequest<Response<PagedResult<CaseDocumentResponse>>>
{
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 8;
    public List<string>? SelectedTypes { get; set; }
    public string? SelectedDate { get; set; } // e.g., "YYYY-MM-DD"
    public string? CategoryName { get; set; }
    public string SortOrder { get; set; } = "newest"; // "newest" or "oldest"
}
