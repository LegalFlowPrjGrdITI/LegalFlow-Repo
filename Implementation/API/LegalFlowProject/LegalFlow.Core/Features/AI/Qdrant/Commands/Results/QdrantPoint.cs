namespace LegalFlow.Core.Features.AI.Qdrant.Commands.Results;

public sealed class QdrantPoint
{
    public Guid Id { get; set; }
    public float[] Vector { get; set; } = [];
    public Dictionary<string, object> Payload { get; set; } = [];
}