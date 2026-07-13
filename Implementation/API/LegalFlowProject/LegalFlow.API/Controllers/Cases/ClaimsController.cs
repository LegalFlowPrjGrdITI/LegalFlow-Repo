

namespace LegalFlow.API.Controllers.Cases
{
    [AllowAnonymous]
    public class ClaimsController : AppControllerBase
    {
        [HttpPost(Routing.ClaimRouting.Add)]
        public async Task<IActionResult> Add([FromBody] AddClaimCommand command)
            => NewResult(await _mediator.Send(command));

        [HttpGet(Routing.ClaimRouting.GetByCaseId)]
        public async Task<IActionResult> GetByCaseId([FromRoute] Guid caseId)
            => NewResult(await _mediator.Send(new GetClaimByCaseIdQuery(caseId)));
    }
}