class CircularQueue<T> : IQueue<T>
{
    private readonly T[] items;
    private int head;
    private int tail;

    public int Size {get; private set;}
    public int Capacity => items.Length;
    public bool IsFull => Size == Capacity;

    public CircularQueue(int capacity)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(capacity);
        items = new T[capacity];
    }

    public void Enqueue(T item)
    {
        if(IsFull) throw new QueueFullException(Capacity);

        items[tail] = item;
        tail = (tail + 1) % Capacity;
        Size ++;
    }

    public T Dequeue()
    {
        if(Size == 0) throw new InvalidOperationException("The queue is empty.");
        
        T item = items[head];
        items[head] = default!;
        head = (head + 1) % Capacity;
        Size --;
        return item;
    }
}
