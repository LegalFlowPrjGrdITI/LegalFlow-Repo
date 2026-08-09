using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Infrastructure.IRepository.Lawyers
{
    public interface ILawyerRepository:IGenericRepository<Lawyer>
    {


        Task<Lawyer?> GetLawyerDetailsAsync(Guid id);
        Task<List<Lawyer>> GetAllAsync(string? name, Guid? specializationId, int? minYears,
            int? maxYears);

    }
}
