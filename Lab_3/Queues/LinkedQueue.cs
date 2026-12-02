class LinkedQueue<T> : IQueue<T>
{
    private Node? head;
    private Node? tail;

    public int Size {get; private set;}

    public void Enqueue(T item)
    {
        Node node = new Node(item);

        if(tail is null) head = node;
        else tail.Next = node;

        tail = node;
        Size ++;
    }

    public T Dequeue()
    {
        Node node = head ?? throw new InvalidOperationException("The queue is empty.");
        head = node.Next;
        
        if(head is null) tail = null;

        Size --;
        return node.Item;
    }

    private class Node(T item)
    {
        public T Item {get;} = item;
        public Node? Next {get; set;}
    }
}
