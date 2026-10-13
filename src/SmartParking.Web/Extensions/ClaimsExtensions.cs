using System.Security.Claims;
using SmartParking.Domain;

namespace SmartParking.Web.Extensions;

public static class ClaimsExtensions
{
    public static int? GetUserId(this ClaimsPrincipal user)
        => int.TryParse(user.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var id) ? id : null;

    public static bool IsStaff(this ClaimsPrincipal user)
        => user.IsInRole(RoleNames.Admin) || user.IsInRole(RoleNames.Staff);
}
