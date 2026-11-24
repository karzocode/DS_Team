using System.Collections.Generic;
using DSA_Project.Models;

namespace DSA_Project.DataStructures
{
    /// <summary>
    /// FIFO queue for processing booking requests.
    ///
    /// Why Queue?
    /// A Queue follows First-In-First-Out (FIFO) ordering: the first booking
    /// request received is the first one processed.  This is fair and mirrors
    /// real-world box-office queueing.  The built-in Queue&lt;T&gt; gives O(1)
    /// Enqueue and Dequeue operations — far more efficient than shifting
    /// elements in a List.
    ///
    /// FIFO in action:
    ///   Enqueue(B1) → Enqueue(B2) → Enqueue(B3)
    ///   Dequeue()  → B1   (oldest first)
    ///   Dequeue()  → B2
    ///   Dequeue()  → B3
    /// </summary>
    public class BookingQueue
    {
        // The underlying FIFO queue of pending booking requests.
        // Named "requests" as required by the task specification.
        private Queue<Booking> requests = new Queue<Booking>();

        /// <summary>Returns the number of pending booking requests in the queue.</summary>
        public int Count => requests.Count;

        /// <summary>
        /// Adds a booking request to the back of the queue.
        /// Time complexity: O(1) amortised.
        /// </summary>
        public void Enqueue(Booking booking)
        {
            if (booking != null)
                requests.Enqueue(booking);
        }

        /// <summary>
        /// Removes and returns the oldest booking request from the front of the queue.
        /// Time complexity: O(1).
        /// Returns null if the queue is empty.
        /// </summary>
        public Booking Dequeue()
        {
            if (requests.Count == 0)
                return null;
            return requests.Dequeue();
        }
    }
}

