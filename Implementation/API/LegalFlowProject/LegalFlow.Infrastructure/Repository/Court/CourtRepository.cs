
namespace LegalFlow.Infrastructure.Repository.Court
{
    public class CourtRepository : GenericRepository<Entities.Models.Court>, ICourtRepository
    {
        public CourtRepository(AppDbContext dbContext) : base(dbContext)
        {
        }
    }
}
