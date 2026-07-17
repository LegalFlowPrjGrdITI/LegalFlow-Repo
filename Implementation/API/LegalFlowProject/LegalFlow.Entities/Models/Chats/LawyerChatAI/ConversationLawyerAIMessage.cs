using LegalFlow.Entities.Enums.Chats;

namespace LegalFlow.Entities.Models.Chats.LawyerChatAI;

public sealed class ConversationLawyerAIMessage : BaseEntity
{
    private ConversationLawyerAIMessage()
    {
    }

    public ConversationLawyerAIMessage(
        Guid conversationId,
        MessageRole role,
        string content)
    {
        ConversationLawyerAIId = conversationId;
        Role = role;
        Content = content;
    }

    public Guid ConversationLawyerAIId { get; private set; }
    public ConversationLawyerAI ConversationLawyerAI { get; private set; } = null!;

    public MessageRole Role { get; private set; }
    public string Content { get; private set; } = string.Empty;
}