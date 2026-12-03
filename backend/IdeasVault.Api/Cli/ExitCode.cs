namespace IdeasVault.Api.Cli;

public enum ExitCode
{
  Success = 0,
  Error = 1,   // runtime failure or a declined prompt
  Usage = 2,   // bad arguments (shell convention)
}
