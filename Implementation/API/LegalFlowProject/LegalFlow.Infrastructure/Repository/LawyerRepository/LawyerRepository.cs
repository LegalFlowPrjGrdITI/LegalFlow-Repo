
using LegalFlow.Infrastructure.IRepository.ILawyerReprository;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace LegalFlow.Infrastructure.Repository.LawyerReprository
{
    public class LawyerRepository : GenericRepository<Lawyer>, ILawyerRepository
    {
        public LawyerRepository(AppDbContext dbContext) : base(dbContext)
        {
        }

   
    }
}
