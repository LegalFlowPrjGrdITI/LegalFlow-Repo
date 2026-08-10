
using LegalFlow.Entities.Enums.Chats;

namespace LegalFlow.Entities.Models
{
    public class Consultation:BaseEntity
    {
        public decimal Price { get; set; }
        public ConsultationType Type { get; set; } 
        public string? Description { get; set; }
        public string? ContactMethod { get; set; }
        public DateTime? PreferredDate { get; set; }
        public string? PreferredTime { get; set; }
        public int DurationMinutes { get; set; }
        public ConsultationStatus Status { get; set; } = ConsultationStatus.Pending;
        
        // الملاحظات أو البيانات الإضافية من المحامي (مثلاً: عنوان المكتب أو ميعاد المقابلة عند القبول)
        public string? LawyerResponseNotes { get; set; }
        //public Guid CreatedByUserId { get; set; }
        //public User CreatedByUser { get; set; } = null!;

        public Guid ClientId { get; set; }
        public Client Client { get; set; } = null!;

        public Guid? CaseId { get; set; }
        public Case? Case { get; set; }

        public Guid LawyerId { get; set; }        
        public Lawyer Lawyer { get; set; } = null!;
        public ContactInfo? ContactInfo { get; set; }
        public ICollection<Document> Documents { get; set; } = new List<Document>();

        public Guid? SessionId { get; set; }
        public Session? Session { get; set; }
    }
}
