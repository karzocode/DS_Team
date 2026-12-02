using System;
using System.Collections.Generic;

namespace DSA_Project
{
    // Queue: FIFO booking requests.
    public class BookingQueue
    {
        private readonly Queue<Booking> requests = new Queue<Booking>();

        public int Count
        {
            get { return requests.Count; }
        }

        public void Enqueue(Booking booking)
        {
            if (booking == null)
                throw new ArgumentNullException("booking");

            requests.Enqueue(booking);
        }

        public Booking Dequeue()
        {
            if (requests.Count == 0)
                throw new InvalidOperationException("No pending booking requests in queue.");

            return requests.Dequeue();
        }
    }
}
