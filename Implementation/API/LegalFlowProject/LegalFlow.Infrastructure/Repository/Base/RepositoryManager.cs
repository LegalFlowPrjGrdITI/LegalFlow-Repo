using LegalFlow.Infrastructure.Implementation;
using LegalFlow.Infrastructure.IRepository.Auth;
using LegalFlow.Infrastructure.Repository.Auth;
using StackExchange.Redis;

public class RepositoryManager : IRepositoryManager
{
    private readonly Lazy<IRefreshTokenRepository> _refreshTokenRepository;

    private readonly Lazy<IProductRepository> _productRepository;

    private readonly Lazy<ICategoryRepository> _categoryRepository;

    public RepositoryManager(AppDbContext context, IConnectionMultiplexer redis)
    {
        _refreshTokenRepository = new Lazy<IRefreshTokenRepository>(() => new RefreshTokenRepository(context));

        _productRepository = new Lazy<IProductRepository>(() => new ProductRepository(context));

        _categoryRepository = new Lazy<ICategoryRepository>(() => new CategoryRepository(context));

    }

    public IRefreshTokenRepository RefreshTokenRepository => _refreshTokenRepository.Value;

    public IProductRepository ProductRepository => _productRepository.Value;

    public ICategoryRepository CategoryRepository => _categoryRepository.Value;

}