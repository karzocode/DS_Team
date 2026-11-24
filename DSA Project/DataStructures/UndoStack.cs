using System.Collections.Generic;
using DSA_Project.Models;

namespace DSA_Project.DataStructures
{
    /// <summary>
    /// Stack-based undo mechanism for cancelled or reversed bookings.
    /// Uses LIFO (Last-In-First-Out) ordering so the most recent action
    /// is undone first.
    /// </summary>
    public class UndoStack
    {
        private Stack<Booking> stack = new Stack<Booking>();

        public int Count => stack.Count;

        public void Push(Booking booking)
        {
            if (booking != null)
                stack.Push(booking);
        }

        public Booking Pop()
        {
            if (stack.Count == 0) return null;
            return stack.Pop();
        }

        public Booking Peek()
        {
            if (stack.Count == 0) return null;
            return stack.Peek();
        }
    }
}

