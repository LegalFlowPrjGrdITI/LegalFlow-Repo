using LegalFlow.Core.Features.Users.Commands.UpdateProfileImage;

namespace LegalFlow.API.Controllers.Auth;

public class ApplicationUserController : AppControllerBase
{

    [HttpGet(Routing.ApplicationUserRouting.Paginated)]
    public async Task<IActionResult> Paginated([FromQuery] GetUserPaginationQuery query)
    {
        var response = await _mediator.Send(query);
        return Ok(response);
    }
    [HttpGet(Routing.ApplicationUserRouting.GetByID)]
    public async Task<IActionResult> GetStudentByID([FromRoute] int id)
    {
        return NewResult(await _mediator.Send(new GetUserByIdQuery(id)));
    }
    [HttpPut(Routing.ApplicationUserRouting.Edit)]
    public async Task<IActionResult> Edit([FromBody] EditUserCommand command)
    {
        var response = await _mediator.Send(command);
        return NewResult(response);
    }
    [HttpDelete(Routing.ApplicationUserRouting.Delete)]
    public async Task<IActionResult> Delete([FromRoute] string id)
    {
        return NewResult(await _mediator.Send(new DeleteUserCommand(id)));
    }
    [HttpPut(Routing.ApplicationUserRouting.ChangePassword)]
    public async Task<IActionResult> ChangePassword([FromBody] ChangeUserPasswordCommand command)
    {
        var response = await _mediator.Send(command);
        return NewResult(response);
    }
    [HttpPut(Routing.ApplicationUserRouting.ResetPassword)]
    public async Task<IActionResult> ResetPassword([FromBody] ResetUserPasswordCommand command)
    {
        var response = await _mediator.Send(command);
        return NewResult(response);
    }
    [HttpPost(Routing.ApplicationUserRouting.UploadProfileImage)]
    public async Task<IActionResult> UploadProfileImage([FromForm] UploadProfileImageCommand command)
    {
        var response = await _mediator.Send(command);

        return NewResult(response);
    }
   
    [HttpPost(Routing.ApplicationUserRouting.UpdateProfileImage)]
    public async Task<IActionResult> UpdateProfileImage([FromForm] UpdateProfileImageCommand command, CancellationToken cancellationToken)
    {
        var imageUrl = await _mediator.Send(command, cancellationToken);

        return Ok(new
        {
            imageUrl
        });
    }
}
