using LegalFlow.Core.Features.CaseFeatures.Cases.Queries.Results;
using LegalFlow.Core.Features.CaseFeatures.Cases.Queries.Specifications;

namespace LegalFlow.Core.Features.CaseFeatures.Cases.Queries.Models;

public class GetLawyerCasesQuery : IRequest<Response<PaginatedResult<CaseResponse>>>
{
    public int PageNumber { get; set; }
    public int PageSize { get; set; }

    public FilterStatus? Filter { get; set; } = null;
}
public record GetLawyerClientCasesQuery : IRequest<Response<List<LawyerClientCaseResponse>>>;


