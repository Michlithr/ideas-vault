using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace IdeasVault.Api.Infrastructure.Auth;

public class JwtOptions
{
  [Required, MinLength(32)]
  public string Secret { get; init; } = "";

  [Required]
  public string Issuer { get; init; } = "";

  [Required]
  public string Audience { get; init; } = "";

  [Range(1, 1440)]
  public int LifetimeMinutes { get; init; }

  public const string SigningAlgorithm = SecurityAlgorithms.HmacSha256;

  public SymmetricSecurityKey CreateSigningKey() => new(Encoding.UTF8.GetBytes(Secret));
}