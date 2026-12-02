using System.Globalization;

class Config
{
    private readonly Dictionary<string, string> values = new(StringComparer.OrdinalIgnoreCase);
    private readonly List<KeyValuePair<string, string>> stations = [];
    private readonly string directory;

    private Config(string directory) => this.directory = directory;

    public string? this[string key]
    {
        get
        {
            if(!IsStationKey(key)) return values.GetValueOrDefault(key);
            int index = stations.FindLastIndex(station => string.Equals(station.Key, key, StringComparison.OrdinalIgnoreCase));
            return index >= 0 ? stations[index].Value : null;
        }
    }
    public string this[string key, string defaultValue] => this[key] ?? defaultValue;
    public IReadOnlyList<KeyValuePair<string, string>> Stations => stations;
    public static Config Load(string path)
    {
        string fullPath;
        try {fullPath = Path.GetFullPath(path);}
        catch(ArgumentException) {throw new ConfigException($"Invalid config file path '{path}'.");}

        Config config = new Config(Path.GetDirectoryName(fullPath)!);

        int lineNumber = 0;
        foreach(string rawLine in File.ReadLines(fullPath))
        {
            lineNumber ++;

            string line = rawLine.Trim();
            if(line.Length == 0 || line.StartsWith('#')) continue;

            string[] parts = line.Split('=', 2, StringSplitOptions.TrimEntries);

            string key = parts[0];
            if(key.Length == 0) throw new ConfigException($"Line {lineNumber}: the key is empty.");

            bool isStation = IsStationKey(key);
            if(parts.Length == 1 && !isStation) throw new ConfigException($"Line {lineNumber}: expected a key and a value separated by '='.");

            string value = parts.Length == 2 ? parts[1] : "";
            if(isStation) config.stations.Add(new KeyValuePair<string, string>(key, value));
            else config.values[key] = value;
        }

        return config;
    }
    private static bool IsStationKey(string key) => key.StartsWith("station.", StringComparison.OrdinalIgnoreCase);
    public int? GetInteger(string key)
    {
        string? value = this[key];
        if(value is null) return null;

        if(int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int number)) return number;

        throw new ConfigException($"{key} must be an integer.");
    }
    public string ResolvePath(string path)
    {
        if(string.IsNullOrWhiteSpace(path)) throw new ConfigException("A configured file path is empty.");

        try {return Path.GetFullPath(path, directory);}
        catch(ArgumentException) {throw new ConfigException($"Invalid file path '{path}'.");}
    }
}
