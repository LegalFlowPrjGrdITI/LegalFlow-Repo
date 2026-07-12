using LegalFlow.Core.Features.AI.Qdrant.Commands.Models;
using LegalFlow.Infrastructure.AI.Chunks;
using LegalFlow.Infrastructure.IRepository.AI;

namespace LegalFlow.Core.Features.AI.Qdrant.Commands.Handlers;

public class UploadLawFileHandler : ResponseHandler, IRequestHandler<UploadLawFileCommand, Response<string>>
{
    private readonly IEnumerable<ITextExtractor> _extractors;
    private readonly LawChunker _chunker;
    private readonly IRepositoryManager _repositoryManager;
    private readonly IStringLocalizer<SharedResources> _sharedResources;

    public UploadLawFileHandler(
        IEnumerable<ITextExtractor> extractors,
        LawChunker chunker,
        IRepositoryManager repositoryManager,
        IStringLocalizer<SharedResources> stringLocalizer) : base(stringLocalizer)
    {
        _extractors = extractors;
        _chunker = chunker;
        _repositoryManager = repositoryManager;
        _sharedResources = stringLocalizer;
    }


    public async Task<Response<string>> Handle(UploadLawFileCommand request, CancellationToken ct)
    {
        try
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
                var batchVectors = await _repositoryManager.Embedding.GetEmbeddingsAsync(batch);
                vectors.AddRange(batchVectors);
            }

            await _repositoryManager.QdrantIndexer.IndexChunksAsync(request.FileName, request.LawName, chunks, vectors);

            return Success<string>(null, null, message: "Success Upoload");

        }
        catch (Exception)
        {
            return BadRequest<string>("Fail Upoload");

            throw;
        }
    }
}