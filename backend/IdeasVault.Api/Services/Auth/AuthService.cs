using IdeasVault.Api.Auth;
using IdeasVault.Api.Dtos.Auth;
using IdeasVault.Api.Entities;
using IdeasVault.Api.Repositories;
using Microsoft.AspNetCore.Identity;

namespace IdeasVault.Api.Services.Auth;

public sealed class AuthService(
  IUserRepository users,
  IPasswordHasher<User> hasher,
  ITokenService tokens,
  IUnitOfWork unitOfWork) : IAuthService
{
  // Computed once per process. Checked when the user doesn't exist, so both
  // failure paths cost one hash verification. PasswordHasher ignores the user arg.
  private static readonly string DummyHash =
    new PasswordHasher<User>().HashPassword(null!, "timing-equalizer");

  public async Task<LoginResult> LoginAsync(LoginRequest request, CancellationToken ct = default)
  {
    var user = await users.GetByUsernameAsync(request.Username, ct);

    if (user is null)
    {
      hasher.VerifyHashedPassword(null!, DummyHash, request.Password);
      return new LoginResult.InvalidCredentials();
    }

    var verification = hasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
    if (verification == PasswordVerificationResult.Failed) return new LoginResult.InvalidCredentials();

    if (verification == PasswordVerificationResult.SuccessRehashNeeded)
    {
      user.PasswordHash = hasher.HashPassword(user, request.Password);
      await unitOfWork.SaveChangesAsync(ct);
    }

    var token = tokens.CreateToken(user);

    return new LoginResult.Success(
      new LoginResponse(token.Value, token.ExpiresAt, user.Id, user.Username, user.DisplayName));
  }

  public async Task<ChangePasswordResult> ChangePasswordAsync(
    Guid userId, ChangePasswordRequest request, CancellationToken ct = default)
  {
    var user = await users.GetByIdAsync(userId, ct);

    if (user is null) return new ChangePasswordResult.UserNotFound();

    var verification = hasher.VerifyHashedPassword(user, user.PasswordHash, request.CurrentPassword);
    if (verification == PasswordVerificationResult.Failed) return new ChangePasswordResult.InvalidCurrentPassword();

    user.PasswordHash = hasher.HashPassword(user, request.NewPassword);
    await unitOfWork.SaveChangesAsync(ct);

    return new ChangePasswordResult.Changed();
  }
}