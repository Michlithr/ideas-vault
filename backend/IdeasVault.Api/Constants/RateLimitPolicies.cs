namespace IdeasVault.Api.Constants;

public static class RateLimitPolicies
{
  public const string Login = "login";
  public const int LoginPermitLimit = 5;
  public static readonly TimeSpan LoginWindow = TimeSpan.FromMinutes(1);
}
