using LegalFlow.Core.Features.LawyerDashboard.Cases.Queries;
using LegalFlow.Core.Features.LawyerDashboard.Sessions.Queries;
using LegalFlow.Core.Features.LawyerDashboard.Statistics.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LegalFlow.API.Controllers
{
    [ApiController]
    [Route("api/V1/LawyerDashboard")]
    public class LawyerDashboardController : ControllerBase
    {

        private readonly IMediator _mediator;


        public LawyerDashboardController(
            IMediator mediator)
        {
            _mediator = mediator;
        }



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

}
