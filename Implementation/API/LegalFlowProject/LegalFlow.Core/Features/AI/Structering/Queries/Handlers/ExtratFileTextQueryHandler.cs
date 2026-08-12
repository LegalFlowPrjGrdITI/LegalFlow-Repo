using LegalFlow.Core.Features.AI.Structering.Queries.Models;
using LegalFlow.Infrastructure.AI.Abstractions.ExtractText;
using LegalFlow.Infrastructure.AI.ExtractFile.Extractors;

namespace LegalFlow.Core.Features.AI.Structering.Queries.Handlers;

public class OCRExtratFileTextQueryHandler : ResponseHandler,
    IRequestHandler<OCRExtractFileTextQuery, Response<ExtractedDocumentResult>>,
    IRequestHandler<GetDocumentLawyerJsonQuery, Response<DocumentJsonResult>>
{
    #region Fileds
    private readonly IMediator _mediator;
    private readonly ITextExtractor _ocrService;
    private readonly DocumentTextExtractionService _DocumentTextExtractionService;
    private readonly IWebHostEnvironment _webHostEnvironment;

    #endregion

    #region Constructors
    public OCRExtratFileTextQueryHandler(
        IStringLocalizer<SharedResources> stringLocalizer,
          IMediator mediator,
          ITextExtractor ocrService,
          DocumentTextExtractionService documentTextExtractionService,
          IWebHostEnvironment webHostEnvironment) : base(stringLocalizer)
    {
        _mediator = mediator;
        _ocrService = ocrService;
        _DocumentTextExtractionService = documentTextExtractionService;
        _webHostEnvironment = webHostEnvironment;
    }
    #endregion

    #region Handle Functions
    public async Task<Response<ExtractedDocumentResult>> Handle(OCRExtractFileTextQuery request, CancellationToken cancellationToken)
    {
        var file = request.File;
        //var ocrResult = await _ocrService.ExtractAsync(file.OpenReadStream(), file.FileName);
        var ocrResult = await _DocumentTextExtractionService.ExtractAsync(file);
        if (ocrResult is null)
            return BadRequest<ExtractedDocumentResult>("فشل في استخراج النص ");

        return Success(ocrResult, "تم استخراج النص بنجاح");
    }

    #region Handle Functions
    public async Task<Response<DocumentJsonResult>> Handle(GetDocumentLawyerJsonQuery request, CancellationToken cancellationToken)
    {
        var lawyerId = (await _mediator.Send(new GetUserIdQuery())).Data;

        var document = request.Document;

        if (document is null)
            return NotFound<DocumentJsonResult>("المستند غير موجود");

        // 2. بناء المسار الأساسي مجلد المحامي
        // wwwroot/uploads/Lawyer/{lawyerId}
        string lawyerFolderPath = Path.Combine(_webHostEnvironment.WebRootPath, "uploads", "Lawyer", lawyerId.ToString());

        if (!Directory.Exists(lawyerFolderPath))
            return NotFound<DocumentJsonResult>("مجلد المستندات الخاص بالمحامي غير موجود");

        // 3. البحث عن الملف داخل المجلدات الفرعية (DefenseMemos, LeaseContracts, ...)
        // يبحث عن أي ملف ينتهي بـ DocumentId أو يحتوي اسمه على DocumentId/FileName
        string searchPattern = $"*{document.FileName}*"; // أو البحث باسم الملف المخزن 
        var matchedFiles = Directory.GetFiles(lawyerFolderPath, searchPattern, SearchOption.AllDirectories);

        //string filePath = matchedFiles.FirstOrDefault();
        string filePath = document.FilePath;

        if (string.IsNullOrEmpty(filePath) || !File.Exists(filePath))
            return NotFound<DocumentJsonResult>("لم يتم العثور على الملف الفيزيائي في السيرفر");

        // 4. تحويل الملف الموجود في wwwroot إلى IFormFile لمعالجته بالـ Service
        using var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
        var formFile = new FormFile(stream, 0, stream.Length, "file", Path.GetFileName(filePath))
        {
            Headers = new HeaderDictionary(),
            ContentType = GetContentType(filePath)
        };

        // 5. استخراج البيانات والـ OCR
        var ocrResult = await _DocumentTextExtractionService.ExtractAsync(formFile);

        if (ocrResult is null)
            return BadRequest<DocumentJsonResult>("فشل في استخراج النص من الملف");
        var result = (await _mediator.Send(new StructureDocumentQuery(ocrResult.Text))).Data;

        return Success(result, "تم استخراج النص بنجاح");
    }
    #endregion

    #region Helper Methods
    private string GetContentType(string path)
    {
        var extension = Path.GetExtension(path).ToLowerInvariant();
        return extension switch
        {
            ".pdf" => "application/pdf",
            ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            ".doc" => "application/msword",
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            _ => "application/octet-stream",
        };
    }
    #endregion

    #endregion

}