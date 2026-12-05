using System.Security.Claims;

namespace IdeasVault.Api.Infrastructure.Auth;

public static class ClaimsPrincipalExtensions
{
  public static Guid GetUserId(this ClaimsPrincipal user) => user.GetGuidClaim(ClaimNames.Subject);

  public static Guid GetHouseholdId(this ClaimsPrincipal user) => user.GetGuidClaim(ClaimNames.HouseholdId);

  private static Guid GetGuidClaim(this ClaimsPrincipal user, string type) =>
    Guid.Parse(user.FindFirstValue(type)
      ?? throw new InvalidOperationException($"No '{type}' claim on the current user."));
}
