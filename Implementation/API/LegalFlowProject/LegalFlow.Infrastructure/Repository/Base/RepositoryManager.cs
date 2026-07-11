
using LegalFlow.Infrastructure.IRepository.Auth;
using LegalFlow.Infrastructure.Repository.Auth;


public class RepositoryManager : IRepositoryManager
{
    private readonly Lazy<IRefreshTokenRepository> _refreshTokenRepository;


    public RepositoryManager(AppDbContext context)
    {
        _refreshTokenRepository = new Lazy<IRefreshTokenRepository>(() => new RefreshTokenRepository(context));

    }

    public IRefreshTokenRepository RefreshTokenRepository => _refreshTokenRepository.Value;


}