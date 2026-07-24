using LegalFlow.Core.Features.CaseFeatures.Cases.Queries.Results;

namespace LegalFlow.Core.Features.CaseFeatures.Cases.Queries.Models
{
    public class GetCaseDetailsQuery : IRequest<Response<CaseDetailsResponse>>
    {
        public Guid Id { get; set; }
        public GetCaseDetailsQuery(Guid id) => Id = id;
    }
}
