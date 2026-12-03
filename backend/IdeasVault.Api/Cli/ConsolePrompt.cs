using System.Text;

namespace IdeasVault.Api.Cli;

public static class ConsolePrompt
{
  // Reads a line without echoing it to the terminal.
  public static string ReadSecret(string label)
  {
    Console.Write($"{label}: ");
    var input = new StringBuilder();
    while (Console.ReadKey(intercept: true) is var key && key.Key != ConsoleKey.Enter)
    {
      if (key.Key == ConsoleKey.Backspace)
      {
        if (input.Length > 0) input.Length--;
      }
      else if (!char.IsControl(key.KeyChar))
      {
        input.Append(key.KeyChar);
      }
    }
    Console.WriteLine();
    return input.ToString();
  }
}
