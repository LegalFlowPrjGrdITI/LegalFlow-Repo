using LegalFlow.Infrastructure.IRepository.Cases;


namespace LegalFlow.Infrastructure.Repository.Cases
{
    public class CaseRepository : GenericRepository<Case>, ICaseRepository
    {
        public CaseRepository(AppDbContext dbContext) : base(dbContext)
        {
        }
    }
}
