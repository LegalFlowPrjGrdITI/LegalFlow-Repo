using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LegalFlow.API.Controllers
{
    [AllowAnonymous]
    public class SpecializationController : AppControllerBase
    {
        [HttpGet(Routing.SpecializationRoute.GetAll)]
        public async Task<IActionResult> GetAll(
        CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(
                new GetAllSpecializationsQuery(),
                cancellationToken);

            return Ok(result);
        }
    }
}
