

namespace LegalFlow.Infrastructure.Repository.Document
{
    public class DocumentRepository : GenericRepository<Entities.Models.Document>, IDocumentRepository
    {
        public DocumentRepository(AppDbContext dbContext) : base(dbContext)
        {
        }
    }
}
