using LegalFlow.Core.Features.ManagePasswordFeature.Command.Models;
using LegalFlow.Core.Features.ManagePasswordFeature.Query.Models;
using Microsoft.AspNetCore.Authorization;

namespace LegalFlow.API.Controllers.Auth;

[AllowAnonymous]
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
    public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordCommand command)
    {
        var response = await _mediator.Send(command);
        return NewResult(response);
    }
}