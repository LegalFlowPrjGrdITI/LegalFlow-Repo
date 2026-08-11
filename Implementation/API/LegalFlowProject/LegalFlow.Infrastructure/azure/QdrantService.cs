using LegalFlow.Infrastructure.IRepository.azure;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace LegalFlow.Infrastructure.azure
{
    public class QdrantService : IVectorStoreService
    {
        private readonly HttpClient _httpClient;
        private const string CollectionName = "legalflow_documents";

        public QdrantService(HttpClient httpClient)
        {
            _httpClient = httpClient; // BaseAddress متظبطة في Program.cs
        }

        public async Task StoreAsync(int documentId, int chunkIndex, string text, float[] vector)
        {
            var pointId = Guid.NewGuid();

            var payload = new
            {
                points = new[]
                {
                new
                {
                    id = pointId,
                    vector = vector,
                    payload = new
                    {
                        DocumentId = documentId,
                        ChunkIndex = chunkIndex,
                        Text = text
                    }
                }
            }
            };

            var response = await _httpClient.PutAsJsonAsync(
                $"/collections/{CollectionName}/points", payload);

            response.EnsureSuccessStatusCode();
        }
    }
}
