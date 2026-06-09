using LegalFlow.Core.Features.ManagePasswordFeature.Command.Models;
using LegalFlow.Core.Features.ManagePasswordFeature.Query.Models;

namespace LegalFlow.API.Controllers.Auth;

public class ManagePasswordController : AppControllerBase
{

    [HttpPost(Routing.Authentication.SendResetPasswordCode)]
    public async Task<IActionResult> SendResetPassword([FromQuery] SendResetPasswordCommand command)
    {
        var response = await _mediator.Send(command);
        return NewResult(response);
    }
    [HttpGet(Routing.Authentication.ConfirmResetPasswordCode)]
    public async Task<IActionResult> ConfirmResetPassword([FromQuery] ConfirmResetPasswordQuery query)
    {
        var response = await _mediator.Send(query);
        return NewResult(response);
    }
    [HttpPost(Routing.Authentication.ResetPassword)]
    public async Task<IActionResult> ResetPassword([FromForm] ResetPasswordCommand command)
    {
        var response = await _mediator.Send(command);
        return NewResult(response);
    }
}