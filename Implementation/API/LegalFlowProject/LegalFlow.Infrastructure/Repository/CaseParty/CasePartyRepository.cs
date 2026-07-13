

namespace LegalFlow.Infrastructure.Repository.CaseParty
{
    public class CasePartyRepository : GenericRepository<Entities.Models.CaseParty>, ICasePartyRepository
    {
        public CasePartyRepository(AppDbContext dbContext) : base(dbContext)
        {
        }
    }

}
