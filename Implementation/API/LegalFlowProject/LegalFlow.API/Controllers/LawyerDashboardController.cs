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

    }

}
