using LegalFlow.Entities.Enums;
using LegalFlow.Entities.Models.Case;
using LegalFlow.Entities.Models.Users;

namespace LegalFlow.Entities.Models.Conversation
{
    public class Message:BaseEntity

    {
       public string Content { get; set; } = string.Empty;
        public bool IsRead { get; set; } = false;
        public string? MetaData { get; set; }
        public DateTime Date { get; set; } = DateTime.UtcNow;
        public string? Title { get; set; }
        public string? FilePath { get; set; }
        public MessageStatus MessageStatus { get; set; }

        public Guid ClientId { get; set; }
        public Client Client { get; set; } = null!;

        public Guid? CaseAssignmentId { get; set; }
        public CaseAssignment? CaseAssignment { get; set; }

        public Guid SenderUserId { get; set; }
        public User SenderUser { get; set; } = null!;

    }
}
