using LegalFlow.Entities.Models.Chats.LawyerChatAI;

namespace LegalFlow.Infrastructure.IRepository.LawyerRepo.ChatWithAI;

public interface IConversationLawyerAIRepository : IGenericRepository<ConversationLawyerAI>
{
    Task<List<ConversationLawyerAI>> GetByUserIdAsync(Guid userId);
}
