

namespace LegalFlow.Core.Features.Authentication.Command.Models;

public class SignInCommand : IRequest<Response<JwtAuthResult>>
{
    public string Email { get; set; }
    public string Password { get; set; }
}

public class LogoutCommand : IRequest<Response<string>>
{
    /// <summary>
    /// الـ refresh token المقروء من الكوكي — بيتلغى في الداتابيز
    /// عشان محدش يقدر يستخدمه تاني بعد الخروج.
    /// </summary>
    public string? RefreshToken { get; set; }
}
