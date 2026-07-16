using LegalFlow.Core.Features.Lawyers.Queries.GetLawyerDetails;
using LegalFlow.Core.Features.Lawyers.Queries.GetLawyerSummaries;
using LegalFlow.Core.Features.Shared.EmailFeature.Commands.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LegalFlow.API.Controllers;

//[Route("api/[controller]")]
[ApiController]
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
    public async Task<IActionResult> GetLawyerDetails([FromQuery] GetLawyerDetailsQuery command)
    {

        var response = await _mediator.Send(command);





        return NewResult(response);
    }
}
