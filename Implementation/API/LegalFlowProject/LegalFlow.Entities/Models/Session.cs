
namespace LegalFlow.Entities.Models
{
    public class Session:BaseEntity
    {
        public string Number { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Notes { get; set; }
        public DateOnly Date { get; set; }
        public DateTime StartAt { get; set; }
        public DateTime EndAt { get; set; }
        public Guid CaseId { get; set; }
        public Case Case { get; set; } = null!;
        public string? Location { get; set; }
        public SessionType Type { get; set; }
        public bool? ReminderSent { get; set; } = false;
        public SessionStatus Status { get; set; } = SessionStatus.Scheduled;
        public ICollection<Document> Documents { get; set; } = new List<Document>();
    }
    }
