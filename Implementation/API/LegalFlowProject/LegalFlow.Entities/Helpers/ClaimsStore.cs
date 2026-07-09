using SecurityClaim = System.Security.Claims.Claim;

namespace LegalFlow.Entities.Helpers;
public static class ClaimsStore
{
    public static List<SecurityClaim> claims = new()
    {
        new SecurityClaim("Create Product", "false"),
        new SecurityClaim("Edit Product", "false"),
        new SecurityClaim("Delete Product", "false"),
    };

}
