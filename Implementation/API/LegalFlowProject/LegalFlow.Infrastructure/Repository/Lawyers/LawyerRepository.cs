using LegalFlow.Infrastructure.IRepository.Lawyers;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Infrastructure.Repository.Lawyers
{
    internal class LawyerRepository:GenericRepository<Lawyer>,ILawyerRepository
    {

        #region Constructors

        public LawyerRepository(AppDbContext dbContext):base(dbContext) 
        {


            

        }
        #endregion
    }
}
