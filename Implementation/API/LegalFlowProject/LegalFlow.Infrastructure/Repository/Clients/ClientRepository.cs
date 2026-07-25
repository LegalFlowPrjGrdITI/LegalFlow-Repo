namespace LegalFlow.Infrastructure.Repository.Clients;

public class ClientRepository : GenericRepository<Client>, IClientRepository
{
    public ClientRepository(AppDbContext dbContext) : base(dbContext)
    {
    }
}
