using LegalFlow.Core.Features.ConfirmEmailFeature.Query.Models;

namespace LegalFlow.API.Controllers.Auth;


public class ConfirmEmailController : AppControllerBase
{

    [HttpGet(Routing.Authentication.ConfirmEmail)]
    public async Task<IActionResult> ConfirmEmail([FromQuery] ConfirmEmailQuery query)
    {
        var response = await _mediator.Send(query);
        return NewResult(response);
    }

}