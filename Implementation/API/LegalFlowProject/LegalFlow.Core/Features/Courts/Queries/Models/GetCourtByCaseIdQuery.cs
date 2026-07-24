

namespace LegalFlow.Core.Features.Courts.Queries.Models
{
    public class GetCourtByCaseIdQuery : IRequest<Response<CourtResponse>>
    {
        public Guid CaseId { get; set; }
        public GetCourtByCaseIdQuery(Guid caseId) => CaseId = caseId;
    }

    public class CourtResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Location { get; set; }
    }
}
