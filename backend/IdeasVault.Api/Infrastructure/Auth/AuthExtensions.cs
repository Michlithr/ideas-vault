using System.Threading.RateLimiting;
using IdeasVault.Api.Constants;
using IdeasVault.Api.Entities;
using IdeasVault.Api.Features.Auth;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;

namespace IdeasVault.Api.Infrastructure.Auth;

public static class AuthExtensions
{
  public static IServiceCollection AddAuth(this IServiceCollection services, IConfiguration config)
  {

    services.AddOptions<JwtOptions>()
      .Bind(config.GetSection("Jwt"))
      .ValidateDataAnnotations()
      .ValidateOnStart();

    services.AddOptions<LoginRateLimitOptions>()
      .Bind(config.GetSection(LoginRateLimitOptions.Section))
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

    services.AddRateLimiter(options =>
    {
      options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
      options.AddPolicy(RateLimitPolicies.Login, http =>
      {
        var limits = http.RequestServices.GetRequiredService<IOptions<LoginRateLimitOptions>>().Value;
        return RateLimitPartition.GetFixedWindowLimiter(
          partitionKey: http.Connection.RemoteIpAddress?.ToString() ?? "unknown",
          factory: _ => new FixedWindowRateLimiterOptions
          {
            PermitLimit = limits.PermitLimit,
            Window = TimeSpan.FromSeconds(limits.WindowSeconds),
            QueueLimit = 0,
          });
      });
      options.OnRejected = (ctx, _) =>
      {
        if (ctx.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
          ctx.HttpContext.Response.Headers.RetryAfter = ((int)retryAfter.TotalSeconds).ToString();
        return ValueTask.CompletedTask;
      };
    });

    return services;
  }
}