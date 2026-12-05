using Microsoft.IdentityModel.JsonWebTokens;

namespace IdeasVault.Api.Infrastructure.Auth;

public static class ClaimNames
{
  public const string Subject = JwtRegisteredClaimNames.Sub;
  public const string HouseholdId = "household_id";
}
