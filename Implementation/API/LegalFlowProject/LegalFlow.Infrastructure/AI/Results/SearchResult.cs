namespace LegalFlow.Infrastructure.AI.Results;

public sealed class SearchResult
{
    public Guid DocumentId { get; set; }
    public string Text { get; set; } = string.Empty;
    public float Score { get; set; }
    public int ChunkIndex { get; set; }
}
