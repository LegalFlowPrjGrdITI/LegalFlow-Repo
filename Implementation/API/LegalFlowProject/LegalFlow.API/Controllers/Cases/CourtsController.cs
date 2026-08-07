

using LegalFlow.Core.Features.Cases.Commands.Models;

namespace LegalFlow.API.Controllers.Cases
{
    public class CourtsController : AppControllerBase
    {
        [HttpPost(Routing.CourtRouting.Add)]
        public async Task<IActionResult> Add([FromBody] AddCourtCommand command)
            => NewResult(await _mediator.Send(command));

        [HttpPut(Routing.CourtRouting.Edit)]
        public async Task<IActionResult> Edit([FromBody] EditCourtCommand command)
            => NewResult(await _mediator.Send(command));

        [HttpGet(Routing.CourtRouting.GetByCaseId)]
        public async Task<IActionResult> GetByCaseId([FromRoute] Guid caseId)
            => NewResult(await _mediator.Send(new GetCourtByCaseIdQuery(caseId)));

        [HttpPut(Routing.CourtRouting.AssignToCase)]
        public async Task<IActionResult> AssignToCase([FromBody] AssignCourtToCaseCommand command)
            => NewResult(await _mediator.Send(command));
    }
}