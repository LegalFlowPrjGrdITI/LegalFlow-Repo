namespace LegalFlow.Core.Features.AI.Embedding.Commands.Models;

public sealed record CreateGithubEmbeddingCommand(string Text)
    : IRequest<float[]>;


public class EmbeddingResponse
{
    public List<EmbeddingData> Data { get; set; } = [];
}
public class EmbeddingData
{
    public int Index { get; set; }

    public float[] Embedding { get; set; } = [];
}
