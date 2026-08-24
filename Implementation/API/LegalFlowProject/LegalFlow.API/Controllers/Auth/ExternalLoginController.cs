using LegalFlow.Core.Features.Auth.ExternalLoginFeature.Commands.Models;
using LegalFlow.Core.Features.Auth.ExternalLoginFeature.Queries.Models;
using LegalFlow.Core.Features.Auth.ExternalLoginFeature.Queries.Results;
using MediatR;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;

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
        // كوكي الـ External من محاولة سابقة ممكن يخلي GetExternalLoginInfoAsync
        // يرجّع بيانات المستخدم القديم، وكوكي Identity.Application بيسيب
        // جلسة مفتوحة لمستخدم مش المقصود. بننضّفهم قبل أي محاولة جديدة.
        await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);
        await HttpContext.SignOutAsync(IdentityConstants.ApplicationScheme);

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

        // كوكي الـ External مخصص لاستخدام واحد — بننضّفه بعد قراءته
        await HttpContext.SignOutAsync(IdentityConstants.ExternalScheme);

        if (!result.IsSuccess && result.ReturnToLogin)
            return RedirectToAction("SignIn", "Authentication");

        if (!result.IsSuccess && result.ReturnToRegister)
            return RedirectToAction("Create", "Authentication");

        SetCookies(result);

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

        //Response.Cookies.Append("Id", authExternalResponse.Id ?? "", options);
        //Response.Cookies.Append("Email", authExternalResponse.Email, options);
        //Response.Cookies.Append("Name", authExternalResponse.UserName, options);
        //Response.Cookies.Append("ImagePath", authExternalResponse.ImagePath ?? string.Empty, options);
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
