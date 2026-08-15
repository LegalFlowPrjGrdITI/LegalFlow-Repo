using LegalFlow.Entities.Models.Chats.ClientChatAI;

namespace LegalFlow.Infrastructure.IRepository.Chats.ClientAI;

public interface IClientDocumentRepository : IGenericRepository<ClientDocument>
{
    Task<List<ClientDocument>> GetDocumentsByClientIdAsync(Guid clientId);
}
