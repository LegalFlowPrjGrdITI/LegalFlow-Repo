using LegalFlow.Entities.Models.Chats.LawyerChatAI;

namespace LegalFlow.Infrastructure.IRepository.LawyerRepo.ChatWithAI;

public sealed class ConversationLawyerAIMessageRepository
    : GenericRepository<ConversationLawyerAIMessage>, IConversationLawyerAIMessageRepository
{
    public ConversationLawyerAIMessageRepository(AppDbContext dbContext)
        : base(dbContext)
    {
    }

    public async Task<List<ConversationLawyerAIMessage>> GetByConversationIdAsync(Guid conversationId)
    {
        return await _dbContext.ConversationLawyerAIMessages
            .Where(x => x.ConversationLawyerAIId == conversationId)
            .OrderBy(x => x.CreatedAt)
            .ToListAsync();
    }
    public async Task<List<ConversationLawyerAIMessage>> GetLastMessagesAsync(Guid conversationId, int count)
    {
        return await _dbContext.ConversationLawyerAIMessages
            .Where(x => x.ConversationLawyerAIId == conversationId)
            .OrderByDescending(x => x.CreatedAt)
            .Take(count)
            .OrderBy(x => x.CreatedAt)
            .ToListAsync();
    }
}