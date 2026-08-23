using LegalFlow.Core.Features.AI.Structering.Queries.Models;
using LegalFlow.Core.Features.DocumentsManage.DocumentImprovement.Command.Models;
using LegalFlow.Infrastructure.AI.Constants;
using Microsoft.Extensions.Logging;
using Qdrant.Client;
using Qdrant.Client.Grpc;

namespace LegalFlow.Core.Features.DocumentsManage.DocumentImprovement.Command.Handlers;

public class IndexDocumentCommandHandler : ResponseHandler,
    IRequestHandler<IndexDocumentCommand, Response<bool>>
{
    private readonly AppDbContext _context;
    private readonly LawChunker _chunker;
    private readonly IMediator _mediator;
    private readonly IAIManager _aIManager;
    private readonly QdrantClient _qdrantClient;
    private readonly ILogger<IndexDocumentCommandHandler> _logger;

    public IndexDocumentCommandHandler(
        IStringLocalizer<SharedResources> stringLocalizer,
        AppDbContext context,
        IAIManager embeddingService,
        QdrantClient qdrantClient,
        ILogger<IndexDocumentCommandHandler> logger,
        IMediator mediator,
        LawChunker chunker) : base(stringLocalizer)
    {
        _context = context;
        _aIManager = embeddingService;
        _qdrantClient = qdrantClient;
        _logger = logger;
        _mediator = mediator;
        _chunker = chunker;
    }

    public async Task<Response<bool>> Handle(IndexDocumentCommand request, CancellationToken cancellationToken)
    {
        var UserId = request.UserId;

        // 1. Fetch document with sections and fields
        var document = await _context.Documents
            .Include(d => d.Case)
            .Include(d => d.Sections)
                .ThenInclude(s => s.Fields)
                    .ThenInclude(f => f.Values)
            .FirstOrDefaultAsync(d => d.Id == request.DocumentId && d.CreatedByUserId == UserId, cancellationToken);

        // المستند مش لازم يكون مربوط بقضية — البحث بيغطي كل مستندات المحامي
        if (document is null)
        {
            _logger.LogWarning("Document not found or unauthorized. DocId: {DocId}", request.DocumentId);
            return NotFound<bool>("المستند غير موجود");
        }

        string fullContent = string.Empty;

        // 2. Extract full content text from document sections if present
        if (document.Sections.Any())
        {
            fullContent = string.Join("\n\n", document.Sections
                .OrderBy(s => s.Order)
                .Select(section =>
                {
                    var sectionTitle = section.Title;
                    var fieldsText = string.Join("\n", section.Fields
                        .OrderBy(f => f.Order)
                        .Select(field =>
                        {
                            var label = field.Label;
                            var valuesText = string.Join(", ", field.Values
                                .OrderBy(v => v.Order)
                                .Select(v => v.Value));

                            return string.IsNullOrWhiteSpace(label)
                                ? valuesText
                                : $"{label}: {valuesText}";
                        }));

                    return $"{sectionTitle}\n{fieldsText}".Trim();
                }));
        }

        // Fallback: If no sections exist, read physical file and perform OCR/Text Extraction
        // ملاحظة: FilePath متخزّن أحيانًا نسبي وأحيانًا مطلق، و IFileStorage بيحلّ الحالتين
        if (string.IsNullOrWhiteSpace(fullContent) && !string.IsNullOrWhiteSpace(document.FilePath))
        {
            _logger.LogInformation("No sections found for DocId: {DocId}. Extracting text from physical file: {FilePath}", document.Id, document.FilePath);

            try
            {
                await using var fileStream = await _aIManager.FileStorage.OpenReadAsync(document.FilePath);

                var formFile = new FormFile(fileStream, 0, fileStream.Length, "file", document.FileName)
                {
                    Headers = new HeaderDictionary(),
                    ContentType = document.ContentType ?? "application/octet-stream"
                };

                var ocrResult = await _mediator.Send(new OCRExtractFileTextQuery(formFile), cancellationToken);

                if (ocrResult?.Data is not null)
                    fullContent = ocrResult.Data.Text ?? string.Empty;
            }
            catch (FileNotFoundException)
            {
                _logger.LogWarning("Physical file missing, skipping OCR. FilePath: {FilePath}", document.FilePath);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to extract text using OCR for FilePath: {FilePath}", document.FilePath);
            }
        }

        if (string.IsNullOrWhiteSpace(fullContent))
        {
            _logger.LogWarning("Document has no extractable text content to index. DocId: {DocId}", request.DocumentId);
            return BadRequest<bool>("المستند لا يحتوي على نص صريح لفهرسته");
        }

        // 3. Split text into overlapping chunks (e.g. 1000 characters per chunk)
        //var chunks = SplitTextIntoChunks(fullContent, chunkSize: 1000, overlap: 150);



        // Step 2: Chunk Raw Text by Articles
        var chunks = _chunker.ChunkByArticles(fullContent);

        if (!chunks.Any())
            return BadRequest<bool>("لم يتم العثور على محتوى قابل للمعالجة داخل الملف.");

        // ترويسة بتتحط قبل كل chunk عشان البحث باسم الملف أو باسم القضية يلاقي المستند
        var headerBuilder = new StringBuilder();
        headerBuilder.AppendLine($"اسم المستند: {document.FileName}");

        if (document.Case is not null)
        {
            headerBuilder.AppendLine($"القضية: {document.Case.Title}");
            headerBuilder.AppendLine($"رقم القضية: {document.Case.Number}");
        }

        var header = headerBuilder.ToString();

        // Step 3: Clean text ONLY for Embedding generation
        var cleanedChunks = chunks
           .Select(chunk => header + _aIManager.TextCleaner.Clean(chunk))
           .ToList();

        var pointsToUpsert = new List<PointStruct>();

        // 4. Generate embeddings for each chunk and construct Qdrant points
        foreach (var chunk in cleanedChunks)
        {
            var vector = await _aIManager.Embedding.GetEmbeddingsAsync(chunk);

            var point = new PointStruct
            {
                Id = Guid.NewGuid(),
                Vectors = vector,
                Payload =
                {
                    [PayloadKeys.CaseId] = document.CaseId?.ToString() ?? string.Empty,
                    [PayloadKeys.DocumentId] = document.Id.ToString(),
                    [PayloadKeys.LawyerId] = UserId.ToString(),
                    [PayloadKeys.TextType] = "DocumentChunk",
                    [PayloadKeys.TextContent] = chunk,
                    [PayloadKeys.Title] = document.FileName
                }
            };

            pointsToUpsert.Add(point);
        }

        // 5. امسح أي نقاط قديمة للمستند ده قبل الكتابة — الفهرسة لازم تكون idempotent
        var deleteFilter = new Filter();
        deleteFilter.Must.Add(Conditions.MatchKeyword(PayloadKeys.DocumentId, document.Id.ToString()));

        try
        {
            await _qdrantClient.DeleteAsync(
                collectionName: "lawyer-client-documents",
                filter: deleteFilter,
                cancellationToken: cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "تعذر حذف النقاط القديمة للمستند {DocId} قبل إعادة الفهرسة.", document.Id);
        }

        // 6. Batch upsert chunks into Qdrant
        await _qdrantClient.UpsertAsync(
            collectionName: "lawyer-client-documents",
            points: pointsToUpsert,
            cancellationToken: cancellationToken
        );

        _logger.LogInformation("Successfully indexed {ChunkCount} chunks for DocumentId: {DocId}", pointsToUpsert.Count, document.Id);
        return Success(true, "تم إدراج المستند في محرك البحث بنجاح");
    }

    /// <summary>
    /// Helper method to split large texts into sliding window chunks
    /// </summary>
    private static List<string> SplitTextIntoChunks(string text, int chunkSize, int overlap)
    {
        var chunks = new List<string>();
        if (string.IsNullOrWhiteSpace(text)) return chunks;

        int start = 0;
        while (start < text.Length)
        {
            int length = Math.Min(chunkSize, text.Length - start);
            var chunk = text.Substring(start, length);
            chunks.Add(chunk);

            start += chunkSize - overlap;
            if (start >= text.Length - overlap && start < text.Length) break;
        }

        return chunks;
    }
}