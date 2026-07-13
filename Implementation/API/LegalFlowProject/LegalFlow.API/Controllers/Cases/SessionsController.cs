

namespace LegalFlow.API.Controllers.Cases
{
    [AllowAnonymous]
    public class SessionsController : AppControllerBase
    {
        [HttpPost(Routing.SessionRouting.Add)]
        public async Task<IActionResult> Add([FromBody] AddSessionCommand command)
            => NewResult(await _mediator.Send(command));

        [HttpGet(Routing.SessionRouting.GetByCaseId)]
        public async Task<IActionResult> GetByCaseId([FromRoute] Guid caseId)
            => NewResult(await _mediator.Send(new GetSessionsByCaseIdQuery(caseId)));
    }
}