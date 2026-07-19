namespace LegalFlow.Entities.Models.Chat;

public sealed class ClientMessage : BaseEntity
{
    public Guid ClientId { get; private set; }
    public User Client { get; private set; } = null!;

    public Guid LawyerId { get; private set; }
    public Lawyer Lawyer { get; private set; } = null!;

    public Guid SenderId { get; private set; }
    public User Sender { get; private set; } = null!;

    public string? Text { get; private set; }

    public bool IsRead { get; private set; }

    public DateTime? ReadAt { get; private set; }

    private readonly List<MessageAttachment> _attachments = [];
    public IReadOnlyCollection<MessageAttachment> Attachments => _attachments;

    private ClientMessage()
    {
    }

    public ClientMessage(
        Guid clientId,
        Guid lawyerId,
        Guid senderId,
        string? text)
    {
        ClientId = clientId;
        LawyerId = lawyerId;
        SenderId = senderId;
        Text = text;

        IsRead = false;
    }

    public void UpdateText(string text)
    {
        Text = text;
    }

    public void MarkAsRead()
    {
        if (IsRead)
            return;

        IsRead = true;
        ReadAt = DateTime.UtcNow;
    }

    public void AddAttachment(MessageAttachment attachment)
    {
        _attachments.Add(attachment);
    }

    public void RemoveAttachment(MessageAttachment attachment)
    {
        _attachments.Remove(attachment);
    }
}