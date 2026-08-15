using LegalFlow.Entities.Models.Chats.ClientChatAI;
using LegalFlow.Infrastructure.IRepository.Chats.ClientAI;
namespace LegalFlow.Infrastructure.Repository.Chats.ClientAI;

public class ConversationClientAIMessageRepository :
    GenericRepository<ConversationClientAIMessage>,
    IConversationClientAIMessageRepository

{

    public ConversationClientAIMessageRepository(AppDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<List<ConversationClientAIMessage>> GetLastMessagesAsync(Guid conversationId, int count)
    {
        var messages = await _dbContext.Set<ConversationClientAIMessage>()
            .Where(m => m.ConversationClientAIId == conversationId)
            .OrderByDescending(m => m.CreatedAt)
            .Take(count)
            .ToListAsync();
        return messages.OrderBy(m => m.CreatedAt).ToList();
    }

}