using System.Globalization;
using System.Text.RegularExpressions;

class PatternFormatter : IFormatter
{
    public const string DefaultPattern = "[%t] [%l] %n: %m";

    private static readonly Regex Tokens = new("%[tlnmr]");
    private static readonly string[][] randomMessages = [["Checking input", "Processing data"], ["Operation completed", "Everything looks good"], ["Check the input", "Something unexpected"], ["Operation failed", "Invalid data"]];
    private readonly string pattern;

    public PatternFormatter(string pattern = DefaultPattern) => this.pattern = pattern;

    public string Format(string name, Logger.LogLevel level, string message)
    {
        string time = DateTime.Now.ToString("HH:mm:ss", CultureInfo.InvariantCulture);
        string[] options = randomMessages[(int)level];
        string randomMessage = pattern.Contains("%r", StringComparison.Ordinal) ? options[Random.Shared.Next(options.Length)] : "";
        return Tokens.Replace(pattern, ReplaceToken);

        string ReplaceToken(Match match) => match.Value switch
        {
            "%t" => time,
            "%l" => level.ToString().ToUpperInvariant(),
            "%n" => name,
            "%m" => message,
            "%r" => randomMessage,
            _ => match.Value
        };
    }
}
