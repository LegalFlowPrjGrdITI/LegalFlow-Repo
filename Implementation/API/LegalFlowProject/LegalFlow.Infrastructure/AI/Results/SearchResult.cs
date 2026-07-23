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
    public float[] Vector { get; set; }
    public List<CollectionSearchDTO> Collections { get; init; } = [];
    public long TopKPerSection { get; set; }
}
public sealed class CollectionSearchDTO
{
    public required string CollectionName { get; init; }
    public Filter? Filter { get; init; }
}