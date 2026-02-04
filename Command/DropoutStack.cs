using System.Collections.Generic;

namespace Patterns.Command
{
    /// <summary>
    /// Stack with maximum capacity - oldest items are dropped when full.
    /// Useful for command history to prevent unbounded memory growth.
    /// </summary>
    public class DropoutStack<T>
    {
        private readonly LinkedList<T> items = new LinkedList<T>();
        private readonly int capacity;

        public int Count => items.Count;

        public DropoutStack(int capacity)
        {
            this.capacity = capacity;
        }

        public void Push(T item)
        {
            items.AddLast(item);

            // Remove oldest item if over capacity
            if (items.Count > capacity)
                items.RemoveFirst();
        }

        public T Pop()
        {
            if (items.Count == 0)
                return default;

            var item = items.Last.Value;
            items.RemoveLast();
            return item;
        }

        public T Peek()
        {
            return items.Count == 0 ? default : items.Last.Value;
        }

        public void Clear()
        {
            items.Clear();
        }
    }
}
