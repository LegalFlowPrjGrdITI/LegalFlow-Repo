using LegalFlow.Infrastructure.AI.Results;
using Qdrant.Client.Grpc;

namespace LegalFlow.Infrastructure.AI.Abstractions;

public interface IQdrantIndexer
{
    Task CreateCollectionAsync(string collectionName);

    Task CreateCollectionIfNotExistsAsync(string collectionName);

    Task DeleteCollectionAsync(string collectionName);

    Task IndexChunksAsync(IndexChunksDTO indexChunksDTO);

    Task<List<SearchResult>> SearchAsync(
        string collectionName,
        float[] vector,
        Filter filters,
        long topKPerSection);
    Task<List<SearchResult>> SearchAsync(float[] vector, int limit);
    Task EnsurePayloadIndexesAsync();

    Task<bool> CollectionExistsAsync(string collectionName);
}


public class IndexChunksDTO
{
    public string FileName { get; set; }
    public string PathFile { get; set; }
    public string DocumentId { get; set; }
    public string CategroyId { get; set; }
    public List<string> Chunks { get; set; }
    public List<float[]> Vectors { get; set; }
}