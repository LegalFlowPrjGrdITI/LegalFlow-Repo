using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Infrastructure.IRepository.Lawyers
{
    public interface ILawyerRepository:IGenericRepository<Lawyer>
    {

        Task<Lawyer> GetByIdAsync(Guid id);

    }
}
