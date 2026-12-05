using Microsoft.AspNetCore.Diagnostics.HealthChecks;

namespace IdeasVault.Api.Features.Health;

public static class HealthEndpoints
{
  public static IEndpointRouteBuilder MapHealth(this IEndpointRouteBuilder endpoints)
  {
    var group = endpoints.MapGroup("/health");

    group.MapHealthChecks("/live", LiveOptions).AllowAnonymous();
    group.MapHealthChecks("/ready", ReadyOptions).AllowAnonymous();

    return endpoints;
  }

  private static readonly HealthCheckOptions LiveOptions = new() { Predicate = _ => false };
  private static readonly HealthCheckOptions ReadyOptions = new() { Predicate = check => check.Tags.Contains("ready") };
}