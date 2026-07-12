using LegalFlow.Infrastructure.IRepository.Documents;
using LegalFlow.Infrastructure.Repository.Documents;

namespace LegalFlow.Infrastructure.Repository.Base;

public class RepositoryManager : IRepositoryManager
{
    private readonly Lazy<IRefreshTokenRepository> _refreshTokenRepository;

    #region Documents

    private readonly Lazy<IDocumentRepository> _documentRepository;
    private readonly Lazy<IDocumentCategoryRepository> _documentCategoryRepository;

    #endregion

    public RepositoryManager(AppDbContext context, QdrantClient _client)
    {
        _refreshTokenRepository = new Lazy<IRefreshTokenRepository>(() => new RefreshTokenRepository(context));

        #region Documents
        _documentRepository = new Lazy<IDocumentRepository>(() => new DocumentRepository(context));
        _documentCategoryRepository = new Lazy<IDocumentCategoryRepository>(() => new DocumentCategoryRepository(context));
        #endregion
    }

    public IRefreshTokenRepository RefreshTokenRepository => _refreshTokenRepository.Value;


    #region Documents
    public IDocumentRepository DocumentRepository => _documentRepository.Value;
    public IDocumentCategoryRepository DocumentCategoryRepository => _documentCategoryRepository.Value;

    #endregion
}