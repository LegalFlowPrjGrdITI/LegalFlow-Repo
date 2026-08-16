public sealed class ChatListItemResponse
{
    public Guid UserId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? ImageUrl { get; set; }

    public string LastMessage { get; set; } = string.Empty;

    public DateTime LastMessageAt { get; set; }

    public int UnreadCount { get; set; }
}