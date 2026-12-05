using System.Security.Claims;

namespace IdeasVault.Api.Infrastructure.Auth;

public sealed class HttpCurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
  private ClaimsPrincipal Principal => accessor.HttpContext?.User
    ?? throw new InvalidOperationException("ICurrentUser used outside an HTTP request.");

  public Guid UserId => Principal.GetUserId();
  public Guid HouseholdId => Principal.GetHouseholdId();
}
