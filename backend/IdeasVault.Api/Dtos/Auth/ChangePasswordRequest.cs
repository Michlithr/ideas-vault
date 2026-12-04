using System.ComponentModel.DataAnnotations;
using IdeasVault.Api.Constants;

namespace IdeasVault.Api.Dtos.Auth;

public sealed record ChangePasswordRequest(
  [property: Required, StringLength(AuthPolicy.PasswordMaxLength)] string CurrentPassword,
  [property: Required,
    StringLength(AuthPolicy.PasswordMaxLength, MinimumLength = AuthPolicy.PasswordMinLength)
  ] string NewPassword
);
