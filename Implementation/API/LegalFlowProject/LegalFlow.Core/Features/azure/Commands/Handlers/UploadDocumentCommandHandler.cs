using LegalFlow.Core.Features.azure.Commands.Models;
using LegalFlow.Infrastructure.IRepository.azure;
using System;
using System.Collections.Generic;
using System.Text;

namespace LegalFlow.Core.Features.azure.Commands.Handlers
{
    public class UploadDocumentCommandHandler
     : IRequestHandler<UploadDocumentCommand, UploadDocumentResult>
    {
        private readonly IDocumentIntelligenceService _docIntelligence;
        private readonly IChunkingService _chunking;
        private readonly IEmbeddingService _embedding;
        private readonly IVectorStoreService _vectorStore;

        public UploadDocumentCommandHandler(
            IDocumentIntelligenceService docIntelligence,
            IChunkingService chunking,
            IEmbeddingService embedding,
            IVectorStoreService vectorStore)
        {
            _docIntelligence = docIntelligence;
            _chunking = chunking;
            _embedding = embedding;
            _vectorStore = vectorStore;
        }

        public async Task<UploadDocumentResult> Handle(
    UploadDocumentCommand request, CancellationToken cancellationToken)
        {
            using var stream = request.File.OpenReadStream();
            var fullText = await _docIntelligence.ExtractTextAsync(stream);

            var chunks = _chunking.SplitToChunks(fullText);

            for (int i = 0; i < chunks.Count; i++)
            {
                var vector = await _embedding.GetEmbeddingAsync(chunks[i]);
                await _vectorStore.StoreAsync(request.DocumentId, i, chunks[i], vector);
            }

            return new UploadDocumentResult
            {
                Success = true,
                ChunksCount = chunks.Count,
                ExtractedText = fullText   // النص الكامل هنا
            };
        }
    }
}
