using LegalFlow.Core.Features.CaseFeatures.Cases.Queries.Results;

namespace LegalFlow.Core.Features.CaseFeatures.Cases.Queries.Models
{
    public class GetMyCasesQuery : IRequest<Response<PaginatedResult<CaseResponse>>>
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
}
