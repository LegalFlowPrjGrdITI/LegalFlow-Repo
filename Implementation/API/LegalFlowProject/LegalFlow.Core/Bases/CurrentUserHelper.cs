namespace LegalFlow.Core.Bases;

public static class CurrentUserHelper
{
    //public static Guid? GetCurrentUserId(IHttpContextAccessor httpContextAccessor)
    //{
    //    var user = httpContextAccessor.HttpContext?.User;
    //    if (user == null) return null;

    //    var idClaim = user.FindFirst("Id")?.Value
    //               ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value
    //               ?? user.FindFirst("nameid")?.Value;

    //    return Guid.TryParse(idClaim, out var id) ? id : null;
    //}
    public static Guid? GetCurrentUserId(IHttpContextAccessor httpContextAccessor)
    {
        var user = httpContextAccessor.HttpContext?.User;
        if (user == null) return null;

        var idClaim = user.FindFirst("Id")?.Value
                   ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value
                   ?? user.FindFirst("nameid")?.Value;

        return Guid.TryParse(idClaim, out var id) ? id : null;
    }
}