using System.Text.Json.Serialization;

namespace LegalFlow.Infrastructure.AI.Results;

public class OpenAiEmbeddingResponse
{
    [JsonPropertyName("data")]
    public List<OpenAiEmbeddingData> Data { get; set; } = new();
}

public class OpenAiEmbeddingData
{
    [JsonPropertyName("embedding")]
    public float[] Embedding { get; set; } = Array.Empty<float>();
}