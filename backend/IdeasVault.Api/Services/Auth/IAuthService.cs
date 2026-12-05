using IdeasVault.Api.Dtos.Auth;

namespace IdeasVault.Api.Services.Auth;

public interface IAuthService
{
  public Task<LoginResult> LoginAsync(LoginRequest request, CancellationToken ct = default);
  public Task<ChangePasswordResult> ChangePasswordAsync(
    Guid userId, ChangePasswordRequest request, CancellationToken ct = default);
}