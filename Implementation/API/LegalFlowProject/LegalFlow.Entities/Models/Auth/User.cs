
namespace LegalFlow.Entities.Models.Auth;

public class User : IdentityUser<Guid>
{
    public string Name { get; set; } = string.Empty;
    public string? Address { get; set; }
    public UserStatus Status { get; set; } = UserStatus.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastLogin { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? ImagePath { get; set; }

    //public ICollection<Notification> SentNotifications { get; set; } = new List<Notification>();

    //public ICollection<Notification> ReceivedNotifications { get; set; } = new List<Notification>();

    //public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
}