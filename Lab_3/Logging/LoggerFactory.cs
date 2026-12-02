class LoggerFactory : IDisposable
{
    private readonly Logger.LogLevel level;
    private readonly IFormatter formatter;
    private readonly ISink sink;

    public LoggerFactory(Config config)
    {
        List<string> defaults = [];

        string levelName = ReadSetting("log.level", "INFO");
        level = levelName.ToUpperInvariant() switch
        {
            "TRACE" => Logger.LogLevel.Trace,
            "INFO" => Logger.LogLevel.Info,
            "WARN" => Logger.LogLevel.Warn,
            "ERROR" => Logger.LogLevel.Error,
            _ => throw new ConfigException($"Unknown log level '{levelName}'.")
        };

        string format = ReadSetting("log.format", "pattern");
        formatter = format.ToLowerInvariant() switch
        {
            "pattern" => new PatternFormatter(ReadSetting("log.pattern", PatternFormatter.DefaultPattern)),
            "json" or "structured" => new JsonFormatter(),
            _ => throw new ConfigException($"Unknown log format '{format}'.")
        };

        List<ISink> sinks = [];
        string names = ReadSetting("log.sinks", "console");
        foreach(string name in names.Split(',', StringSplitOptions.TrimEntries))
        {
            sinks.Add(name.ToLowerInvariant() switch
            {
                "console" => new ConsoleSink(),
                "file" => new FileSink(config.ResolvePath(ReadSetting("log.file", "app.log"))),
                _ => throw new ConfigException($"Unknown log sink '{name}'.")
            });
        }

        if(!bool.TryParse(config["log.async", "false"], out bool useAsync)) throw new ConfigException("log.async must be true or false.");
        ISink destination = sinks.Count == 1 ? sinks[0] : new MultiSink(sinks);
        sink = useAsync ? new AsyncSink(destination) : destination;

        Logger logger = Create("LoggerFactory");
        try
        {
            foreach(string warning in defaults) logger.Warn(warning);
        }
        catch
        {
            Dispose();
            throw;
        }

        string ReadSetting(string key, string fallback)
        {
            string? value = config[key];
            if(value is not null) return value;

            defaults.Add($"{key} is missing. Using '{fallback}'.");
            return fallback;
        }
    }

    public Logger Create(string name) => new Logger(name, level, formatter, sink);
    public void Dispose() => (sink as IDisposable)?.Dispose();
}
