

using LegalFlow.Core.Features.Lawyers.Specifications;

namespace LegalFlow.Core.Features.Cases.Queries.Models
{
    public class GetCasePaginationQuery : IRequest<PaginatedResult<CaseResponse>>
    {
        public int PageNumber { get; set; }
        public int PageSize { get; set; }

        public FilterStatus? Filter { get; set; }=null;
    }
}
