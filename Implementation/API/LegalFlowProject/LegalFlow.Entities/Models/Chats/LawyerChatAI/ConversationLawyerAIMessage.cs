using LegalFlow.Entities.Enums.Chats;
using LegalFlow.Entities.Enums.Conversations;

namespace LegalFlow.Entities.Models.Chats.LawyerChatAI;

public sealed class ConversationLawyerAIMessage : BaseEntity
{
    private ConversationLawyerAIMessage()
    {
    }

    public ConversationLawyerAIMessage(Guid id, Guid conversationId, MessageRole role, string content, MessageType messageType, string? filePath)
    {
        Id = id;
        ConversationLawyerAIId = conversationId;
        Role = role;
        Content = content;
        Type = messageType;
        FilePath = filePath;
    }

    public Guid ConversationLawyerAIId { get; private set; }
    public ConversationLawyerAI ConversationLawyerAI { get; private set; } = null!;

    public MessageRole Role { get; private set; }
    public MessageType Type { get; private set; }// Text , Image , File , Voice , System 
    public string Content { get; private set; } = string.Empty;
    public string? FilePath { get; private set; } = string.Empty;
}