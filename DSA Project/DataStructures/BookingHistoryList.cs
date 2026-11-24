using System.Collections.Generic;
using DSA_Project.Models;

namespace DSA_Project.DataStructures
{
    /// <summary>
    /// A doubly-linked list that stores confirmed bookings in newest-first order.
    ///
    /// Why LinkedList?
    /// AddFirst() on a LinkedList is O(1) — it simply updates the head pointer
    /// without shifting any existing elements.  This is ideal for a history list
    /// where we always want the most recent booking at the top.
    ///
    /// Newest-first ordering:
    ///   AddFirst(B1) → [B1]
    ///   AddFirst(B2) → [B2, B1]
    ///   AddFirst(B3) → [B3, B2, B1]   ← B3 is displayed first
    /// </summary>
    public class BookingHistoryList
    {
        // The underlying doubly-linked list of confirmed bookings.
        // Named "bookings" as required by the task specification.
        private LinkedList<Booking> bookings = new LinkedList<Booking>();

        /// <summary>Returns the total number of confirmed bookings stored.</summary>
        public int Count => bookings.Count;

        /// <summary>
        /// Provides read-only access to the booking collection for enumeration.
        /// Bookings are ordered newest-first because each new booking is inserted
        /// at the head of the list using AddFirst().
        /// </summary>
        public IEnumerable<Booking> Items => bookings;

        /// <summary>
        /// Inserts a confirmed booking at the beginning of the linked list so that
        /// the most recently confirmed booking always appears first.
        /// Time complexity: O(1).
        /// </summary>
        public void AddFirst(Booking booking)
        {
            if (booking != null)
                bookings.AddFirst(booking);
        }
    }
}

