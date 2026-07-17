using LegalFlow.Core.Features.CurrentUserFeature.Queries.Models;
using LegalFlow.Core.Features.DocumentsManage.Command.Handles.Commands.Models;

namespace LegalFlow.Core.Features.DocumentsManage.Command.Handles.Commands.Handlers;

public class ExportDocumentCommandHandler
: ResponseHandler, IRequestHandler<ExportDocumentCommand, Bases.Response<byte[]>>
{
    private readonly IAIManager _ai;
    private readonly IRepositoryManager _repository;
    private readonly IWebHostEnvironment _environment;
    private readonly IMediator _mediator;

    public ExportDocumentCommandHandler(
         IStringLocalizer<SharedResources> stringLocalizer,
        IAIManager ai,
        IRepositoryManager repository,
        IWebHostEnvironment environment,
        IMediator mediator) : base(stringLocalizer)
    {
        _ai = ai;
        _repository = repository;
        _environment = environment;
        _mediator = mediator;
    }

    public async Task<Bases.Response<byte[]>> Handle(ExportDocumentCommand request, CancellationToken cancellationToken)
    {
        try
        {

            var currentUserId = (await _mediator.Send(new GetUserIdQuery())).Data;

            var document = await _repository.DocumentRepository.GetByIdAsync(request.documentId);

            if (document is null)
                return BadRequest<byte[]>("Faild Export File");

            if (string.IsNullOrEmpty(document.DocumentJson))
                return BadRequest<byte[]>("Faild Export File");

            var documentJson = JsonSerializer.Deserialize<GenerateDocumentRequest>(document.DocumentJson);

            if (documentJson is null)
                return BadRequest<byte[]>("Faild Export File");

            // Generate File

            byte[] fileBytes = request.Format.Equals("pdf",
                    StringComparison.OrdinalIgnoreCase)
                ? await _ai.ExportDocumentService.ExportPdfAsync(
                    documentJson.DocumentTitle,
                    documentJson.Sections)
                : await _ai.ExportDocumentService.ExportWordAsync(
                    documentJson.DocumentTitle,
                    documentJson.Sections);

            return Success(fileBytes, null, "Success To eXport File");

        }
        catch (Exception)
        {
            return BadRequest<byte[]>("Faild Export File");
        }
    }
}
