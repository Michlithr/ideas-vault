using IdeasVault.Api.Infrastructure.Auth;
using IdeasVault.Api.Infrastructure.Data;
using IdeasVault.Api.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace IdeasVault.Api.Features.Auth;

public sealed class AuthService(
  AppDbContext db,
  IPasswordHasher<User> hasher,
  ITokenService tokens,
  ICurrentUser currentUser) : IAuthService
{
  // Computed once per process. Checked when the user doesn't exist, so both
  // failure paths cost one hash verification. PasswordHasher ignores the user arg.
  private static readonly string DummyHash =
    new PasswordHasher<User>().HashPassword(null!, "timing-equalizer");

  public async Task<LoginResult> LoginAsync(LoginRequest request, CancellationToken ct = default)
  {
    var user = await db.Users.FirstOrDefaultAsync(u => u.Username == request.Username, ct);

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
      await db.SaveChangesAsync(ct);
    }

    var token = tokens.CreateToken(user);

    return new LoginResult.Success(
      new LoginResponse(token.Value, token.ExpiresAt, user.Id, user.Username, user.DisplayName));
  }

  public async Task<ChangePasswordResult> ChangePasswordAsync(
    ChangePasswordRequest request, CancellationToken ct = default)
  {
    var user = await db.Users.FindAsync([currentUser.UserId], ct);

    if (user is null) return new ChangePasswordResult.UserNotFound();

    var verification = hasher.VerifyHashedPassword(user, user.PasswordHash, request.CurrentPassword);
    if (verification == PasswordVerificationResult.Failed) return new ChangePasswordResult.InvalidCurrentPassword();

    user.PasswordHash = hasher.HashPassword(user, request.NewPassword);
    await db.SaveChangesAsync(ct);

    return new ChangePasswordResult.Changed();
  }
}