using System.Diagnostics;
using IdeasVault.Api.Features.Auth;

namespace IdeasVault.Api.Cli;

public static class CreateUserCommand
{
  public static async Task<ExitCode> RunAsync(IServiceProvider services, string[] args)
  {
    if (CreateUserArgs.IsHelpRequest(args))
    {
      Console.WriteLine(CreateUserArgs.Help);
      return ExitCode.Success;
    }

    if (!CreateUserArgs.TryParse(args, out var input, out var argsError))
      return Fail(argsError, ExitCode.Usage);

    if (Console.IsInputRedirected)
      return Fail(
        "create-user needs an interactive terminal for the password prompt " +
        "(with docker: `docker compose exec`, without -T).",
        ExitCode.Usage);

    var password = ConsolePrompt.ReadSecret("Password");
    var confirmation = ConsolePrompt.ReadSecret("Repeat password");
    if (ValidatePassword(password, confirmation) is { } passwordError)
      return Fail(passwordError, ExitCode.Usage);

    using var scope = services.CreateScope();
    var handler = ActivatorUtilities.CreateInstance<CreateUserHandler>(scope.ServiceProvider);
    var result = await handler.HandleAsync(input, password);

    return Report(result, input);
  }

  private static string? ValidatePassword(string password, string confirmation)
  {
    if (password.Length is < AuthPolicy.PasswordMinLength or > AuthPolicy.PasswordMaxLength)
      return $"Password must be {AuthPolicy.PasswordMinLength}-{AuthPolicy.PasswordMaxLength} characters.";
    if (password != confirmation)
      return "Passwords do not match.";
    return null;
  }

  private static ExitCode Report(CreateUserResult result, CreateUserArgs input) => result switch
  {
    CreateUserResult.Created created =>
      Succeed($"Created user '{input.Username}' in household {created.HouseholdId}."),
    CreateUserResult.UserAlreadyExists =>
      Succeed($"User '{input.Username}' already exists. Nothing to do."),
    CreateUserResult.HouseholdNotFound =>
      Fail($"Household '{input.HouseholdId}' does not exist.", ExitCode.Error),
    _ => throw new UnreachableException(),
  };

  private static ExitCode Succeed(string message)
  {
    Console.WriteLine(message);
    return ExitCode.Success;
  }

  private static ExitCode Fail(string message, ExitCode code)
  {
    Console.Error.WriteLine(message);
    return code;
  }
}
