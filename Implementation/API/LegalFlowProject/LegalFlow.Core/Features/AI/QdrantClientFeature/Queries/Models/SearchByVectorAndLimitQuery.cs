namespace LegalFlow.Core.Features.AI.QdrantClientFeature.Queries.Models;

public sealed record SearchByVectorAndLimitQuery(float[] Vector, int Limit = 5)
    : IRequest<List<SearchResult>>;

public sealed class SearchResult
{
    public Guid DocumentId { get; set; }
    public string Text { get; set; } = string.Empty;
    public float Score { get; set; }
    public int ChunkIndex { get; set; }
}