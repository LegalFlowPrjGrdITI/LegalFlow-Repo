using LegalFlow.Core.Features.Auth.ExternalLoginFeature.Commands.Models;
using LegalFlow.Core.Features.Auth.ExternalLoginFeature.Queries.Models;
using MediatR;

namespace LegalFlow.API.Controllers.Auth;

[AllowAnonymous]
public class ExternalLoginController : AppControllerBase
{
    #region Fields
    private IMediator _mediatorInstance;
    private const string AngularBaseUrl = "http://localhost:4200";

    protected IMediator _mediator => _mediatorInstance ??= HttpContext.RequestServices.GetService<IMediator>();
    #endregion

    [HttpGet(Routing.ExternalLoginRouting.ExternalLogin)]
    public async Task<IActionResult> ExternalLogin(string provider, string? returnUrl = null)
    {
        var redirectUrl = Url.Action(nameof(ExternalResponse), "ExternalLogin", new { returnUrl });

        var properties = await _mediator.Send(new ConfigureExternalPropertiesCommand()
        {
            Provider = provider,
            RedirectUrl = redirectUrl
        });
        return Challenge(properties.Data, provider);
    }
    [HttpGet(Routing.ExternalLoginRouting.ExternalResponse)]
    public async Task<IActionResult> ExternalResponse(string? returnUrl = null)
    {
        returnUrl ??= Url.Content("~/");

        var result = (await _mediator.Send(new LoginExternalCommand())).Data;

        if (!result.IsSuccess && result.ReturnToLogin)
            return RedirectToAction("SignIn", "Authentication");

        if (!result.IsSuccess && result.ReturnToRegister)
            return RedirectToAction("Create", "Authentication");

        SetCookies(result.Id, result.Email, result.ImagePath, result.UserName ?? result.Email, result.Roles);

        string redirectUrl = AngularBaseUrl;

        if (result.Roles.Contains("Admin"))
        {
            redirectUrl += "/admin";
        }
        else if (result.Roles.Contains("Lawyer"))
        {
            redirectUrl += "/dashboard";
        }
        else if (result.Roles.Contains("Client"))
        {
            redirectUrl += "/client";
        }
        else
        {
            redirectUrl += "/";
        }

        return Redirect(redirectUrl);
    }

    void SetCookies(string id, string email, string userName, string imagePath, List<string> roles)
    {

        var options = new CookieOptions
        {
            HttpOnly = true,
            IsEssential = true,
            Secure = false,
            SameSite = SameSiteMode.Lax,
            Expires = DateTimeOffset.UtcNow.AddDays(7)
        };

        Response.Cookies.Append("Id", id ?? "", options);
        Response.Cookies.Append("Email", email, options);
        Response.Cookies.Append("Name", userName, options);
        Response.Cookies.Append("ImagePath", imagePath ?? string.Empty, options);

        foreach (var role in roles)
        {
            Response.Cookies.Append("Role", role ?? "Guest", options);
        }

    }

}
