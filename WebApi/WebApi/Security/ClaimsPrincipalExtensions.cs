using System.Security.Claims;
using Domain.Enums;

namespace WebApi.Security;

public static class ClaimsPrincipalExtensions
{
    public static string? GetObjectId(this ClaimsPrincipal principal) =>
        principal.FindFirstValue(AuthConstants.Claims.ObjectId)
        ?? principal.FindFirstValue(AuthConstants.Claims.ObjectIdLong);

    public static bool HasScope(this ClaimsPrincipal principal, string scope) =>
        principal.FindAll(AuthConstants.Claims.Scope)
            .Concat(principal.FindAll(AuthConstants.Claims.ScopeLong))
            .SelectMany(c => c.Value.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            .Contains(scope, StringComparer.Ordinal);

    /// <summary>Informational only. Never used to create or link accounts.</summary>
    public static string? GetEmail(this ClaimsPrincipal principal) =>
        principal.FindFirstValue(AuthConstants.Claims.Email)
        ?? principal.FindFirstValue(AuthConstants.Claims.Emails);

    public static AuthProvider? GetAuthProvider(this ClaimsPrincipal principal)
    {
        var idp = principal.FindFirstValue(AuthConstants.Claims.IdentityProvider);
        if (idp is null) return null;
        if (idp.Contains("google", StringComparison.OrdinalIgnoreCase)) return AuthProvider.Google;
        if (idp.Contains("live.com", StringComparison.OrdinalIgnoreCase)
            || idp.Contains("microsoft", StringComparison.OrdinalIgnoreCase)) return AuthProvider.Microsoft;
        return null;
    }
}
