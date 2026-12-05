namespace IdeasVault.Api.Features.Auth;

public interface IAuthService
{
  public Task<LoginResult> LoginAsync(LoginRequest request, CancellationToken ct = default);
  public Task<ChangePasswordResult> ChangePasswordAsync(
    ChangePasswordRequest request, CancellationToken ct = default);
}