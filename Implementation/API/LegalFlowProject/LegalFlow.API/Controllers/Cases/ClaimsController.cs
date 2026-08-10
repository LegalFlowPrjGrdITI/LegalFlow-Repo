

using LegalFlow.Core.Features.CaseFeatures.Claims.Commands.Models;
using LegalFlow.Core.Features.CaseFeatures.Claims.Queries.Models;

namespace LegalFlow.API.Controllers.Cases
{
    public class ClaimsController : AppControllerBase
    {
        [HttpPost(Routing.ClaimRouting.Add)]
        public async Task<IActionResult> Add([FromBody] AddClaimCommand command)
            => NewResult(await _mediator.Send(command));

        [HttpPut(Routing.ClaimRouting.Edit)]
        public async Task<IActionResult> Edit([FromBody] EditClaimCommand command)
            => NewResult(await _mediator.Send(command));

        [HttpGet(Routing.ClaimRouting.GetByCaseId)]
        public async Task<IActionResult> GetByCaseId([FromRoute] Guid caseId)
            => NewResult(await _mediator.Send(new GetClaimByCaseIdQuery(caseId)));
    }
}