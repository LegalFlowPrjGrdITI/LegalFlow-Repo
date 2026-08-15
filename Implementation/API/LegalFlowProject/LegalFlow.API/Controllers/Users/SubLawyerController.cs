using LegalFlow.Core.Features.LawyerFeatures.SubLawyers.Commands.Models;
using LegalFlow.Core.Features.LawyerFeatures.SubLawyers.Queries.Models;
using LegalFlow.Core.Features.Users.SubLawyers.Commands.Models;

namespace LegalFlow.API.Controllers.Users;


public class SubLawyerController : AppControllerBase
{
    [HttpPost(Routing.SubLawyerRouting.Add)]
    public async Task<IActionResult> Add([FromBody] CreateSubLawyerCommand command)
        => NewResult(await _mediator.Send(command));

    [HttpGet(Routing.SubLawyerRouting.GetAll)]
    public async Task<IActionResult> GetAll([FromQuery] GetMySubLawyersQuery query)
        => NewResult(await _mediator.Send(query));

    [HttpPut(Routing.SubLawyerRouting.Edit)]
    public async Task<IActionResult> Edit(Guid id, [FromBody] EditSubLawyerCommand command)
    {
        command.Id = id;
        return NewResult(await _mediator.Send(command));
    }

    [HttpDelete(Routing.SubLawyerRouting.Delete)]
    public async Task<IActionResult> Delete(Guid id)
        => NewResult(await _mediator.Send(new DeleteSubLawyerCommand(id)));

    [HttpPut(Routing.SubLawyerRouting.changeStatus)]
    public async Task<IActionResult> ChangeStatus([FromBody] ChangeSubLawyerStatusCommand command, CancellationToken cancellationToken)
        => NewResult(await _mediator.Send(command, cancellationToken));
}
