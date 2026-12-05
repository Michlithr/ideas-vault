using System.Security.Claims;
using IdeasVault.Api.Auth;

namespace IdeasVault.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
  public static Guid GetUserId(this ClaimsPrincipal user) =>
    Guid.Parse(user.FindFirstValue(ClaimNames.Subject)
      ?? throw new InvalidOperationException("No sub claim on an authenticated user."));
}