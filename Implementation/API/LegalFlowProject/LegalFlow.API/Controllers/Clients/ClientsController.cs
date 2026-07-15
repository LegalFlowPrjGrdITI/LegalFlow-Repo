using LegalFlow.Core.Features.Authentication.Commands.Models;
using LegalFlow.Core.Features.Clients.Commands.Models;
using LegalFlow.Core.Features.Clients.Queries.Models;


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
        public async Task<IActionResult> ConfirmClientInvitation([FromBody] ConfirmClientInvitationCommand command)
        {
            return NewResult(await _mediator.Send(command));
        }
    }
}
