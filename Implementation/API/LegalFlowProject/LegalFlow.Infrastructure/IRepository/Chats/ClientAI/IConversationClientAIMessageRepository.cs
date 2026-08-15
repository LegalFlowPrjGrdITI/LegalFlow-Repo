using LegalFlow.Entities.Models.Chats.ClientChatAI;

namespace LegalFlow.Infrastructure.IRepository.Chats.ClientAI;

public interface IConversationClientAIMessageRepository : IGenericRepository<ConversationClientAIMessage>
{
    Task<List<ConversationClientAIMessage>> GetLastMessagesAsync(Guid conversationId, int count);
}