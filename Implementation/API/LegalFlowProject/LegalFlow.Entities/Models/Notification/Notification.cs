using LegalFlow.Entities.Enums;

namespace LegalFlow.Entities.Models.Notification
{
    public class Notification : BaseEntity
    {
        // crearte , update .... دى الحاجه ال بنحدد بيها الحدث نفسه 
        public EventType EventType { get; set; }
        public RecipientType RecipientType { get; set; }
        // session ... -دا ال بنحدد منه ايه هو بقا الحدث دا جلسه محكمه - رفع مستند  
        public ReferenceType ReferenceType { get; set; }
        public Guid? ReferenceId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Body { get; set; } = string.Empty;
        public bool IsRead { get; set; } = false;
        public DateTime? ReadAt { get; set; }

        public Guid TriggeredByUserId { get; set; }
        public User Sender { get; set; } = null!;

        public Guid RecipientId { get; set; }
        public User Recipient { get; set; } = null!;

        
    }
}
