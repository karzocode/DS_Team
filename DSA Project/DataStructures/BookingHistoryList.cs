using System;
using System.Collections.Generic;

namespace DSA_Project
{
    // Linked List: latest booking added first.
    public class BookingHistoryList
    {
        private readonly LinkedList<Booking> bookings = new LinkedList<Booking>();

        public int Count
        {
            get { return bookings.Count; }
        }

        public LinkedList<Booking> Items
        {
            get { return bookings; }
        }

        public void AddFirst(Booking booking)
        {
            if (booking == null)
                throw new ArgumentNullException("booking");

            bookings.AddFirst(booking);
        }
    }
}
