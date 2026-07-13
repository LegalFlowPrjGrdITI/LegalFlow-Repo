using LegalFlow.Infrastructure.AI.Abstractions;
using LegalFlow.Infrastructure.AI.Results;
using System.Net.Http.Json;

namespace LegalFlow.Infrastructure.AI.Embedding;

public class OpenAiEmbedding : IEmbedding
{
    private readonly HttpClient _httpClient;
    private const string Model = "text-embedding-3-small";
    private readonly EmbeddingClient _embeddingClient;

    //  text-embedding-3-small (1536)
    //  text-embedding-3-large (3072)

    public OpenAiEmbedding(HttpClient httpClient, EmbeddingClient embeddingClient)
    {
        _httpClient = httpClient;
        _embeddingClient = embeddingClient;
    }

    public async Task<float[]> GetEmbeddingsAsync(string text)
    {
        OpenAIEmbedding embedding =
          await _embeddingClient.GenerateEmbeddingAsync(text);

        return embedding.ToFloats().ToArray();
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

