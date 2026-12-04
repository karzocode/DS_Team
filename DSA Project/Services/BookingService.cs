using System;
using System.Collections.Generic;

namespace DSA_Project
{
    public static class BookingService
    {
        private static readonly BookingQueue requests = new BookingQueue();
        private static readonly BookingHistoryList history = new BookingHistoryList();
        private static int nextBookingNumber = 2001;

        public static Booking Confirm(Movie movie, string seatNames, int seatCount)
        {
            if (movie == null)
                throw new ArgumentNullException("movie");

            if (seatCount <= 0)
                throw new ArgumentException("Seat count must be greater than zero.", "seatCount");

            if (string.IsNullOrWhiteSpace(seatNames))
                throw new ArgumentException("At least one seat must be selected.", "seatNames");

            string[] requestedSeats = seatNames.Split(',');
            if (requestedSeats.Length != seatCount)
                throw new ArgumentException("Seat count must match the selected seats.", "seatCount");

            if (!SeatService.AreSeatsAvailable(movie, seatNames))
                throw new InvalidOperationException("One or more selected seats are no longer available.");

            string customerName = AuthenticationService.CurrentCustomer != null &&
                                !string.IsNullOrWhiteSpace(AuthenticationService.CurrentCustomer.FullName)
                ? AuthenticationService.CurrentCustomer.FullName
                : "Guest";

            Booking request = new Booking
            {
                Id = "B" + nextBookingNumber,
                Customer = customerName,
                Movie = movie,
                Seats = seatNames.Trim(),
                SeatCount = seatCount,
                TotalPrice = movie.TicketPrice * seatCount,
                BookingDate = DateTime.Now
            };

            // Process through FIFO queue before finalizing seats and history.
            requests.Enqueue(request);
            Booking confirmedBooking = requests.Dequeue();

            if (!SeatService.BookSeats(movie, confirmedBooking.Seats))
                throw new InvalidOperationException("One or more selected seats are no longer available.");

            nextBookingNumber++;
            history.AddFirst(confirmedBooking);

            return confirmedBooking;
        }

        public static List<Booking> GetHistory()
        {
            return new List<Booking>(history.Items);
        }

        public static int GetBookingCount()
        {
            return history.Count;
        }

        public static int GetTicketCount()
        {
            int total = 0;
            foreach (Booking booking in history.Items)
            {
                total += booking.SeatCount;
            }
            return total;
        }
    }
}
