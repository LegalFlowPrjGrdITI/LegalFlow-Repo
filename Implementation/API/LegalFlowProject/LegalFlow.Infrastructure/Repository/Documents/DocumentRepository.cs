using LegalFlow.Entities.Models.Docs;
using LegalFlow.Infrastructure.IRepository.Documents;

namespace LegalFlow.Infrastructure.Repository.Documents;

public class DocumentRepository : GenericRepository<Document>, IDocumentRepository
{
    #region Fields
    private readonly AppDbContext _dbContext;
    #endregion

    #region Constructors
    public DocumentRepository(AppDbContext dbContext) : base(dbContext)
    {
        _dbContext = dbContext;
    }
    #endregion

    #region Handle Functions

    #endregion
}
