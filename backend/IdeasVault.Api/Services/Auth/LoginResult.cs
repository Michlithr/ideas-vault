using IdeasVault.Api.Dtos.Auth;

namespace IdeasVault.Api.Services.Auth;

public abstract record LoginResult
{
  public sealed record Success(LoginResponse Response) : LoginResult;
  public sealed record InvalidCredentials : LoginResult;
}