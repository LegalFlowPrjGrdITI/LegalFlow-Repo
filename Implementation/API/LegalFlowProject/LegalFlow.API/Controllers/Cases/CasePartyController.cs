

using LegalFlow.Core.Features.CaseFeatures.CaseParty.Commands.Models;
using LegalFlow.Core.Features.CaseFeatures.CaseParty.Queries.Models;

namespace LegalFlow.API.Controllers.Cases
{

    public class CasePartyController : AppControllerBase
    {
        [HttpPost(Routing.CasePartyRouting.Add)]
        public async Task<IActionResult> Add([FromBody] AddCasePartiesCommand command)
    => NewResult(await _mediator.Send(command));

        [HttpPut(Routing.CasePartyRouting.Edit)]
        public async Task<IActionResult> Edit([FromBody] EditCasePartyCommand command)
    => NewResult(await _mediator.Send(command));

        [HttpDelete(Routing.CasePartyRouting.Delete)]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
            => NewResult(await _mediator.Send(new DeleteCasePartyCommand(id)));

        [HttpGet(Routing.CasePartyRouting.GetByCaseId)]
        public async Task<IActionResult> GetByCaseId([FromRoute] Guid caseId)
            => NewResult(await _mediator.Send(new GetCasePartiesQuery(caseId)));
    }
}
