using LegalFlow.Entities.Models;
using LegalFlow.Infrastructure.IRepository.Cases;

namespace LegalFlow.Infrastructure.Repository.Cases
{
    public class CaseActivityRepository : GenericRepository<CaseActivity>, ICaseActivityRepository
    {
        public CaseActivityRepository(AppDbContext dbContext) : base(dbContext)
        {
        }
    }
}
