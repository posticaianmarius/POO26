class FileSink : ISink
{
    private readonly string path;
    private readonly object sync = new();

    public FileSink(string path) => this.path = path;

    public void Write(string line)
    {
        lock(sync) File.AppendAllText(path, line + Environment.NewLine);
    }
}
