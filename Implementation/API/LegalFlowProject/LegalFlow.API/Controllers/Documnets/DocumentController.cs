using LegalFlow.Core.Features.DocumentsManage.DocumentFeature.Command.Handlers.Models;
using LegalFlow.Core.Features.AI.ExportDocument.Commands;
using MediatR;


namespace LegalFlow.API.Controllers.Documnets;

public class DocumentController : AppControllerBase
{
    private readonly IMediator _mediator;

    public DocumentController(IMediator mediator)
    {
        _mediator = mediator;
    }


    [HttpPost(Routing.DocumentRouting.Add)]
    public async Task<IActionResult> Add([FromForm] AddDocumentCommand command)
    {
        var response = await _mediator.Send(command);

        return NewResult(response);
    }

    [HttpPost("export")]
    public async Task<IActionResult> Export(
    [FromBody] ExportDocumentCommand command)
    {
        var file = await _mediator.Send(command);

        var contentType =
            command.Format.ToLower() == "pdf"
                ? "application/pdf"
                : "application/vnd.openxmlformats-officedocument.wordprocessingml.document";

        var extension =
            command.Format.ToLower() == "pdf"
                ? "pdf"
                : "docx";

        return File(
            file,
            contentType,
            $"document.{extension}");
    }
}