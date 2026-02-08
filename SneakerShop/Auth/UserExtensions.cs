using System.Security.Claims;

namespace SneakerShop.Auth;

public static class UserExtensions
{
    public static string GetUserIdOrThrow(this ClaimsPrincipal user)
    {
        var id = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(id))
            throw new UnauthorizedAccessException("User id not found in token.");
        return id;
    }
}
