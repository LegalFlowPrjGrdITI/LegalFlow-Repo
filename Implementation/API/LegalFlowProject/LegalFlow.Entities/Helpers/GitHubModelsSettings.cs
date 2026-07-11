namespace LegalFlow.Entities.Helpers;

public class GitHubModelsSettings
{
    public string Endpoint { get; set; } = "https://models.github.ai/inference";

    public string Token { get; set; } = default!;

    public string EmbeddingModel { get; set; } = "openai/text-embedding-3-large";
}