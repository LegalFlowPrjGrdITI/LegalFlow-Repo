using LegalFlow.Entities.Enums.AI;
using Qdrant.Client.Grpc;

namespace LegalFlow.Infrastructure.AI.Abstractions;

public interface IQdrantIndexer
{
    Task CreateCollectionAsync(string collectionName);
    Task CreateCollectionAsync(string collectionName, CollectionType type);

    Task CreateCollectionIfNotExistsAsync(string collectionName);
    Task DeleteCollectionAsync(string collectionName);

    Task IndexChunksAsync(IndexChunksDTO indexChunksDTO);

    Task<List<SearchResult>> SearchAsync(SearchRequestDTO searchRequestDTO);
    Task<List<SearchResult>> SearchAsync(float[] vector, int limit);

    // Fetch ALL chunks of a single document (ordered by chunk index) without vector search.
    // Used to give the model the full document so it can answer direct AND indirect questions.
    Task<List<SearchResult>> GetAllChunksByDocumentAsync(string collectionName, Guid documentId, int maxChunks = 300);
    Task EnsurePayloadIndexesAsync();

    Task<bool> CollectionExistsAsync(string collectionName);
    Task DeleteDocumentAsync(Guid documentId);

    Task DeleteAsync(string collectionName, Filter filter);
}

