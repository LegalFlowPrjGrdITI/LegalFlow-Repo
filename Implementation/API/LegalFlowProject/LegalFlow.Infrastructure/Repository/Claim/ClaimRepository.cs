

namespace LegalFlow.Infrastructure.Repository.Claim
{
    public class ClaimRepository : GenericRepository<Entities.Models.Claim>, IClaimRepository
    {
        public ClaimRepository(AppDbContext dbContext) : base(dbContext)
        {
        }
    }
}
