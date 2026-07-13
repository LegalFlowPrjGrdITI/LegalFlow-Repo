
namespace LegalFlow.Core.Features.Cases.Queries.Models
{
    public class GetCaseDetailsQuery : IRequest<Response<CaseDetailsResponse>>
    {
        public Guid Id { get; set; }
        public GetCaseDetailsQuery(Guid id) => Id = id;
    }
}
