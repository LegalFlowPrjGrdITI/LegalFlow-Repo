using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Infrastructure.Repository.Specializations
{
    public class SpecializationRepository:ISpecializationRepository
    {
        private readonly AppDbContext context;

        public SpecializationRepository(AppDbContext context)
        {
            this.context = context;
        }
        public async Task<List<Specialization>> GetAllAsync(
    CancellationToken cancellationToken = default)
        {
            return await context.Specializations
                .AsNoTracking()
                .OrderBy(x => x.Name)
                .ToListAsync(cancellationToken);
        }
    }
}
