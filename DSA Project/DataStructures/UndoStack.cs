using System.Collections.Generic;

namespace DSA_Project
{
    // Stack: LIFO undo for seat selection.
    public class UndoStack<T>
    {
        private readonly Stack<T> items = new Stack<T>();

        public int Count
        {
            get { return items.Count; }
        }

        public void Push(T item)
        {
            items.Push(item);
        }

        public T Pop()
        {
            return items.Pop();
        }

        public void Clear()
        {
            items.Clear();
        }
    }
}
