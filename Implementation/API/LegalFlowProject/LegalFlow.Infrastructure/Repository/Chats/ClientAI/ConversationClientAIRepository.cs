using LegalFlow.Entities.Models.Chats.ClientChatAI;
using LegalFlow.Infrastructure.IRepository.Chats.ClientAI;
namespace LegalFlow.Infrastructure.Repository.Chats.ClientAI;



public class ConversationClientAIRepository : GenericRepository<ConversationClientAI>,
    IConversationClientAIRepository
{
    public ConversationClientAIRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<ConversationClientAI?> GetConversationWithMessagesAndFindingsAsync(Guid conversationId)
    {
        return await _dbContext.ConversationClientAIs
            .Include(c => c.CurrentDocument)
            .Include(c => c.Messages)
                .ThenInclude(m => m.Findings)
            .FirstOrDefaultAsync(c => c.Id == conversationId);
    }

    public async Task<List<ConversationClientAI>> GetClientConversationsAsync(Guid clientId)
    {
        return await _dbContext.ConversationClientAIs
            .Where(c => c.ClientId == clientId)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();
    }
}
