namespace LegalFlow.Infrastructure.IRepository.ClientChat;

/// <summary>
/// صف واحد في قائمة المحادثات — آخر رسالة بين طرفين + عدد غير المقروء.
/// بيتحسب كله في SQL بدل ما نحمّل كل الرسايل في الذاكرة.
/// </summary>
public sealed class ChatListRow
{
    public Guid OtherUserId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? ImageUrl { get; set; }

    public string? LastMessage { get; set; }

    public DateTime LastMessageAt { get; set; }

    public bool LastMessageFromMe { get; set; }

    public int UnreadCount { get; set; }

    public bool HasAttachments { get; set; }

    public string? LastAttachmentFileName { get; set; }
}
