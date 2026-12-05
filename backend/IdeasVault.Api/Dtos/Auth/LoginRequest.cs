using System.ComponentModel.DataAnnotations;
using IdeasVault.Api.Constants;

namespace IdeasVault.Api.Dtos.Auth;

public sealed record LoginRequest(
  [Required, StringLength(UserLimits.UsernameMaxLength)] string Username,
  [Required, StringLength(AuthPolicy.PasswordMaxLength)] string Password
);