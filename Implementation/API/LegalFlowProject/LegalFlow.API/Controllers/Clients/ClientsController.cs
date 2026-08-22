using LegalFlow.Core.Features.Users.Clients.Commands.Models;
using LegalFlow.Core.Features.Users.Clients.Queries.Models;


namespace LegalFlow.API.Controllers.Clients
{
    [Authorize]
    //[AllowAnonymous]
    [ApiController]
    public class ClientsController : AppControllerBase
    {
        [HttpPost(Routing.ClientRouting.Add)]
        public async Task<IActionResult> Add([FromBody] AddClientCommand command)
        {
            return NewResult(await _mediator.Send(command));
        }

        [HttpGet(Routing.ClientRouting.Search)]
        public async Task<IActionResult> Search([FromQuery] SearchClientQuery query)
        {
            return NewResult(await _mediator.Send(query));
        }

        [HttpGet(Routing.ClientRouting.GetById)]
        public async Task<IActionResult> GetById([FromRoute] Guid id)
        {
            return NewResult(await _mediator.Send(new GetClientByIdQuery(id)));
        }
        [HttpPost(Routing.ClientRouting.ConfirmInvite)]
        [AllowAnonymous]
        public async Task<IActionResult> ConfirmClientInvitation([FromBody] ConfirmClientInvitationCommand command)
        {
            return NewResult(await _mediator.Send(command));
        }

        [HttpPut(Routing.ClientRouting.Edit)]
        public async Task<IActionResult> Edit([FromBody] UpdateClientCommand command)
        {
            return NewResult(await _mediator.Send(command));
        }

        [HttpPut(Routing.ClientRouting.ChangePassword)]
        public async Task<IActionResult> ChangePassword([FromBody] ChangeClientPasswordCommand command)
        {
            return NewResult(await _mediator.Send(command));
        }
    }
}
