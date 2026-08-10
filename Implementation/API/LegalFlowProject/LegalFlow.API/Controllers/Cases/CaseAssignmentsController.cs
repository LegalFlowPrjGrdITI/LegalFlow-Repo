
using LegalFlow.Core.Features.CaseFeatures.CaseAssignments.Commands.Models;
using LegalFlow.Core.Features.CaseFeatures.CaseAssignments.Queries.Models;

namespace LegalFlow.API.Controllers.Cases
{
    [Authorize]
    [ApiController]
    public class CaseAssignmentsController : AppControllerBase
    {
        [HttpPost(Routing.CaseAssignmentRouting.AssignLawyer)]
        public async Task<IActionResult> AssignLawyer([FromBody] AssignLawyerCommand command)
            => NewResult(await _mediator.Send(command));

        [HttpPost(Routing.CaseAssignmentRouting.AssignClient)]
        public async Task<IActionResult> AssignClient([FromBody] AssignClientCommand command)
            => NewResult(await _mediator.Send(command));

        [HttpPost(Routing.CaseAssignmentRouting.Respond)]
        public async Task<IActionResult> Respond([FromBody] RespondToAssignmentCommand command)
            => NewResult(await _mediator.Send(command));

        [HttpDelete(Routing.CaseAssignmentRouting.Unassign)]
        public async Task<IActionResult> Unassign([FromRoute] Guid id)
            => NewResult(await _mediator.Send(new UnassignAssignmentCommand(id)));

        [HttpGet(Routing.CaseAssignmentRouting.GetClientsByCaseId)]
        public async Task<IActionResult> GetClientsByCaseId([FromRoute] Guid caseId)
            => NewResult(await _mediator.Send(new GetAssignedClientsByCaseIdQuery(caseId)));

        [HttpGet(Routing.CaseAssignmentRouting.GetLawyersByCaseId)]
        public async Task<IActionResult> GetLawyersByCaseId([FromRoute] Guid caseId)
            => NewResult(await _mediator.Send(new GetAssignedLawyersByCaseIdQuery(caseId)));
    }
}
