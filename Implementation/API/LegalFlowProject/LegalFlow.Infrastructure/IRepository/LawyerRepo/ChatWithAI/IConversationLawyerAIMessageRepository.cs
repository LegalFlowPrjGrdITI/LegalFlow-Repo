using LegalFlow.Entities.Models.Chats.LawyerChatAI;

namespace LegalFlow.Infrastructure.IRepository.LawyerRepo.ChatWithAI;

public interface IConversationLawyerAIMessageRepository : IGenericRepository<ConversationLawyerAIMessage>
{
    Task<List<ConversationLawyerAIMessage>> GetByConversationIdAsync(Guid conversationId);

    Task<List<ConversationLawyerAIMessage>> GetLastMessagesAsync(Guid conversationId, int count);

}

