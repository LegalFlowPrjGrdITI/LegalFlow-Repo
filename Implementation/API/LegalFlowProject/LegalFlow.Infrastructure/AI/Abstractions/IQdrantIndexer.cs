namespace LegalFlow.Infrastructure.AI.Abstractions;

public interface IQdrantIndexer
{
    Task CreateCollectionAsync(string collectionName);

    Task CreateCollectionIfNotExistsAsync(string collectionName);

    Task DeleteCollectionAsync(string collectionName);

    Task IndexChunksAsync(IndexChunksDTO indexChunksDTO);

    Task<List<SearchResult>> SearchAsync(SearchRequestDTO searchRequestDTO);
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
    public string? CollectionName { get; set; } = string.Empty;
    public List<string> Chunks { get; set; }
    public List<float[]> Vectors { get; set; }
}