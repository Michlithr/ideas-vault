using System.ComponentModel.DataAnnotations;

namespace IdeasVault.Api.Infrastructure.Auth;

public class LoginRateLimitOptions
{
  public const string Section = "RateLimiting:Login";

  [Range(1, 1000)]
  public int PermitLimit { get; init; }

  [Range(1, 3600)]
  public int WindowSeconds { get; init; }
}
