interface IQueue<T>
{
    int Size {get;}
    bool IsEmpty => Size == 0;
    bool IsFull => false;
    void Enqueue(T item);
    T Dequeue();
}
