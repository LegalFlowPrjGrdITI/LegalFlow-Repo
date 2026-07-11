using global::LegalFlow.Entities.Models.Users;
using global::LegalFlow.Entities.Results;
using LegalFlow.Entities.Enums.Users;
using Microsoft.AspNetCore.Identity;
using System.Reflection.Metadata;
using LegalFlow.Entities.Models.Auth;

namespace LegalFlow.Entities.Models.Auth;


public class User : IdentityUser<Guid>
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public UserStatus Status { get; set; } = UserStatus.Pending;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastLogin { get; set; }

    // public Lawyer? Lawyer { get; set; }

    //public Client? Client { get; set; }

    public ICollection<Notification> SentNotifications { get; set; } = new List<Notification>();

    public ICollection<Notification> ReceivedNotifications { get; set; } = new List<Notification>();

    //public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
    public ICollection<UserRefreshToken> UserRefreshTokens { get; set; } = new List<UserRefreshToken>();
    //public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
}