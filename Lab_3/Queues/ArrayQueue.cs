class ArrayQueue<T> : IQueue<T>
{
    private CircularQueue<T> queue;

    public int Size => queue.Size;

    public ArrayQueue(int capacity = 8) => queue = new CircularQueue<T>(capacity);

    public void Enqueue(T item)
    {
        if(queue.IsFull)
        {
            int newCapacity = checked(queue.Capacity * 2);
            CircularQueue<T> expanded = new CircularQueue<T>(newCapacity);
            while(queue.Size > 0) expanded.Enqueue(queue.Dequeue());
            queue = expanded;
        }
        
        queue.Enqueue(item);
    }

    public T Dequeue() => queue.Dequeue();
}
