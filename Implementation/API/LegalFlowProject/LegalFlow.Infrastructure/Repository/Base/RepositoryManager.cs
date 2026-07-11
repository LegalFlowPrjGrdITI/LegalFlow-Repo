
using LegalFlow.Infrastructure.IRepository;
using LegalFlow.Infrastructure.IRepository.Auth;
using LegalFlow.Infrastructure.Repository.Auth;


public class RepositoryManager : IRepositoryManager
{
    private readonly Lazy<IRefreshTokenRepository> _refreshTokenRepository;

    private readonly Lazy<IDocumentRepository> _documentRepository;


    public RepositoryManager(AppDbContext context)
    {
        _refreshTokenRepository = new Lazy<IRefreshTokenRepository>(() => new RefreshTokenRepository(context));
        _documentRepository = new Lazy<IDocumentRepository>(() => new DocumentRepository(context));

    }

    public IRefreshTokenRepository RefreshTokenRepository => _refreshTokenRepository.Value;
    public IDocumentRepository DocumentRepository => _documentRepository.Value;


}