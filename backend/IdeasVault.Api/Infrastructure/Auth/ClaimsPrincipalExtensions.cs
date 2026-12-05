using System.Security.Claims;

namespace IdeasVault.Api.Infrastructure.Auth;

public static class ClaimsPrincipalExtensions
{
  public static Guid GetUserId(this ClaimsPrincipal user) =>
    Guid.Parse(user.FindFirstValue(ClaimNames.Subject)
      ?? throw new InvalidOperationException("No sub claim on an authenticated user."));
}