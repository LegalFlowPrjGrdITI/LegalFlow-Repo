using LegalFlow.Core.Features.ExternalLoginFeature.Queries.Models;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LegalFlow.API.Controllers.Auth
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        
        private readonly IMediator _mediator;

        
        public LoginController(IMediator mediator)
        {
            _mediator = mediator;

        }

        [HttpPost("login")]
        public async Task<IActionResult> Login()
        {
            var result = await _mediator.Send(new LoginCommand(dto));

            return Ok("hello");
        }

    }
}
