using IdeasVault.Api.Entities;
using IdeasVault.Api.Features.Auth;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;

namespace IdeasVault.Api.Infrastructure.Auth;

public static class AuthExtensions
{
  public static IServiceCollection AddAuth(this IServiceCollection services, IConfiguration config)
  {

    services.AddOptions<JwtOptions>()
      .Bind(config.GetSection("Jwt"))
      .ValidateDataAnnotations()
      .ValidateOnStart();

    services.ConfigureOptions<ConfigureJwtBearerOptions>();

    services.AddSingleton<ITokenService, JwtTokenService>();
    services.AddSingleton<IPasswordHasher<User>, PasswordHasher<User>>();

    services.AddHttpContextAccessor();
    services.AddScoped<ICurrentUser, HttpCurrentUser>();
    services.AddScoped<IAuthService, AuthService>();

    services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();
    // Every endpoint requires an authenticated user unless marked [AllowAnonymous].
    services.AddAuthorizationBuilder().SetFallbackPolicy(
      new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

    return services;
  }
}