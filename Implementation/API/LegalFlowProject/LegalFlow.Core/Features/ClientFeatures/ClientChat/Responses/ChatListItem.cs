public sealed class ChatListItem
{
    public Guid UserId { get; set; }

    public string Name { get; set; } = default!;

    public string? ImageUrl { get; set; }

    public string LastMessage { get; set; } = default!;

    public DateTime LastMessageAt { get; set; }

    public Guid SenderId { get; set; }

    public int UnreadCount { get; set; }
}