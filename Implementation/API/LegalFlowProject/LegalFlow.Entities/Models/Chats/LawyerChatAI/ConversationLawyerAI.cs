namespace LegalFlow.Entities.Models.Chats.LawyerChatAI;

public sealed class ConversationLawyerAI : BaseEntity
{
    private readonly List<ConversationLawyerAIMessage> _messages = [];

    private ConversationLawyerAI()
    {
    }

    public ConversationLawyerAI(Guid lawyerId, string title)
    {
        LawyerId = lawyerId;
        Title = title;
    }

    public Guid LawyerId { get; private set; }
    public Lawyer Lawyer { get; set; }
    public string Title { get; private set; } = string.Empty;

    public IReadOnlyCollection<ConversationLawyerAIMessage> Messages => _messages;

    public void AddMessage(ConversationLawyerAIMessage message)
    {
        _messages.Add(message);
    }
}
