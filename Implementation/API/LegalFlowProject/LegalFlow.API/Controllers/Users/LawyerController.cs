using LegalFlow.Core.Features.Laywer.command.UpdateLawyer;
using LegalFlow.Core.Features.Laywer.query.GetLawyerById;
using LegalFlow.Core.Features.Users.Commands.ChangeUserStatus;
using LegalFlow.Core.Features.Users.Lawyers.Commands;
using LegalFlow.Core.Features.Users.Lawyers.Queries.GetLawyerDetails;
using LegalFlow.Core.Features.Users.Lawyers.Queries.GetLawyersList;
using LegalFlow.Core.Features.Users.Lawyers.Queries.GetLawyerSummaries;
using MediatR;

namespace LegalFlow.API.Controllers;

[AllowAnonymous]
public class LawyerController : AppControllerBase
{
    [HttpPost(Routing.LawyerRoute.LawyerSummery)]
    public async Task<IActionResult> GetLawyersSummary([FromQuery] GetLawyerSummariesQuery command)
    {
        var response = await _mediator.Send(command);

        return NewResult(response);
    }


    [HttpPost(Routing.LawyerRoute.LawyerDetails)]
    public async Task<IActionResult> GetLawyerDetails([FromQuery] GetLawyersListQuery command)
    {

        var response = await _mediator.Send(command);





        return NewResult(response);
    }


    [HttpPost(Routing.LawyerRoute.LawyersList)]
    public async Task<IActionResult> GetLawyers([FromQuery] GetLawyersListAssignQuery? command = null)
    {

        var response = await _mediator.Send(command);

        response.StatusCode = HttpStatusCode.OK;



        return NewResult(response);
    }




    [HttpGet(Routing.LawyerRoute.GetById)]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _mediator.Send(new GetLawyerByIdQuery(id));

        return Ok(result);
    }


    [HttpPut((Routing.LawyerRoute.Update))]
    public async Task<IActionResult> Update([FromBody] UpdateLawyerCommand command)
    {


        var result = await _mediator.Send(command);

        if (!result)
            return NotFound();

        return NoContent();
    }


    [HttpGet(Routing.LawyerRoute.GetAll)]
    public async Task<IActionResult> GetLawyers()
    {
        var result = await _mediator.Send(new GetAllLawyersQuery());

        return Ok(result);
    }

    [HttpGet(Routing.LawyerRoute.GetAllWithSearch)]
    public async Task<IActionResult> GetLawyers(
    [FromQuery] GetLawyersQuery query,
    CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            query,
            cancellationToken);

        return Ok(result);
    }
    [HttpGet(Routing.LawyerRoute.GetAllWithFilters)]
    public async Task<IActionResult> GetSearchableLawyers([FromQuery] GetSearchableLawyersQuery query, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(query, cancellationToken);

        return Ok(result);
    }


    [HttpPut(Routing.LawyerRoute.ChangeStatus)]
    
    public async Task<IActionResult> ChangeUserStatus([FromQuery] ChangeUserStatusCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);

        // Checks your custom Response object's success status
        if (!result.Succeeded)
        {
            return BadRequest(result);
        }

        return Ok(result);
        
    }

    [HttpDelete(Routing.LawyerRoute.Delete)]
    public async Task<IActionResult> SoftDelete([FromRoute] Guid id)
    {
        var result = await _mediator.Send(new SoftDeleteLawyerCommand(id));

        if (!result.Succeeded)
        {
            return BadRequest(result);
        }

        return Ok(result);
    }
}