using LegalFlow.Core.Features.CaseFeatures.CaseAssignments.Commands.Models;
using LegalFlow.Core.Features.CaseFeatures.Cases.Commands.Models;
using LegalFlow.Core.Features.CaseFeatures.Cases.Queries.Models;
using LegalFlow.Core.Features.Cases.Queries.Models;

namespace LegalFlow.API.Controllers.Cases;

public class CasesController : AppControllerBase
{
    [HttpPost(Routing.CaseRouting.Add)]
    public async Task<IActionResult> Add([FromBody] AddCaseCommand command)
    {
        return NewResult(await _mediator.Send(command));
    }

    [HttpGet(Routing.CaseRouting.Paginated)]
    public async Task<IActionResult> Paginated([FromQuery] GetCasePaginationQuery query)
    {
        return Ok(await _mediator.Send(query));
    }

    [HttpGet(Routing.CaseRouting.GetById)]
    public async Task<IActionResult> GetById([FromRoute] Guid id)
    {
        return NewResult(await _mediator.Send(new GetCaseByIdQuery(id)));
    }

    [HttpGet(Routing.CaseRouting.GetAllCasesForLawyer)]
    public async Task<IActionResult> GetAllCasesForLawyer()
    {
        return NewResult(await _mediator.Send(new GetLawyerClientCasesQuery()));
    }

    [HttpGet(Routing.CaseRouting.MyCases)]
    [Authorize]
    public async Task<IActionResult> MyCases([FromQuery] GetMyCasesQuery query)
    {
        return NewResult(await _mediator.Send(query));
    }


        [HttpGet(Routing.CaseRouting.LawyerStatistic)]
        [Authorize]
        public async Task<IActionResult> LawyerStatistic()
        {
            return NewResult(await _mediator.Send(new GetLawyerCaseStatisticsQuery()));
        }

        [HttpPut(Routing.CaseRouting.Edit)]
        public async Task<IActionResult> Edit([FromBody] EditCaseCommand command)
        {
            return NewResult(await _mediator.Send(command));
        }
  
    [HttpGet(Routing.CaseRouting.LawyerMyCases)]
    [Authorize]
    public async Task<IActionResult> LawyerCases([FromQuery] GetLawyerCasesQuery query)
    {
        return NewResult(await _mediator.Send(query));
    }




    [HttpDelete(Routing.CaseRouting.Delete)]
    public async Task<IActionResult> Delete([FromRoute] Guid id)
    {
        return NewResult(await _mediator.Send(new DeleteCaseCommand(id)));
    }
    [HttpGet(Routing.CaseRouting.Details)]
    public async Task<IActionResult> Details([FromRoute] Guid id)
        => NewResult(await _mediator.Send(new GetCaseDetailsQuery(id)));

    [HttpGet("api/V1/debug/whoami")]
    [Authorize]
    public IActionResult WhoAmI()
    {
        var claims = User.Claims.Select(c => new { c.Type, c.Value }).ToList();
        return Ok(claims);
    }


    [HttpGet(Routing.CaseRouting.Statistic)]

    public async Task<IActionResult> Statistic(Guid? caseId = null)
    {


        var responese = await _mediator.Send(new GetStatisticByCaseOrAllQuery() { Id = caseId });


            return NewResult(responese);
        }
        [HttpPost(Routing.CaseRouting.Unassign)]
        public async Task<IActionResult> UnassignLawyer([FromBody] UnassignAssignmentCommand command)
        {
            var response = await _mediator.Send(command);
            return NewResult(response);
        }

        [HttpGet(Routing.CaseRouting.MyActiveCases)]
        public async Task<IActionResult> GetMyActiveCases(Guid lawyerId)
        {
            var response = await _mediator.Send(new GetMyActiveCasesQuery { LawyerId = lawyerId });
            return NewResult(response);
        }

    [HttpGet("client/details/{caseId:guid}")]
    public async Task<IActionResult> GetClientCaseDetails(
    Guid caseId,
    CancellationToken cancellationToken)
    {
        var query = new GetClientCaseDetailsQuery(caseId);

        var response = await _mediator.Send(query, cancellationToken);

        return Ok(response);
    }
}
