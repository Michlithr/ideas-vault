namespace IdeasVault.Api.Services.Auth;

public abstract record ChangePasswordResult
{
  public sealed record Changed : ChangePasswordResult;
  public sealed record InvalidCurrentPassword : ChangePasswordResult;
  public sealed record UserNotFound : ChangePasswordResult;
}