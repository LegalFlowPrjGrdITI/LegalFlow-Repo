using LegalFlow.Core.Features.Documents.Queries.Results;
using LegalFlow.Core.Features.DocumentsManage.DocumentImprovement.Command.DTOs;

namespace LegalFlow.Core.Features.DocumentsManage.DocumentImprovement.Query.Models;

public record SearchCasesQuery(string QueryText, float MinimumScore = 0.60f, int Limit = 10)
    : IRequest<Response<List<CaseSearchResultDto>>>;


public class SearchDocumentsQuery : IRequest<Response<PagedResult<CaseDocumentResponse>>>
{
    public string QueryText { get; set; } = string.Empty;
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 8;
}