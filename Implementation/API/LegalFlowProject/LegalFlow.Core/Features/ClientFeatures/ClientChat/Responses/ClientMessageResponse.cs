public class ClientMessageResponse
{
    public Guid Id { get; set; }
    public Guid SenderId { get; set; }
    public Guid ClientId { get; set; }
    public Guid LawyerId { get; set; }
    public string Text { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsRead { get; set; }

    public List<MessageAttachmentResponse> Attachments { get; set; } = new List<MessageAttachmentResponse>();
}