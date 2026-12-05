using System.Diagnostics.CodeAnalysis;
using IdeasVault.Api.Constants;
using IdeasVault.Api.Features.Auth;

namespace IdeasVault.Api.Cli;

public sealed record CreateUserArgs(string Username, Guid? HouseholdId)
{
  public const string Usage = "Usage: create-user <username> [--household <id>]";

  // args[0] is the command name ("create-user"), matched in Program.cs.
  public static bool TryParse(
    string[] args,
    [NotNullWhen(true)] out CreateUserArgs? result,
    [NotNullWhen(false)] out string? error)
  {
    switch (args)
    {
      case [_, var username]:
        return TryCreate(username, rawHouseholdId: null, out result, out error);
      case [_, var username, "--household", var rawHouseholdId]:
        return TryCreate(username, rawHouseholdId, out result, out error);
      default:
        result = null;
        error = Usage;
        return false;
    }
  }

  private static bool TryCreate(
    string rawUsername,
    string? rawHouseholdId,
    [NotNullWhen(true)] out CreateUserArgs? result,
    [NotNullWhen(false)] out string? error)
  {
    result = null;

    var username = rawUsername.Trim();
    if (username.Length == 0)
    {
      error = "Username must not be blank.";
      return false;
    }

    if (username.Length is < AuthPolicy.UsernameMinLength or > UserLimits.UsernameMaxLength)
    {
      error = $"Username must be {AuthPolicy.UsernameMinLength}-{UserLimits.UsernameMaxLength} characters.";
      return false;
    }

    if (!AuthPolicy.UsernameRegex().IsMatch(username))
    {
      error = AuthPolicy.UsernamePatternError;
      return false;
    }

    Guid? householdId = null;
    if (rawHouseholdId is not null)
    {
      if (!Guid.TryParse(rawHouseholdId, out var parsed))
      {
        error = $"'{rawHouseholdId}' is not a valid household id.";
        return false;
      }
      householdId = parsed;
    }

    result = new CreateUserArgs(username, householdId);
    error = null;
    return true;
  }
}
