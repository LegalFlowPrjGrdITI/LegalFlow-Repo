using LegalFlow.Infrastructure.IRepository.azure;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace LegalFlow.Infrastructure.azure
{
    public class EmbeddingService : IEmbeddingService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public EmbeddingService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _apiKey = config["OpenAI:ApiKey"];
        }

        public async Task<float[]> GetEmbeddingAsync(string text)
        {
            var request = new HttpRequestMessage(HttpMethod.Post,
                "https://api.openai.com/v1/embeddings");

            request.Headers.Add("Authorization", $"Bearer {_apiKey}");
            request.Content = JsonContent.Create(new
            {
                input = text,
                model = "text-embedding-3-small"
            });

            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadFromJsonAsync<EmbeddingResponse>();
            return json.Data[0].Embedding;
        }

        private class EmbeddingResponse
        {
            public List<EmbeddingData> Data { get; set; }
        }

        private class EmbeddingData
        {
            public float[] Embedding { get; set; }
        }
    }
}
