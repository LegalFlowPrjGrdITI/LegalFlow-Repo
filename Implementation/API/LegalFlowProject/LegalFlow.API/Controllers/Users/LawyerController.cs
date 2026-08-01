using LegalFlow.Core.Features.Laywer.command.UpdateLawyer;
using LegalFlow.Core.Features.Laywer.query.GetAllLawyers;
using LegalFlow.Core.Features.Laywer.query.GetLawyerById;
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
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateLawyerCommand command)
    {
        if (id != command.Id)
            return BadRequest();

        var result = await _mediator.Send(command);

        if (!result)
            return NotFound();

        return NoContent();
    }


    [HttpGet(Routing.LawyerRoute.GetAll)]
    public async Task<IActionResult> GetAll([FromQuery] GetAllLawyersQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(result);
    }


}
