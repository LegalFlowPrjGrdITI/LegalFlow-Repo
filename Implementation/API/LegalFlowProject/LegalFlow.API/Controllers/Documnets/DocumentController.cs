using LegalFlow.Core.Features.AI.Chat.DocumentFeature.Command.Models;

namespace LegalFlow.API.Controllers.Documnets;

public class DocumentController : AppControllerBase
{
    [HttpPost(Routing.DocumentRouting.Add)]
    public async Task<IActionResult> Add([FromForm] AddDocumentCommand command)
    {
        var response = await _mediator.Send(command);

        return NewResult(response);
    }
}