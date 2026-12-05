using IdeasVault.Api.Infrastructure.Data;

namespace IdeasVault.Api.Features.Health;

public static class HealthExtensions
{
  public static IServiceCollection AddHealth(this IServiceCollection services)
  {
    services.AddHealthChecks().AddDbContextCheck<AppDbContext>(tags: ["ready"]);

    return services;
  }
}