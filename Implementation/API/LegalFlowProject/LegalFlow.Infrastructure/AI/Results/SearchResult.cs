using Qdrant.Client.Grpc;

namespace LegalFlow.Infrastructure.AI.Results;


public sealed class SearchResult
{
    public Guid? Id { get; set; }
    public Guid DocumentId { get; set; }
    public string Text { get; set; } = string.Empty;
    public string? SourceFile { get; set; } = string.Empty;
    public float Score { get; set; }
    public int ChunkIndex { get; set; }
}
public sealed class SearchRequestDTO
{
    public List<string> CollectionNames { get; set; }
    public float[] Vector { get; set; }
    public Filter QdrantFilter { get; set; }
    public long TopKPerSection { get; set; }
}
