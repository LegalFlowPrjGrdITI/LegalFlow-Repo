

namespace LegalFlow.Core.Features.Cases.Queries.Models
{
    public class GetCasePaginationQuery : IRequest<PaginatedResult<CaseResponse>>
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
}
