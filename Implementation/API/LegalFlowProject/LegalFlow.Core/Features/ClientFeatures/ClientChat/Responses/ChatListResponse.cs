public sealed class ChatListResponse
{
    public Guid UserId { get; set; }

    public string Name { get; set; } = default!;

    public string? ImageUrl { get; set; }

    public string LastMessage { get; set; } = default!;

    public DateTime LastMessageAt { get; set; }

    public bool LastMessageFromMe { get; set; }

    public int UnreadCount { get; set; }

    public bool HasAttachments { get; set; }

    public string? LastAttachmentFileName { get; set; }
}