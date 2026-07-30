namespace LegalFlow.Entities.Models.Auth;

public class UserRefreshToken
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }
    public User User { get; set; } = default!;

    public string Token { get; set; } = default!;

    public string JwtId { get; set; } = default!;

    public DateTime CreatedAt { get; set; }

    public DateTime ExpiresAt { get; set; }

    public DateTime? RevokedAt { get; set; }

    public bool IsRevoked { get; set; }

    public bool IsUsed { get; set; }
}


//public class UserRefreshToken
//{
//    [Key]
//    public string Id { get; set; }
//    public Guid UserId { get; set; }
//    public string? Token { get; set; }
//    public string? RefreshToken { get; set; }
//    public string? JwtId { get; set; }
//    public bool IsUsed { get; set; }
//    public bool IsRevoked { get; set; }
//    public DateTime AddedTime { get; set; }
//    public DateTime ExpiryDate { get; set; }
//    [ForeignKey(nameof(UserId))]
//    //[InverseProperty(nameof(User.UserRefreshTokens))]
//    public virtual User? User { get; set; }
//}
