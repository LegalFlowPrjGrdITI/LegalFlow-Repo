
using Hangfire;
using LegalFlow.Core.Features.DocumentsManage.Command.Models;
using LegalFlow.Entities.Enums.Docs;

namespace LegalFlow.Core.Features.AI.Qdrant.Commands.Handlers;

public class UploadLawFileHandler : ResponseHandler,
    IRequestHandler<UploadLawFileCommand, Response<string>>
{
    private readonly IEnumerable<ITextExtractor> _extractors;
    private readonly LawChunker _chunker;
    private readonly IAIManager _aIManager;
    private readonly IMediator _mediator;

    public UploadLawFileHandler(
        IEnumerable<ITextExtractor> extractors,
        LawChunker chunker,
        IAIManager aiManager,
        IStringLocalizer<SharedResources> stringLocalizer,
        IMediator mediator) : base(stringLocalizer)
    {
        _extractors = extractors;
        _chunker = chunker;
        _aIManager = aiManager;
        _mediator = mediator;
    }


    public async Task<Response<string>> Handle(UploadLawFileCommand request, CancellationToken ct)
    {
        try
        {
            //var ext = Path.GetExtension(request.Extention);

            //var extractor = _extractors.FirstOrDefault(e => e.CanHandle(ext))
            //    ?? throw new NotSupportedException($"صيغة غير مدعومة: {ext}");

            //using var stream = File.OpenRead(request.PathFile);

            //// Step 1 : Extract File
            //var rawText = (await extractor.ExtractAsync(stream)).Text;

            //// Step 2: chunk text 
            //var rawChunks = _chunker.ChunkByArticles(rawText);

            //// Step 3 : chunk each text original and clean text to save them
            //var cleanedChunks = rawChunks
            //   .Select(chunk => _aIManager.TextCleaner.Clean(chunk))
            //   .ToList();

            //// Step 4 : Embedding for cleaning text Only
            //var vectors = new List<float[]>();

            //const int batchSize = 100;

            //for (int i = 0; i < cleanedChunks.Count; i += batchSize)
            //{
            //    var batch = cleanedChunks.Skip(i).Take(batchSize);

            //    //embedding for each chunk in text
            //    var batchVectors = await _aIManager.Embedding.GetEmbeddingsAsync(batch);

            //    vectors.AddRange(batchVectors);
            //}

            //if (rawChunks.Count != vectors.Count)
            //    return BadRequest<string>("Mismatch between chunks and vectors count");

            //// Step 5 : Save original text in qdrant with CleanedChunks` vectors
            //await _aIManager.QdrantIndexer
            //    .IndexChunksAsync(new IndexChunksDTO()
            //    {
            //        CategroyId = request.CategoryId,
            //        DocumentId = request.DocumentId,
            //        PathFile = request.PathFile,
            //        FileName = request.FileName,
            //        Vectors = vectors,
            //        Chunks = rawChunks
            //    });


            await _mediator.Send(
                new UploadLawFileToQdrantCommand(
                    request.FileName, request.PathFile,
                    request.Extention, request.CollectionName,
                    request.CategoryId,
                    request.DocumentId));

            // mark document as completed
            var jobId = BackgroundJob.Enqueue<IMediator>(
                svc => svc.Send(new UpdateDocumentStatusCommand()
                {
                    DocumentId = Guid.Parse(request.DocumentId),
                    Status = DocumentStatus.Completed,
                    ErrorMessage = null
                })
            );
            return Success<string>(null, null, message: "Success Upoload");
        }
        catch (Exception)
        {

            // mark document as Failed
            var jobId = BackgroundJob.Enqueue<IMediator>(
                svc => svc.Send(new UpdateDocumentStatusCommand()
                {
                    DocumentId = Guid.Parse(request.DocumentId),
                    Status = DocumentStatus.Failed,
                    ErrorMessage = "برجاء اعداة رفع الملف مرة اخري لمعالجته"
                })
            );
            return BadRequest<string>("Fail Upoload");
        }
    }
}