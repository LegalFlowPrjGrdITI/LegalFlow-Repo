namespace LegalFlow.Infrastructure.AI.Results;

public sealed class OcrResult
{
    public string Text { get; init; } = string.Empty;
    public float MeanConfidence { get; init; }
}
