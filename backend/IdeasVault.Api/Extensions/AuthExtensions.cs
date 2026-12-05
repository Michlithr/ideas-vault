using IdeasVault.Api.Auth;
using IdeasVault.Api.Entities;
using IdeasVault.Api.Services.Auth;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace IdeasVault.Api.Extensions;

public static class AuthExtensions
{
  public static IServiceCollection AddAuth(this IServiceCollection services, IConfiguration config)
  {

    services.AddOptions<JwtOptions>()
      .Bind(config.GetSection("Jwt"))
      .ValidateDataAnnotations()
      .ValidateOnStart();

    services.ConfigureOptions<ConfigureJwtBearerOptions>();

    services.AddSingleton(TimeProvider.System);
    services.AddSingleton<ITokenService, JwtTokenService>();
    services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();

    services.AddScoped<IAuthService, AuthService>();

    services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
    // Every endpoint requires an authenticated user unless marked [AllowAnonymous].
    services.AddAuthorizationBuilder().SetFallbackPolicy(
      new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

    return services;
  }
}