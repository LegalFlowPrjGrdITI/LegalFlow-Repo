using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace LegalFlow.Core.Features.AI.FilePipeLineFeatrure.Abstractions.Implementations;

public interface IEmbeddingService
{
    Task<List<float[]>> GetEmbeddingsAsync(IEnumerable<string> texts);
}

public class OpenAiEmbeddingService : IEmbeddingService
{
    private readonly HttpClient _httpClient;
    private const string Model = "text-embedding-3-small";
    // 3072 dims, او text-embedding-3-small (1536)

    public OpenAiEmbeddingService(HttpClient httpClient)
    {
        _httpClient = httpClient; // BaseAddress + Authorization header متظبطين في DI
    }

    public async Task<List<float[]>> GetEmbeddingsAsync(IEnumerable<string> texts)
    {
        var request = new
        {
            model = Model,
            input = texts.ToArray()
        };

        var response = await _httpClient.PostAsJsonAsync("v1/embeddings", request);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<OpenAiEmbeddingResponse>();
        return result!.Data.Select(d => d.Embedding).ToList();
    }
}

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