using System.Collections.Concurrent;

class AsyncSink : ISink, IDisposable
{
    private readonly ISink sink;
    private readonly BlockingCollection<string> lines = new();
    private readonly object sync = new();
    private readonly Task worker;
    private bool disposed;

    public AsyncSink(ISink sink)
    {
        this.sink = sink;
        worker = Task.Factory.StartNew(WriteLines, CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);
    }

    public void Write(string line)
    {
        lock(sync)
        {
            ObjectDisposedException.ThrowIf(disposed, this);
            if(worker.IsFaulted) worker.GetAwaiter().GetResult();
            lines.Add(line);
        }
    }

    private void WriteLines()
    {
        foreach(string line in lines.GetConsumingEnumerable()) sink.Write(line);
    }

    public void Dispose()
    {
        lock(sync)
        {
            if(disposed) return;

            disposed = true;
            lines.CompleteAdding();

            try {worker.GetAwaiter().GetResult();}
            finally {lines.Dispose();}
        }
    }
}
