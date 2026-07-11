using LegalFlow.Infrastructure.IRepository;

namespace LegalFlow.Infrastructure.Repository;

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
