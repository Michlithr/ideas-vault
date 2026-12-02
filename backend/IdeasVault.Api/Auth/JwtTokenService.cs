using System.Security.Claims;
using IdeasVault.Api.Entities;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace IdeasVault.Api.Auth;

public class JwtTokenService(IOptions<JwtOptions> jwtOptions, TimeProvider clock) : ITokenService
{
  private static readonly JsonWebTokenHandler Handler = new();

  public string CreateToken(User user)
  {
    var jwt = jwtOptions.Value;
    var now = clock.GetUtcNow().UtcDateTime;

    var descriptor = new SecurityTokenDescriptor
    {
      Subject = new ClaimsIdentity([
        new Claim(ClaimNames.Subject, user.Id.ToString()),
        new Claim(ClaimNames.HouseholdId, user.HouseholdId.ToString())
      ]),
      Issuer = jwt.Issuer,
      Audience = jwt.Audience,
      IssuedAt = now,
      Expires = now.AddMinutes(jwt.LifetimeMinutes),
      SigningCredentials = new(jwt.CreateSigningKey(), JwtOptions.SigningAlgorithm)
    };

    return Handler.CreateToken(descriptor);
  }
}
