//using LegalFlow.Entities.Enums.Conversations;

//namespace LegalFlow.Entities.Models.Conversations;

//public sealed class Conversation : BaseEntity
//{
//    private Conversation()
//    {
//    }

//    public Conversation(Guid clientId, Guid lawyerId)
//    {
//        ClientId = clientId;
//        LawyerId = lawyerId;
//        LastMessageAt = DateTime.UtcNow;
//    }

//    public Guid ClientId { get; private set; }

//    public Guid LawyerId { get; private set; }


//    public DateTime LastMessageAt { get; private set; }

//    // Navigation

//    public Client Client { get; private set; } = default!;

//    public Lawyer Lawyer { get; private set; } = default!;


//    public IReadOnlyCollection<ClientMessage> Messages => _messages;

//    private readonly List<ClientMessage> _messages = [];
//    public void UpdateLastMessage()
//    {
//        LastMessageAt = DateTime.UtcNow;
//    }
//}




