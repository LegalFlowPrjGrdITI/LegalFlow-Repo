using LegalFlow.Infrastructure.AI.Embedding;
using LegalFlow.Infrastructure.AI.Qdrant;
using LegalFlow.Infrastructure.IRepository.Auth;

namespace LegalFlow.Infrastructure.IRepository.Base;

public interface IRepositoryManager
{
    IRefreshTokenRepository RefreshTokenRepository { get; }
    IDocumentRepository DocumentRepository { get; }

    public IQdrantIndexer QdrantIndexer { get; }
    public IEmbedding Embedding { get; }

}