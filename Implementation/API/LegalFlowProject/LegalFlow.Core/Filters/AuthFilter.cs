using LegalFlow.Core.Features.CurrentUserFeature.Queries.Models;
using Microsoft.AspNetCore.Mvc.Filters;

namespace LegalFlow.Core.Filters;

// To use it :
//  1- Register it : builder.Services.AddScoped<AuthFilter>();
//  2- [ServiceFilter(typeof(AuthFilter))]

public class AuthFilter : IAsyncActionFilter
{
    private readonly IMediator _mediator;

    public AuthFilter(IMediator mediator)
    {
        _mediator = mediator;
    }

    public async Task OnActionExecutionAsync(
        ActionExecutingContext context,
        ActionExecutionDelegate next)
    {
        if (!(context.HttpContext.User.Identity?.IsAuthenticated ?? false))
        {
            context.Result = new UnauthorizedResult();
            return;
        }

        var roles = await _mediator.Send(
            new GetCurrentUserRolesQuery());

        if (!roles.Data.Contains("User"))
        {
            context.Result = new ForbidResult();
            return;
        }

        await next();
    }
}