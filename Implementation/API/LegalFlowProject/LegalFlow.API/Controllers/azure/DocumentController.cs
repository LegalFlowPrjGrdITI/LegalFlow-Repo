
using LegalFlow.Core.Features.azure.Commands.Models;

namespace LegalFlow.API.Controllers;

public class DocumentController : AppControllerBase
{


    [HttpPost(Routing.DocumentRouting.UploadByAzure)]
    public async Task<IActionResult> UploadAzure([FromForm] UploadDocumentRequest request)
    {
        var result = await _mediator.Send(new UploadDocumentCommand
        {
            File = request.File,
            DocumentId = request.DocumentId
        });

        return Ok(result);
    }

}