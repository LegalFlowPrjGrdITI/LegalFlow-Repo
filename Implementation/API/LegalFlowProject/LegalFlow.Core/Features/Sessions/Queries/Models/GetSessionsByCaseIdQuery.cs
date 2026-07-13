namespace LegalFlow.Core.Features.Sessions.Queries.Models
{
    public class GetSessionsByCaseIdQuery : IRequest<Response<List<SessionResponse>>>
    {
        public Guid CaseId { get; set; }
        public GetSessionsByCaseIdQuery(Guid caseId) => CaseId = caseId;
    }

    public class SessionResponse
    {
        public Guid Id { get; set; }
        public string Number { get; set; } = string.Empty;
        public DateOnly Date { get; set; }
        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }
        public string? Notes { get; set; }
    }
}