namespace IdeasVault.Api.Infrastructure.Auth;

public sealed record IssuedToken(string Value, DateTimeOffset ExpiresAt);