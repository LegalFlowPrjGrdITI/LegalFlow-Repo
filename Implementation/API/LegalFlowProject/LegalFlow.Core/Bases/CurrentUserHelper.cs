
namespace LegalFlow.Core.Bases;

public static class CurrentUserHelper
{
    public static Guid? GetCurrentUserId(IHttpContextAccessor httpContextAccessor)
    {
        var idClaim = httpContextAccessor.HttpContext?.User?.Claims
            .FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;

        return Guid.TryParse(idClaim, out var id) ? id : null;
    }
}