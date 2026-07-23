using LegalFlow.Entities.Enums;

namespace LegalFlow.Core.Features.CaseFeatures.Sessions.Queries.Models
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
        public string Title { get; set; } = string.Empty;
        public SessionType Type { get; set; }
        public string? Location { get; set; }
        public SessionStatus Status { get; set; }
    }

    public class SessionCalendarResponse
    {
        public Guid Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public DateOnly Date { get; set; }

        public DateTime StartAt { get; set; }

        public DateTime EndAt { get; set; }

        public SessionType Type { get; set; }

        public SessionStatus Status { get; set; }

        public Guid CaseId { get; set; }

        public string? CaseNumber { get; set; }
    }
}