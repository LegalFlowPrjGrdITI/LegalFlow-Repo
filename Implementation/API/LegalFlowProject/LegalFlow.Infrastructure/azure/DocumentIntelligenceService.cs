using Azure;
using Azure.AI.DocumentIntelligence;
using LegalFlow.Infrastructure.IRepository.azure;
using Microsoft.Extensions.Configuration;
using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace LegalFlow.Infrastructure.azure
{
    public class DocumentIntelligenceService : IDocumentIntelligenceService
    {
        private readonly DocumentIntelligenceClient _client;

        public DocumentIntelligenceService(IConfiguration config)
        {
            var endpoint = config["AzureDocumentIntelligence:Endpoint"];
            var key = config["AzureDocumentIntelligence:Key"];

            _client = new DocumentIntelligenceClient(
                new Uri(endpoint),
                new AzureKeyCredential(key));
        }

        public async Task<string> ExtractTextAsync(Stream fileStream)
        {
            // لازم تحويل الـ Stream لـ BinaryData الأول
            BinaryData content = await BinaryData.FromStreamAsync(fileStream);

            Operation<AnalyzeResult> operation = await _client.AnalyzeDocumentAsync(
                WaitUntil.Completed,
                "prebuilt-read", // أو prebuilt-layout لو عايزة جداول
                content);

            AnalyzeResult result = operation.Value;
            var sb = new StringBuilder();

            foreach (var page in result.Pages)
            {
                foreach (var line in page.Lines)
                {
                    sb.AppendLine(line.Content);
                }
            }

            return sb.ToString();
        }
    }
}