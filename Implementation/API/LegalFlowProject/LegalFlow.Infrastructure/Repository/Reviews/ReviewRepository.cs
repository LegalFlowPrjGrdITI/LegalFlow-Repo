using LegalFlow.Infrastructure.IRepository.Reviews;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Infrastructure.Repository.Reviews
{
    public class ReviewRepository: GenericRepository<Review>, IReviewRepository
    {

        #region Constructors
        protected readonly AppDbContext dbContext;

        public ReviewRepository(AppDbContext dbContext)
            : base(dbContext)
        {
            this.dbContext = dbContext;
        }

        #endregion



    }
}
