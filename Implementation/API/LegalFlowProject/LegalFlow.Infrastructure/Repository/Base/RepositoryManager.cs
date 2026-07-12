
namespace LegalFlow.Infrastructure.Repository.Base;

public class RepositoryManager : IRepositoryManager
{
    private readonly Lazy<IRefreshTokenRepository> _refreshTokenRepository;

    private readonly Lazy<IDocumentRepository> _documentRepository;
    private readonly Lazy<IQdrantIndexer> _qdrantIndexer;
    private readonly Lazy<IEmbedding> _embedding;


    public RepositoryManager(AppDbContext context, QdrantClient _client, HttpClient httpClient, EmbeddingClient embeddingClient)
    {
        _refreshTokenRepository = new Lazy<IRefreshTokenRepository>(() => new RefreshTokenRepository(context));
        _documentRepository = new Lazy<IDocumentRepository>(() => new DocumentRepository(context));
        _qdrantIndexer = new Lazy<IQdrantIndexer>(() => new QdrantIndexer(_client));

        _embedding = new Lazy<IEmbedding>(() => new OpenAiEmbedding(httpClient, embeddingClient));

    }

    public IRefreshTokenRepository RefreshTokenRepository => _refreshTokenRepository.Value;
    public IDocumentRepository DocumentRepository => _documentRepository.Value;
    public IQdrantIndexer QdrantIndexer => _qdrantIndexer.Value;
    public IEmbedding Embedding => _embedding.Value;


}