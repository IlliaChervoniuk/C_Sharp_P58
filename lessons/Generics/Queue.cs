using System;
using System.Collections.Generic;
using System.Text;

namespace C_Sharp_P58.Generics
{
    internal class Queue<T>
    {
        private List<T> queue = [];

        public void Enqueue(T element){queue.Add(element);}
        public T? Dequeue()
        {
            if (Count == 0) throw new InvalidOperationException("Dequeuing empty queue");
            T first = queue.First();
            queue.Remove(first);
            return first;
        }
        public int Count { get => queue.Count; }
        
        public T Peek() => queue.Last();

    }
}

