namespace IdeasVault.Api.Features.Auth;

public sealed record LoginResponse(
  string AccessToken,
  DateTimeOffset ExpiresAt,
  Guid UserId,
  string Username,
  string? DisplayName
);