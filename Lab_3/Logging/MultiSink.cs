class MultiSink : ISink
{
    private readonly ISink[] sinks;

    public MultiSink(IEnumerable<ISink> sinks) => this.sinks = sinks.ToArray();

    public void Write(string line)
    {
        foreach(ISink sink in sinks) sink.Write(line);
    }
}
