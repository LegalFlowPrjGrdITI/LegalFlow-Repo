using LegalFlow.Core.Features.Users.Lawyers.Queries.GetLawyerDetails;
using LegalFlow.Core.Features.Users.Lawyers.Queries.GetLawyersList;
using LegalFlow.Core.Features.Users.Lawyers.Queries.GetLawyerSummaries;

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


}
