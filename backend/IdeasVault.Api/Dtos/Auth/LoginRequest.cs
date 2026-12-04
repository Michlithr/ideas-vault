using System.ComponentModel.DataAnnotations;
using IdeasVault.Api.Constants;

namespace IdeasVault.Api.Dtos.Auth;

public sealed record LoginRequest(
  [property: Required, StringLength(UserLimits.UsernameMaxLength)] string Username,
  [property: Required, StringLength(AuthPolicy.PasswordMaxLength)] string Password
);