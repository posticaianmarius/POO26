class QueueFullException : InvalidOperationException
{
    public QueueFullException(int capacity) : base($"Queue capacity {capacity} has been reached.") {}
}
