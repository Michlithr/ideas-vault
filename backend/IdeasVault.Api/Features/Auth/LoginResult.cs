namespace IdeasVault.Api.Features.Auth;

public abstract record LoginResult
{
  public sealed record Success(LoginResponse Response) : LoginResult;
  public sealed record InvalidCredentials : LoginResult;
}