
//using LegalFlow.Core.Extensions;
//using LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Commands.Models;
//using LegalFlow.Infrastructure.AI.Abstractions.ExtractText;

//namespace LegalFlow.Core.Features.AI.Qdrant.Commands.Handlers;

//// handler to upload file to qdrant 
//public class UploadLawFileToQdrantHandler : ResponseHandler,
//    IRequestHandler<UploadLawFileToQdrantCommand, Response<string>>
//{
//    #region Feilds
//    private readonly ITextExtractorFactory _extractorFactory;
//    private readonly LawChunker _chunker;
//    private readonly IMediator _mediator;
//    private readonly IAIManager _aIManager;
//    private readonly IWebHostEnvironment _environment;

//    #endregion

//    #region CTORS
//    public UploadLawFileToQdrantHandler(
//        ITextExtractorFactory extractorFactory,
//        LawChunker chunker,
//        IAIManager aiManager,
//        IStringLocalizer<SharedResources> stringLocalizer,
//        IWebHostEnvironment environment,
//        IMediator mediator) : base(stringLocalizer)
//    {
//        _extractorFactory = extractorFactory;
//        _chunker = chunker;
//        _aIManager = aiManager;
//        _environment = environment;
//        _mediator = mediator;
//    }

//    #endregion

//    public async Task<Response<string>> Handle(UploadLawFileToQdrantCommand request, CancellationToken ct)
//    {
//        try
//        {
//            var ext = Path.GetExtension(request.Extension);
//            var extractor = _extractorFactory.Resolve(ext); // throws NotSupportedException if unsupported

//            var fullPath = Path.Combine(_environment.WebRootPath, request.PathFile);
//            using var stream = File.OpenRead(fullPath);

//            // Step 1 : Extract File — same call for pdf / docx / image now
//            var extracted = await extractor.ExtractAsync(stream, fullPath);
//            var rawText = extracted.Text;

//            // Step 2: chunk text 
//            var rawChunks = _chunker.ChunkByArticles(rawText);

//            // Step 3 : chunk each text original and clean text to save them
//            var cleanedChunks = rawChunks
//               .Select(chunk => _aIManager.TextCleaner.Clean(chunk))
//               .ToList();

//            // Step 4 : Embedding for cleaning text Only
//            var vectors = new List<float[]>();

//            const int batchSize = 100;

//            for (int i = 0; i < cleanedChunks.Count; i += batchSize)
//            {
//                var batch = cleanedChunks.Skip(i).Take(batchSize);

//                //embedding for each chunk in text
//                var batchVectors = await _aIManager.Embedding.GetEmbeddingsAsync(batch);

//                vectors.AddRange(batchVectors);
//            }

//            if (rawChunks.Count != vectors.Count)
//                return BadRequest<string>("Mismatch between chunks and vectors count");

//            // Step 5 : Save original text in qdrant with CleanedChunks` vectors
//            await _aIManager.QdrantIndexer.IndexChunksAsync(new IndexChunksDTO
//            {
//                CollectionName = request.CollectionType.ToCollectionName(),
//                DocumentId = request.DocumentId,
//                CategoryId = request.CategoryId,
//                Category = request.Category,

//                LawyerId = request.LawyerId,
//                CaseId = request.CaseId,
//                ConsultationId = request.ConsultationId,

//                FileName = request.FileName,
//                PathFile = request.PathFile,

//                Chunks = cleanedChunks,
//                Vectors = vectors
//            });

//            await _mediator.Send(new UpdateDocumentStatusCommand()
//            {
//                DocumentId = request.DocumentId,
//                Status = DocumentStatus.Completed,
//                ErrorMessage = null
//            });

//            return Success<string>(null, null, message: "تمت معالحة الملف بنجاح");
//        }
//        catch (Exception)
//        {
//            // mark document as Failed
//            var jobId = BackgroundJob.Enqueue<IMediator>(
//                svc => svc.Send(new UpdateDocumentStatusCommand()
//                {
//                    DocumentId = request.DocumentId,
//                    Status = DocumentStatus.Failed,
//                    ErrorMessage = "برجاء اعداة رفع الملف مرة اخري لمعالجته"
//                })
//            );
//            return BadRequest<string>("فضل في معالجة الملف");
//        }
//    }
//}


using LegalFlow.Core.Extensions;
using LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Commands.Models;
using LegalFlow.Infrastructure.AI.Abstractions.ExtractText;

namespace LegalFlow.Core.Features.AI.Qdrant.Commands.Handlers;

public class UploadLawFileToQdrantHandler : ResponseHandler,
    IRequestHandler<UploadLawFileToQdrantCommand, Response<string>>
{
    #region Fields
    private readonly ITextExtractorFactory _extractorFactory;
    private readonly LawChunker _chunker;
    private readonly IMediator _mediator;
    private readonly IAIManager _aIManager;
    private readonly IWebHostEnvironment _environment;
    #endregion

    #region CTOR
    public UploadLawFileToQdrantHandler(
        ITextExtractorFactory extractorFactory,
        LawChunker chunker,
        IAIManager aiManager,
        IStringLocalizer<SharedResources> stringLocalizer,
        IWebHostEnvironment environment,
        IMediator mediator) : base(stringLocalizer)
    {
        _extractorFactory = extractorFactory;
        _chunker = chunker;
        _aIManager = aiManager;
        _environment = environment;
        _mediator = mediator;
    }
    #endregion

    public async Task<Response<string>> Handle(UploadLawFileToQdrantCommand request, CancellationToken ct)
    {
        try
        {
            var ext = Path.GetExtension(request.Extension);
            var extractor = _extractorFactory.Resolve(ext);

            var fullPath = Path.Combine(_environment.WebRootPath, request.PathFile);
            using var stream = File.OpenRead(fullPath);

            // Step 1: Extract Text from Document
            var extracted = await extractor.ExtractAsync(stream, fullPath);
            var rawText = extracted.Text;

            // Step 2: Chunk Raw Text by Articles
            var rawChunks = _chunker.ChunkByArticles(rawText);

            if (!rawChunks.Any())
                return BadRequest<string>("لم يتم العثور على محتوى قابل للمعالجة داخل الملف.");

            // Step 3: Clean text ONLY for Embedding generation
            var cleanedChunks = rawChunks
               .Select(chunk => _aIManager.TextCleaner.Clean(chunk))
               .ToList();

            // Step 4: Generate Embeddings using cleaned chunks
            var vectors = new List<float[]>();
            const int batchSize = 100;

            for (int i = 0; i < cleanedChunks.Count; i += batchSize)
            {
                var batch = cleanedChunks.Skip(i).Take(batchSize);
                var batchVectors = await _aIManager.Embedding.GetEmbeddingsAsync(batch);
                vectors.AddRange(batchVectors);
            }

            if (rawChunks.Count != vectors.Count)
                return BadRequest<string>("حدث عدم تطابق بين عدد النصوص المتجهة والـ Vectors.");

            // Step 5: Save RAW Chunks in Qdrant Payload along with the Vectors
            await _aIManager.QdrantIndexer.IndexChunksAsync(new IndexChunksDTO
            {
                CollectionName = request.CollectionType.ToCollectionName(),
                DocumentId = request.DocumentId,
                CategoryId = request.CategoryId,
                Category = request.Category,

                LawyerId = request.LawyerId,
                CaseId = request.CaseId,
                ConsultationId = request.ConsultationId,

                FileName = request.FileName,
                PathFile = request.PathFile,

                // تمرير rawChunks لضمان استرجاع النصوص بسياقها الكامل للـ LLM
                //Chunks = rawChunks,
                Chunks = cleanedChunks,
                Vectors = vectors
            });

            await _mediator.Send(new UpdateDocumentStatusCommand()
            {
                DocumentId = request.DocumentId,
                Status = DocumentStatus.Completed,
                ErrorMessage = null
            }, ct);

            return Success<string>(null, null, message: "تمت معالجة الملف بنجاح");
        }
        catch (Exception ex)
        {
            // Mark document as Failed using BackgroundJob
            BackgroundJob.Enqueue<IMediator>(
                svc => svc.Send(new UpdateDocumentStatusCommand()
                {
                    DocumentId = request.DocumentId,
                    Status = DocumentStatus.Failed,
                    ErrorMessage = "برجاء إعادة رفع الملف مرة أخرى لمعالجته"
                }, CancellationToken.None)
            );

            return BadRequest<string>("فشل في معالجة الملف");
        }
    }
}
