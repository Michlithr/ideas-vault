using System.Text.RegularExpressions;

namespace IdeasVault.Api.Features.Auth;

public static partial class AuthPolicy
{
  public const int UsernameMinLength = 3;
  public const string UsernamePattern = @"^[A-Za-z0-9_-]+$";
  public const string UsernamePatternError = "Username may contain only letters, digits, '_' and '-'.";
  public const int PasswordMinLength = 8;
  public const int PasswordMaxLength = 128;

  [GeneratedRegex(UsernamePattern)]
  public static partial Regex UsernameRegex();
}