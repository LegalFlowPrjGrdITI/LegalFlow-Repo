using LegalFlow.Entities.Models.Chats.ClientChatAI;

namespace LegalFlow.Infrastructure.IRepository.Chats.ClientAI;


public interface IConversationClientAIRepository : IGenericRepository<ConversationClientAI>
{
    Task<ConversationClientAI?> GetConversationWithMessagesAndFindingsAsync(Guid conversationId);
    Task<List<ConversationClientAI>> GetClientConversationsAsync(Guid clientId);
}
