
using LegalFlow.Infrastructure.IRepository.Consultations;

namespace LegalFlow.Infrastructure.Repositories;

public class ConsultationFeeRepository : GenericRepository<ConsultationFee>, IConsultationFeeRepository
{
    public ConsultationFeeRepository(AppDbContext dbContext) : base(dbContext)
    {
    }
}