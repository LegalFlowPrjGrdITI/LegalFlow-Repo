namespace LegalFlow.Core.Features.CaseFeatures.Cases.Queries.Results;

public class CaseResponse
{
<<<<<<< HEAD
    public class CaseResponse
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
        public string? Notes { get; set; }
        public string? ClientName { get; set; }
        public string? CreatedByUserName { get; set; }
        public string? CourtName { get; set; }
        public SessionSummary? NextSession { get; set; }
        public Guid CreatedByUserId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
=======
    public Guid Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Type { get; set; } = string.Empty;
    public string? RiskLevel { get; set; }
    public Entities.Enums.CaseStatus Status { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? Notes { get; set; }
    public string? ClientName { get; set; }
    public Guid CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
>>>>>>> 066a73ee22380ac0e2cb1cf90a9d461f7e370e19
}
