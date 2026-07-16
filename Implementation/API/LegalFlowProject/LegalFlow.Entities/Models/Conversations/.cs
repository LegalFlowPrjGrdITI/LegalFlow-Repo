using LegalFlow.Entities.Enums.Conversations;

namespace LegalFlow.Entities.Models.Conversations;

public sealed class Conversation : BaseEntity
{
    private Conversation()
    {
    }

    public Conversation(Guid clientId, Guid lawyerId)
    {
        ClientId = clientId;
        LawyerId = lawyerId;
        LastMessageAt = DateTime.UtcNow;
    }

    public Guid ClientId { get; private set; }

    public Guid LawyerId { get; private set; }


    public DateTime LastMessageAt { get; private set; }

    // Navigation

    public Client Client { get; private set; } = default!;

    public Lawyer Lawyer { get; private set; } = default!;


    public ICollection<ClientMessage> Messages { get; private set; } = new List<ClientMessage>();

    public void UpdateLastMessage(ClientMessage message)
    {
        LastMessageAt = DateTime.UtcNow;
    }
}

public sealed class ClientMessage : BaseEntity
{
    private ClientMessage()
    {
    }

    public ClientMessage(
        Guid conversationId,
        Guid senderId,
        string text,
        MessageType messageType = MessageType.Text)
    {
        ConversationId = conversationId;
        SenderId = senderId;
        Text = text;
        MessageType = messageType;
    }

    public Guid ConversationId { get; private set; }

    public Guid SenderId { get; private set; }

    public string Text { get; private set; } = string.Empty;

    public MessageType MessageType { get; private set; }

    public DateTime? ReadAt { get; private set; }

    // Navigation

    public Conversation Conversation { get; private set; } = default!;

    public User Sender { get; private set; } = default!;

    public ICollection<MessageAttachment> Attachments { get; private set; } = new List<MessageAttachment>();

    public void MarkAsRead()
    {
        if (ReadAt is not null)
            return;

        ReadAt = DateTime.UtcNow;
    }
}


public sealed class MessageAttachment : BaseEntity
{
    private MessageAttachment()
    {
    }

    public MessageAttachment(
        Guid messageId,
        string fileName,
        string filePath,
        string contentType,
        long fileSize)
    {
        MessageId = messageId;
        FileName = fileName;
        FilePath = filePath;
        ContentType = contentType;
        FileSize = fileSize;
    }

    public Guid MessageId { get; private set; }

    public string FileName { get; private set; } = string.Empty;

    public string FilePath { get; private set; } = string.Empty;

    public string ContentType { get; private set; } = string.Empty;

    public long FileSize { get; private set; }

    // Navigation

    public ClientMessage Message { get; private set; } = default!;
}