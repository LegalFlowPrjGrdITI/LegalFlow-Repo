using LegalFlow.Core.Features.Admin.Activity.Queries;
using LegalFlow.Core.Features.Admin.LawFiles.Commands.Models;
using LegalFlow.Core.Features.Admin.LawFiles.Queries.Models;
using LegalFlow.Core.Features.Admin.Users.Commands.Models;
using LegalFlow.Core.Features.Admin.Users.Queries;
using LegalFlow.Core.Features.ApplicationUser.Commands.Models;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
namespace LegalFlow.API.Controllers
{
    [ApiController]
    [Route("api/V1/Admin")]
    public class AdminController : ControllerBase
    {

        private readonly IMediator _mediator;


        public AdminController(IMediator mediator)
        {
            _mediator = mediator;
        }



        [HttpGet("users")]
        public async Task<IActionResult> GetUsers(
        [FromQuery] GetAdminUsersPaginationQuery query)
        {

            var result =
            await _mediator.Send(query);


            return Ok(result);

        }
        [HttpGet("users/statistics")]
        public async Task<IActionResult> GetStatistics()
        {

            var result =
                await _mediator.Send(
                    new GetAdminUsersStatisticsQuery()
                );


            return Ok(result);

        }

        [HttpDelete("users/{id}")]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var result = await _mediator.Send(
                new DeleteUserCommand(id)
            );

            return Ok(result);
        }

        [HttpGet("users/{id}")]
        public async Task<IActionResult> GetUserById(string id)
        {
            return Ok(
                await _mediator.Send(
                    new GetAdminUserByIdQuery(id)
                )
            );
        }

        [HttpPut("users/{id}")]
        public async Task<IActionResult> UpdateUser(string id,UpdateAdminUserCommand command)
        {
            command.Id = id;
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpGet("law-files")]
        public async Task<IActionResult> GetLawFiles(
    [FromQuery] GetAdminLawFilesQuery query)
        {

            var result = await _mediator.Send(query);

            return Ok(result);

        }

        [HttpDelete("law-files/{id}")]
        public async Task<IActionResult> DeleteLawFile(Guid id)
        {
            var result = await _mediator.Send(
                new DeleteAdminLawFileCommand(id)
            );

            return Ok(result);
        }

        [HttpGet("activity")]
        public async Task<IActionResult> GetRecentActivity()
        {

            var result = await _mediator.Send(
            new GetAdminRecentActivitiesQuery()
            );


            return Ok(result);

        }


    }
}
