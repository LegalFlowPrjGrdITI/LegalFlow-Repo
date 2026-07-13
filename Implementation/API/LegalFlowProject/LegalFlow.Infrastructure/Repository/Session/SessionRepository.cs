

namespace LegalFlow.Infrastructure.Repository.Session
{
    public class SessionRepository : GenericRepository<Entities.Models.Session>, ISessionRepository
    {
        public SessionRepository(AppDbContext dbContext) : base(dbContext)
        {
        }
    }
}
