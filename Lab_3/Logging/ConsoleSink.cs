class ConsoleSink : ISink
{
    public void Write(string line) => Console.WriteLine(line);
}
