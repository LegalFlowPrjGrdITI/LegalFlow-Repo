using System;
using System.Collections.Generic;
using System.Text;
using LegalFlow.Infrastructure.IRepository.Users;
namespace LegalFlow.Infrastructure.IRepository.Users
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        protected readonly AppDbContext dbContext;

        public UserRepository(AppDbContext dbContext) : base(dbContext)
        {

            this.dbContext = dbContext;

        }


    }


}
