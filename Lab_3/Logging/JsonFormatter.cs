using System.Globalization;
using System.Text.Json;

class JsonFormatter : IFormatter
{
    public string Format(string name, Logger.LogLevel level, string message)
    {
        string time = DateTime.Now.ToString("HH:mm:ss", CultureInfo.InvariantCulture);
        return JsonSerializer.Serialize(new {time, level = level.ToString().ToUpperInvariant(), logger = name, message});
    }
}
