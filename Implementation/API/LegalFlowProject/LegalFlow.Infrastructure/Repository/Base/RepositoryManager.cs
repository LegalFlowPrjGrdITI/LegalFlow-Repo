using LegalFlow.Infrastructure.IRepository.Auth;
using LegalFlow.Infrastructure.Repository.Auth;

public class RepositoryManager : IRepositoryManager
{
    private readonly Lazy<IRefreshTokenRepository> _refreshTokenRepository;


    public RepositoryManager(AppDbContext context, IConnectionMultiplexer redis)
    {
        _refreshTokenRepository = new Lazy<IRefreshTokenRepository>(() => new RefreshTokenRepository(context));
<<<<<<< Updated upstream

        _productRepository = new Lazy<IProductRepository>(() => new ProductRepository(context));

        _categoryRepository = new Lazy<ICategoryRepository>(() => new CategoryRepository(context));
=======
>>>>>>> Stashed changes

    }

    public IRefreshTokenRepository RefreshTokenRepository => _refreshTokenRepository.Value;


}