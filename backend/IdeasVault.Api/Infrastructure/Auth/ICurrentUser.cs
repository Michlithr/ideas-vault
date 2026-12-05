namespace IdeasVault.Api.Infrastructure.Auth;

public interface ICurrentUser
{
  Guid UserId { get; }
  Guid HouseholdId { get; }
}
