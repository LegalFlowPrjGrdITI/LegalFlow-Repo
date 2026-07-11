using LegalFlow.Core.Features.AI.FilePipeLineFeatrure.Abstractions.Implementations;
using LegalFlow.Core.Features.AI.FilePipeLineFeatrure.Abstractions.Interfaces;

namespace LegalFlow.Core.Features.AI.Qdrant.Commands.Handlers;

public class UploadLawFileCommand : IRequest<Unit>
{
    public required Stream FileStream { get; init; }
    public required string FileName { get; init; }
    public required string LawName { get; init; }
}

public class UploadLawFileHandler : IRequestHandler<UploadLawFileCommand, Unit>
{
    private readonly IEnumerable<ITextExtractor> _extractors;
    private readonly LawChunker _chunker;
    private readonly IEmbeddingService _embeddingService;
    private readonly QdrantIndexer _indexer;

    public UploadLawFileHandler(
        IEnumerable<ITextExtractor> extractors,
        LawChunker chunker,
        IEmbeddingService embeddingService,
        QdrantIndexer indexer)
    {
        _extractors = extractors;
        _chunker = chunker;
        _embeddingService = embeddingService;
        _indexer = indexer;
    }

    public async Task<Unit> Handle(UploadLawFileCommand request, CancellationToken ct)
    {
        var ext = Path.GetExtension(request.FileName);
        var extractor = _extractors.FirstOrDefault(e => e.CanHandle(ext))
            ?? throw new NotSupportedException($"صيغة غير مدعومة: {ext}");

        var text = (await extractor.ExtractAsync(request.FileStream)).Text;
        var chunks = _chunker.ChunkByArticles(text);

        // OpenAI بيقبل حتى 2048 نص في الطلب الواحد، لكن الأفضل تقسم على batches
        var vectors = new List<float[]>();
        const int batchSize = 100;
        for (int i = 0; i < chunks.Count; i += batchSize)
        {
            var batch = chunks.Skip(i).Take(batchSize);
            var batchVectors = await _embeddingService.GetEmbeddingsAsync(batch);
            vectors.AddRange(batchVectors);
        }

        await _indexer.IndexChunksAsync(request.FileName, request.LawName, chunks, vectors);

        return Unit.Value;
    }
}