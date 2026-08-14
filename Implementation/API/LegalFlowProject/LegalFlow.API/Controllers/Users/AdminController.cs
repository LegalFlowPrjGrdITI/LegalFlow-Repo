
using LegalFlow.Core.Features.Admin.Commands.Models;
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
    [HttpPut(Routing.AdminRouting.ChangeLawyerStatus)]
    public async Task<IActionResult> ChangeUserStatus([FromRoute] Guid userId, [FromBody] ChangeUserStatusCommand command)
    {
        command.UserId = userId;

        var response = await _mediator.Send(command);

        if (!response.Succeeded)
            return StatusCode((int)response.StatusCode, response);

        return Ok(response);
    }
}
