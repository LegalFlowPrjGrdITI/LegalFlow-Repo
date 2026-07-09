
namespace LegalFlow.Entities.Helpers;

public static class ClaimsStore
{
    public static List<System.Security.Claims.Claim> Claims = new()
    {
        new System.Security.Claims.Claim("Create Product", "false"),
        new System.Security.Claims.Claim("Edit Product", "false"),
        new System.Security.Claims.Claim("Delete Product", "false")
    };
}
