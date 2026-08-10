using LegalFlow.Core.Features.Auth.ExternalLoginFeature.Commands.Models;
using LegalFlow.Core.Features.Auth.ExternalLoginFeature.Queries.Models;
using LegalFlow.Core.Features.Auth.ExternalLoginFeature.Queries.Results;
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

        SetCookies(result);

        var mainRole = result.Roles.FirstOrDefault() ?? "Guest";

        // بنوجّه المستخدم لصفحة callback مع الـ Query Parameters
        string callbackUrl = $"{AngularBaseUrl}/auth/callback?token={result.RefreshToken.AccessToken}&role={mainRole}";

        return Redirect(callbackUrl);

        //string redirectUrl = AngularBaseUrl;

        //if (result.Roles.Contains("Admin"))
        //{
        //    redirectUrl += "/admin";
        //}
        //else if (result.Roles.Contains("Lawyer"))
        //{
        //    redirectUrl += "/lawyer/dashboard";
        //}
        //else if (result.Roles.Contains("Client"))
        //{
        //    redirectUrl += "/client";
        //}
        //else
        //{
        //    redirectUrl += "/";
        //}

        //return Redirect(redirectUrl);
    }

    void SetCookies(AuthExternalResponse authExternalResponse)
    {

        var options = new CookieOptions
        {
            HttpOnly = true,
            IsEssential = true,
            Secure = false,
            SameSite = SameSiteMode.Lax,
            Expires = DateTimeOffset.UtcNow.AddDays(7)
        };

        Response.Cookies.Append("refreshToken", authExternalResponse.RefreshToken.RefreshToken.TokenString, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,           // required for SameSite=None; needs HTTPS
            SameSite = SameSiteMode.None, // "Strict" if front and back share the same site
            Expires = authExternalResponse.RefreshToken.RefreshToken.ExpireAt,
            Path = "/" // narrow scope so it isn't sent on every request
            //Path = "/api/V1/Authentication/refresh-token" // narrow scope so it isn't sent on every request
        });

        foreach (var role in authExternalResponse.Roles)
        {
            Response.Cookies.Append("Role", role ?? "Guest", options);
        }

    }

}
