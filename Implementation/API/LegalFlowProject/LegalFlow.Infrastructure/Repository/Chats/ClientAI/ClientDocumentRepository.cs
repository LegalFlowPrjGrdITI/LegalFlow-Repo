using LegalFlow.Entities.Models.Chats.ClientChatAI;
using LegalFlow.Infrastructure.IRepository.Chats.ClientAI;
namespace LegalFlow.Infrastructure.Repository.Chats.ClientAI;

public class ClientDocumentRepository : GenericRepository<ClientDocument>, IClientDocumentRepository
{
    public ClientDocumentRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<List<ClientDocument>> GetDocumentsByClientIdAsync(Guid clientId)
    {
        return await _dbContext.ClientDocuments
            .Where(d => d.ClientId == clientId)
            .OrderByDescending(d => d.UploadedAt)
            .ToListAsync();
    }



}
