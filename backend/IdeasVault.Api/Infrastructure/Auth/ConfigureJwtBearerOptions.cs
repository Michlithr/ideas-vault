using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Options;

namespace IdeasVault.Api.Infrastructure.Auth;

public class ConfigureJwtBearerOptions(IOptions<JwtOptions> jwtOptions) : IConfigureNamedOptions<JwtBearerOptions>
{
  public void Configure(string? name, JwtBearerOptions options)
  {
    // Options are named per auth scheme; only configure ours.
    if (name != JwtBearerDefaults.AuthenticationScheme) return;

    var jwt = jwtOptions.Value;
    options.MapInboundClaims = false;
    options.TokenValidationParameters = new()
    {
      ValidIssuer = jwt.Issuer,
      ValidAudience = jwt.Audience,
      IssuerSigningKey = jwt.CreateSigningKey(),
      ValidAlgorithms = [JwtOptions.SigningAlgorithm],
      ValidateIssuer = true,
      ValidateAudience = true,
      ValidateIssuerSigningKey = true,
      ValidateLifetime = true,
      ClockSkew = TimeSpan.FromSeconds(30)
    };
  }

  public void Configure(JwtBearerOptions options) => Configure(JwtBearerDefaults.AuthenticationScheme, options);
}
