namespace IdeasVault.Api.Dtos.Auth;

public sealed record LoginResponse(
  string AccessToken,
  DateTimeOffset ExpiresAt,
  Guid UserId,
  string Username,
  string? DisplayName
);