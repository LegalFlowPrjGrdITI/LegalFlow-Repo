using LegalFlow.Core.Features.LawyerFeatures.LawyerDashboard.Cases.Queries;
using LegalFlow.Core.Features.LawyerFeatures.LawyerDashboard.Sessions.Queries;
using LegalFlow.Core.Features.LawyerFeatures.LawyerDashboard.Statistics.Queries;

namespace LegalFlow.API.Controllers;

[Route("api/V1/LawyerDashboard")]
public class LawyerDashboardController : AppControllerBase
{
    [HttpGet("statistics")]
    public async Task<IActionResult> GetStatistics()
    {

        var result =
            await _mediator.Send(
                new GetLawyerDashboardStatisticsQuery()
            );


        return Ok(result);

    }

    [HttpGet("cases")]
    public async Task<IActionResult> GetCases()
    {

        var result = await _mediator.Send(
        new GetLawyerDashboardCasesQuery()
        );

        return Ok(result);

    }

    [HttpGet("upcoming-sessions")]
    public async Task<IActionResult> GetUpcomingSessions()
    {
        var result = await _mediator.Send(
            new GetLawyerDashboardUpcomingSessionsQuery()
        );

        return Ok(result);
    }





}
