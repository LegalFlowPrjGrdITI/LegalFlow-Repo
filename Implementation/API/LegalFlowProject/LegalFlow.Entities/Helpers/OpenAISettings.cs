namespace LegalFlow.Entities.Helpers;

public sealed class OpenAISettings
{
    public string ApiKey { get; set; } = default!;
    public string CompletionModel { get; set; } = default!;

    public string EmbeddingModel { get; set; } = default!;
}