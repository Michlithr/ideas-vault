using System.Diagnostics.CodeAnalysis;
using IdeasVault.Api.Constants;
using IdeasVault.Api.Features.Auth;

namespace IdeasVault.Api.Cli;

public sealed record CreateUserArgs(string Username, Guid? HouseholdId)
{
  public const string Usage = "Usage: create-user <username> [--household <id>]";

  public static readonly string Help = $"""
    {Usage}

    Creates a user and prompts for the password twice (needs an interactive terminal).

    Arguments:
      <username>          {AuthPolicy.UsernameMinLength}-{UserLimits.UsernameMaxLength} characters: letters, digits, '_' and '-'

    Options:
      --household <id>    Add the user to an existing household. Without it, a new
                          household is created and its id is printed.
      -h, --help          Show this help.

    Password: {AuthPolicy.PasswordMinLength}-{AuthPolicy.PasswordMaxLength} characters.
    Exit codes: 0 success (also when the user already exists), 1 error, 2 bad usage.
    """;

  // args[0] is the command name ("create-user"), matched in Program.cs.
  public static bool IsHelpRequest(string[] args) => args is [_, "-h" or "--help"];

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
        error = $"{Usage}\nRun 'create-user --help' for details.";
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
