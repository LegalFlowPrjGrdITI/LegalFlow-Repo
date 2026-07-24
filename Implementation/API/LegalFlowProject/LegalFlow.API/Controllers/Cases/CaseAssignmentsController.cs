
using LegalFlow.Core.Features.CaseFeatures.CaseAssignments.Commands.Models;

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
    }
}
