
using LegalFlow.Core.Features.AI.Qdrant.Commands.Models;

namespace LegalFlow.API.Controllers.Documnets;

public class AdminController : AppControllerBase
{
    [HttpPost(Routing.AdminRouting.UploadLawFile)]
    public async Task<IActionResult> UploadFile([FromForm] UploadLawFileByAdminCommand command)
    {
        var result = await _mediator.Send(command);

        return NewResult(result);
    }

}
