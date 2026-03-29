using System.Security.Claims;

namespace MaisonLuxe.Web.Infrastructure;

public static class ClaimsPrincipalExtensions
{
    public static int? GetUserId(this ClaimsPrincipal user)
    {
        var v = user.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(v, out var id) ? id : null;
    }

    public static bool IsAdminUser(this ClaimsPrincipal user) =>
        user.FindFirstValue("IsAdmin") == "true";
}
