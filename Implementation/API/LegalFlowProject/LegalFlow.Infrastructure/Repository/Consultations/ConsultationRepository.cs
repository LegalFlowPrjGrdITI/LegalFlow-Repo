

using LegalFlow.Infrastructure.IRepository.Consultations;

namespace LegalFlow.Infrastructure.Repository.Consultations
{
    public class ConsultationRepository : GenericRepository<Consultation>, IConsultationRepository
    {
        public ConsultationRepository(AppDbContext dbContext) : base(dbContext)
        {
        }
    }
}
