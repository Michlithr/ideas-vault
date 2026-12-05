using System.ComponentModel.DataAnnotations;

namespace IdeasVault.Api.Features.Auth;

public sealed record ChangePasswordRequest(
  [Required, StringLength(AuthPolicy.PasswordMaxLength)] string CurrentPassword,
  [Required,
    StringLength(AuthPolicy.PasswordMaxLength, MinimumLength = AuthPolicy.PasswordMinLength)
  ] string NewPassword
) : IValidatableObject
{
  public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
  {
    if (string.Equals(NewPassword, CurrentPassword, StringComparison.Ordinal))
      yield return new ValidationResult(
        "New password must differ from the current password.", [nameof(NewPassword)]);
  }
}
