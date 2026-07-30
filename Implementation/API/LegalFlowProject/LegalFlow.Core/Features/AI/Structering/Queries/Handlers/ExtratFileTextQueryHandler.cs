using LegalFlow.Core.Features.AI.Structering.Queries.Models;
using LegalFlow.Infrastructure.AI.Abstractions.ExtractText;
using LegalFlow.Infrastructure.AI.ExtractFile.Extractors;

namespace LegalFlow.Core.Features.AI.Structering.Queries.Handlers;

public class OCRExtratFileTextQueryHandler : ResponseHandler,
    IRequestHandler<OCRExtractFileTextQuery, Response<ExtractedDocumentResult>>
{
    #region Fileds
    private readonly IMediator _mediator;
    private readonly ITextExtractor _ocrService;
    private readonly DocumentTextExtractionService _DocumentTextExtractionService;
    #endregion

    #region Constructors
    public OCRExtratFileTextQueryHandler(
        IStringLocalizer<SharedResources> stringLocalizer,
          IMediator mediator,
          ITextExtractor ocrService,
          DocumentTextExtractionService documentTextExtractionService) : base(stringLocalizer)
    {
        _mediator = mediator;
        _ocrService = ocrService;
        _DocumentTextExtractionService = documentTextExtractionService;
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

    #endregion

}