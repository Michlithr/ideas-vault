using System.ComponentModel.DataAnnotations;
using IdeasVault.Api.Constants;

namespace IdeasVault.Api.Features.Auth;

public sealed record ChangePasswordRequest(
  [Required, StringLength(AuthPolicy.PasswordMaxLength)] string CurrentPassword,
  [Required,
    StringLength(AuthPolicy.PasswordMaxLength, MinimumLength = AuthPolicy.PasswordMinLength)
  ] string NewPassword
);
