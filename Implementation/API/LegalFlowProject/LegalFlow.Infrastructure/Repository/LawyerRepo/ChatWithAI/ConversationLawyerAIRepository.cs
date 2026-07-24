using LegalFlow.Entities.Models.Chats.LawyerChatAI;

namespace LegalFlow.Infrastructure.IRepository.LawyerRepo.ChatWithAI;


public sealed class ConversationLawyerAIRepository
    : GenericRepository<ConversationLawyerAI>, IConversationLawyerAIRepository
{
    public ConversationLawyerAIRepository(AppDbContext dbContext)
        : base(dbContext)
    {
    }

    public async Task<List<ConversationLawyerAI>> GetByUserIdAsync(Guid userId)
    {
        return await _dbContext.ConversationLawyerAIs
            .Include(x => x.Messages)
            .Where(x => x.LawyerId == userId)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
    }
}
