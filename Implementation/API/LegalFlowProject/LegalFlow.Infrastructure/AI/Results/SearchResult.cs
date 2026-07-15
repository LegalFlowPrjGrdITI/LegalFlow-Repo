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
