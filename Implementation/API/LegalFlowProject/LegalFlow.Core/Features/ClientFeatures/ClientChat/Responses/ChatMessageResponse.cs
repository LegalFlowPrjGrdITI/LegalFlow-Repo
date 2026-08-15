public sealed class ChatMessageResponse
{
    public Guid Id { get; set; }

    public Guid SenderId { get; set; }

    public string SenderName { get; set; } = string.Empty;

    public string? Text { get; set; }

    public bool IsRead { get; set; }

    public DateTime CreatedOn { get; set; }

    public List<MessageAttachmentResponse> Attachments { get; set; } = [];
}