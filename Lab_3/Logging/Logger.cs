class Logger
{
    public enum LogLevel {Trace, Info, Warn, Error}

    private readonly string name;
    private readonly LogLevel minimumLevel;
    private readonly IFormatter formatter;
    private readonly ISink sink;

    public Logger(string name, LogLevel minimumLevel, IFormatter formatter, ISink sink)
    {
        this.name = name;
        this.minimumLevel = minimumLevel;
        this.formatter = formatter;
        this.sink = sink;
    }

    public void Trace(string message) => Log(LogLevel.Trace, message);
    public void Info(string message) => Log(LogLevel.Info, message);
    public void Warn(string message) => Log(LogLevel.Warn, message);
    public void Error(string message) => Log(LogLevel.Error, message);

    public void Log(LogLevel level, string message)
    {
        if(level < minimumLevel) return;
        sink.Write(formatter.Format(name, level, message));
    }
}
