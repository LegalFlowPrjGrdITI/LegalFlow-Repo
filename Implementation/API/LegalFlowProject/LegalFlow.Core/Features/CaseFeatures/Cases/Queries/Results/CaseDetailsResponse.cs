using LegalFlow.Core.Features.CaseFeatures.CaseParty.Queries.Models;

namespace LegalFlow.Core.Features.CaseFeatures.Cases.Queries.Results
{
    public class CaseDetailsResponse
    {
        public Guid Id { get; set; }
        public string Number { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Type { get; set; } = string.Empty;
        public string? RiskLevel { get; set; }
        public Entities.Enums.CaseStatus Status { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public string? CourtName { get; set; }
        public List<CasePartyResponse> Parties { get; set; } = new();
        public ClaimSummary? Claim { get; set; }
        public SessionSummary? NextSession { get; set; }
    }

    public class ClaimSummary
    {
        public string Subject { get; set; } = string.Empty;
        public string? Facts { get; set; }
        public string? Requests { get; set; }
        public decimal? Amount { get; set; }
    }

    public class SessionSummary
    {
        public Guid Id { get; set; }
        public string Number { get; set; } = string.Empty;
        public DateOnly Date { get; set; }
        public DateTime StartAt { get; set; }
        public string? Notes { get; set; }
    }
}
