using LegalFlow.Core.Features.Admin.Commands.Models;
using MediatR;

namespace LegalFlow.Api.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly IMediator _mediator;

    public AdminController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPut("users/{userId}/change-status")]
    public async Task<IActionResult> ChangeUserStatus([FromRoute] Guid userId, [FromBody] ChangeUserStatusCommand command)
    {
        command.UserId = userId;

        var response = await _mediator.Send(command);

        if (!response.Succeeded)
            return StatusCode((int)response.StatusCode, response);

        return Ok(response);
    }
}