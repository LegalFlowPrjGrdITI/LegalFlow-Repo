using LegalFlow.Entities.Enums;
using LegalFlow.Entities.Models.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Entities.Models.Consultation
{
    public class Consultation:BaseEntity
    {
        public decimal Price { get; set; }
        public string Type { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? ContactMethod { get; set; }
        public DateTime? PreferredDate { get; set; }
        public string? PreferredTime { get; set; }
        public int DurationMinutes { get; set; }
        public ConsultationStatus Status { get; set; } = ConsultationStatus.Scheduled;

        public Guid CreatedByUserId { get; set; }
        public User CreatedByUser { get; set; } = null!;

        public Guid ClientId { get; set; }
        public Client Client { get; set; } = null!;

        public Guid? CaseId { get; set; }
        public Case? Case { get; set; }

        public ICollection<Document> Documents { get; set; } = new List<Document>();

        // Consultation 1---1 Session ("starts")
        public Guid? SessionId { get; set; }
        public Session? Session { get; set; }
    }
}
