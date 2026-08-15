using LegalFlow.Core.Features.Reports.Queries;

namespace LegalFlow.API.Controllers.Reports;

[Authorize(Roles = "Lawyer")]
public class ReportController : AppControllerBase
{
    [HttpGet(Routing.ReportRouting.GetEmbedConfig)]
    public async Task<IActionResult> GetEmbedConfig()
        => NewResult(await _mediator.Send(new GetEmbedConfigQuery()));
}
