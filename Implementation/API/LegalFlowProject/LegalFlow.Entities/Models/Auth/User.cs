using LegalFlow.Entities.Enums.Users;
using LegalFlow.Entities.Models.Docs;
using Microsoft.AspNetCore.Identity;

namespace LegalFlow.Entities.Models.Auth;

public class User : IdentityUser<Guid>
{

    public string? ImageUrl { get; set; }

    public string? ImagePublicId { get; set; }
    public string Name { get; set; } = string.Empty;
    public UserStatus Status { get; set; } = UserStatus.Pending;
    //public bool IsDeleted { get; set; }



    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastLogin { get; set; }

    public string? ResetPasswordCode { get; set; }

    public ICollection<Notification> SentNotifications { get; set; } = new List<Notification>();

    public ICollection<Notification> ReceivedNotifications { get; set; } = new List<Notification>();

    //public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
    public ICollection<UserRefreshToken> UserRefreshTokens { get; set; } = new List<UserRefreshToken>();
    public ICollection<Document> Documents { get; set; } = new List<Document>();
}