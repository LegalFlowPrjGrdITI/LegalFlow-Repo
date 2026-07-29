//using LegalFlow.Core.Extensions;
//using LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Commands.Models;
//using LegalFlow.Infrastructure.AI.Abstractions.ExtractText;

//namespace LegalFlow.Core.Features.AI.Qdrant.Commands.Handlers;

//// handler to upload file to qdrant 
//public class UploadLawFileToQdrantHandler : ResponseHandler,
//    IRequestHandler<UploadLawFileToQdrantCommand, Response<string>>
//{
//    #region Feilds
//    private readonly IEnumerable<ITextExtractor> _extractors;
//    private readonly ITextExtractorFactory _extractorFactory;
//    private readonly LawChunker _chunker;
//    private readonly IMediator _mediator;
//    private readonly IAIManager _aIManager;
//    private readonly IWebHostEnvironment _environment;

//    #endregion

//    #region CTORS
//    public UploadLawFileToQdrantHandler(
//  IEnumerable<ITextExtractor> extractors,
//  LawChunker chunker,
//  IAIManager aiManager,
//  IStringLocalizer<SharedResources> stringLocalizer,
//  IWebHostEnvironment environment,
//  IMediator mediator,
//  ITextExtractorFactory extractorFactory) : base(stringLocalizer)
//    {
//        _extractors = extractors;
//        _chunker = chunker;
//        _aIManager = aiManager;
//        _environment = environment;
//        _mediator = mediator;
//        _extractorFactory = extractorFactory;
//    }

//    #endregion

//    public async Task<Response<string>> Handle(UploadLawFileToQdrantCommand request, CancellationToken ct)
//    {
//        try
//        {
//            var ext = Path.GetExtension(request.Extension);

//            var extractor = _extractors.FirstOrDefault(e => e.CanHandle(ext))
//                ?? throw new NotSupportedException($"صيغة غير مدعومة: {ext}");

//            var fullPath = Path.Combine(_environment.WebRootPath, request.PathFile);

//            using var stream = File.OpenRead(fullPath);

//            // Step 1 : Extract File
//            //string rawText = null;
//            //if (ext == ".pdf")
//            //    rawText = await extractor.ExtractAsync(stream, fullPath);
//            //else if (ext == ".docx")
//            //    rawText = (await extractor.ExtractAsync(stream)).Text;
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

