using LegalFlow.Core.Features.Auth.Authorization.Commands.Models;
using LegalFlow.Core.Features.Authentication.Command.Models;

namespace LegalFlow.API.Controllers.Auth;

public class AuthenticationController : AppControllerBase
{

    [HttpPost(Routing.ApplicationUserRouting.Create)]
    [AllowAnonymous]
    public async Task<IActionResult> Create([FromBody] AddUserCommand command)
    {
        var response = await _mediator.Send(command);
        return NewResult(response);
    }
    [HttpPost(Routing.Authentication.SignIn)]
    [AllowAnonymous]

    public async Task<IActionResult> SignIn([FromForm] SignInCommand command)
    {
        var response = await _mediator.Send(command);
        return NewResult(response);
    }

    [HttpPost(Routing.Authentication.Login)]
    public async Task<IActionResult> Login(LoginCommand loginData)
    {
        var response = await _mediator.Send(loginData);


        return Ok(response);
    }

    [HttpPost(Routing.Authentication.Logout)]
    public async Task<IActionResult> Logout()
    {
        var response = await _mediator.Send(new LogoutCommand());
        return NewResult(response);
    }

}