

namespace LegalFlow.API.Controllers.Cases
{
    [AllowAnonymous]
    public class CourtsController : AppControllerBase
    {
        [HttpPost(Routing.CourtRouting.Add)]
        public async Task<IActionResult> Add([FromBody] AddCourtCommand command)
            => NewResult(await _mediator.Send(command));

        [HttpGet(Routing.CourtRouting.GetByCaseId)]
        public async Task<IActionResult> GetByCaseId([FromRoute] Guid caseId)
            => NewResult(await _mediator.Send(new GetCourtByCaseIdQuery(caseId)));
    }
}