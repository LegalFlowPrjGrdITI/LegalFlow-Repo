using LegalFlow.Infrastructure.IRepository.Cases;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Infrastructure.Repository.Cases
{
    public class CaseAssignmentRepository : GenericRepository<CaseAssignment>, ICaseAssignmentRepository
    {
        public CaseAssignmentRepository(AppDbContext dbContext) : base(dbContext) { }
    }
}
