using LegalFlow.Core.Features.Authentication.Command.Models;
using LegalFlow.Core.Features.RefreshTokenFeature.Command.Models;

namespace LegalFlow.API.Controllers.Auth;

public class AuthenticationController : AppControllerBase
{
    [AllowAnonymous]
    [HttpPost(Routing.ApplicationUserRouting.Create)]
    public async Task<IActionResult> Create([FromBody] AddUserCommand command)
    {
        var response = await _mediator.Send(command);
        return NewResult(response);
    }

    [HttpPost(Routing.Authentication.SignIn)]
    [AllowAnonymous]
    public async Task<IActionResult> Login(SignInCommand command)
    {
        var response = await _mediator.Send(command);
        if (!response.Succeeded) return BadRequest(response);

        SetRefreshTokenCookie(response.Data.RefreshToken.TokenString, response.Data.RefreshToken.ExpireAt);

        // Only the access token goes to the client body
        return Ok(new { accessToken = response.Data.AccessToken });
    }

    [HttpPost(Routing.Authentication.RefreshToken)]
    [AllowAnonymous]
    public async Task<IActionResult> RefreshToken()
    {
        var refreshToken = Request.Cookies["refreshToken"];
        if (string.IsNullOrEmpty(refreshToken)) return Unauthorized();

        var response = await _mediator.Send(new RefreshTokenCommand { RefreshToken = refreshToken });
        if (!response.Succeeded)
        {
            Response.Cookies.Delete("refreshToken");
            return Unauthorized(response);
        }

        SetRefreshTokenCookie(response.Data.RefreshToken.TokenString, response.Data.RefreshToken.ExpireAt);
        return Ok(new { accessToken = response.Data.AccessToken });
    }

    [HttpPost(Routing.Authentication.Logout)]
    [AllowAnonymous]
    public async Task<IActionResult> Logout()
    {
        var refreshToken = Request.Cookies["refreshToken"];

        // المتصفح مبيحذفش الكوكي إلا لو خصائص الحذف مطابقة لخصائص الإنشاء
        // (Secure و SameSite و Path). الحذف القديم كان بـ Path بس، فالكوكي
        // كان بيفضل موجود ويرجّع المستخدم لنفس الحساب بعد أول refresh.
        Response.Cookies.Delete("refreshToken", new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.None,
            Path = "/"
        });

        var response = await _mediator.Send(new LogoutCommand
        {
            RefreshToken = refreshToken
        });

        return Ok(response);
    }

    [HttpPost("api/V1/Authentication/upgrade-to-client")]
    [Authorize(Roles = "TempClient")]
    public async Task<IActionResult> UpgradeToClient()
    {
        var response = await _mediator.Send(new UpgradeToClientCommand());
        return NewResult(response);
    }

    private void SetRefreshTokenCookie(string token, DateTime expires)
    {
        Response.Cookies.Append("refreshToken", token, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,           // required for SameSite=None; needs HTTPS
            SameSite = SameSiteMode.None, // "Strict" if front and back share the same site
            Expires = expires,
            //Path = "/api/V1/Authentication/refresh-token" // narrow scope so it isn't sent on every request     
            Path = "/" // narrow scope so it isn't sent on every request     
        });
    }

}