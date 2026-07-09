using LegalFlow.Entities.Enums;
using LegalFlow.Entities.Models.Document;

namespace LegalFlow.Entities.Models.Case
{
    public class Case : BaseEntity
    {
        public string Number { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Type { get; set; } = string.Empty;
        public string? RiskLevel { get; set; }
        public CaseStatus Status { get; set; } = CaseStatus.Draft;
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public Guid CreatedByUserId { get; set; }
        public User CreatedByUser { get; set; } = null!;

        public ICollection<CaseAssignment> CaseAssignments { get; set; } = new List<CaseAssignment>();

        public ICollection<Session> Sessions { get; set; } = new List<Session>();

        public ICollection<Claim> Claims { get; set; } = new List<Claim>();

        public ICollection<CaseParty> CaseParties { get; set; } = new List<CaseParty>();

        public ICollection<Court> Courts { get; set; } = new List<Court>();

        public ICollection<Document> Documents { get; set; } 

        public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();


        // Case 1---M Notification ("reference")
        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    }
}