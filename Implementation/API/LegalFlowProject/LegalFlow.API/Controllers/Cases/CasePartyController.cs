

namespace LegalFlow.API.Controllers.Cases
{
    [AllowAnonymous]
    public class CasePartyController : AppControllerBase
    {
        [HttpPost(Routing.CasePartyRouting.Add)]
        public async Task<IActionResult> Add([FromBody] AddCasePartiesCommand command)
    => NewResult(await _mediator.Send(command));

        [HttpGet(Routing.CasePartyRouting.GetByCaseId)]
        public async Task<IActionResult> GetByCaseId([FromRoute] Guid caseId)
            => NewResult(await _mediator.Send(new GetCasePartiesQuery(caseId)));
    }
}
