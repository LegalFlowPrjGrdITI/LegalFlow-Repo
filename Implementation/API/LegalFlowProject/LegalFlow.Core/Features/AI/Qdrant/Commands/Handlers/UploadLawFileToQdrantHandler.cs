namespace LegalFlow.Core.Features.AI.Qdrant.Commands.Handlers;

public class UploadLawFileToQdrantHandler : ResponseHandler,
    IRequestHandler<UploadLawFileToQdrantCommand, Response<string>>
{
    private readonly IEnumerable<ITextExtractor> _extractors;
    private readonly LawChunker _chunker;
    private readonly IAIManager _aIManager;
    private readonly IWebHostEnvironment _environment;

    public UploadLawFileToQdrantHandler(
        IEnumerable<ITextExtractor> extractors,
        LawChunker chunker,
        IAIManager aiManager,
        IStringLocalizer<SharedResources> stringLocalizer,
        IWebHostEnvironment environment) : base(stringLocalizer)
    {
        _extractors = extractors;
        _chunker = chunker;
        _aIManager = aiManager;
        _environment = environment;
    }


    public async Task<Response<string>> Handle(UploadLawFileToQdrantCommand request, CancellationToken ct)
    {
        try
        {
            var ext = Path.GetExtension(request.Extention);

            var extractor = _extractors.FirstOrDefault(e => e.CanHandle(ext))
                ?? throw new NotSupportedException($"صيغة غير مدعومة: {ext}");


            var fullPath = Path.Combine(_environment.WebRootPath, request.PathFile);

            using var stream = File.OpenRead(fullPath);

            // Step 1 : Extract File
            var rawText = (await extractor.ExtractAsync(stream)).Text;

            // Step 2: chunk text 
            var rawChunks = _chunker.ChunkByArticles(rawText);

            // Step 3 : chunk each text original and clean text to save them
            var cleanedChunks = rawChunks
               .Select(chunk => _aIManager.TextCleaner.Clean(chunk))
               .ToList();

            // Step 4 : Embedding for cleaning text Only
            var vectors = new List<float[]>();

            const int batchSize = 100;

            for (int i = 0; i < cleanedChunks.Count; i += batchSize)
            {
                var batch = cleanedChunks.Skip(i).Take(batchSize);

                //embedding for each chunk in text
                var batchVectors = await _aIManager.Embedding.GetEmbeddingsAsync(batch);

                vectors.AddRange(batchVectors);
            }

            if (rawChunks.Count != vectors.Count)
                return BadRequest<string>("Mismatch between chunks and vectors count");

            // Step 5 : Save original text in qdrant with CleanedChunks` vectors
            await _aIManager.QdrantIndexer
                .IndexChunksAsync(new IndexChunksDTO()
                {
                    CategroyId = request.CategoryId,
                    CollectionName = request.CollectionName,
                    DocumentId = request.DocumentId,
                    PathFile = request.PathFile,
                    FileName = request.FileName,
                    Vectors = vectors,
                    Chunks = rawChunks
                });


            return Success<string>(null, null, message: "Success Upoload");
        }
        catch (Exception)
        {
            return BadRequest<string>("Fail Upoload");
        }
    }
}