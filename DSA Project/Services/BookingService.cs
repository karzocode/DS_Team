using System;
using System.Collections.Generic;
using System.Linq;
using DSA_Project.DataStructures;
using DSA_Project.Models;

namespace DSA_Project.Services
{
    /// <summary>
    /// Static service that manages the complete booking lifecycle.
    ///
    /// Data structures used:
    ///   • BookingQueue  — FIFO queue for pending booking requests
    ///   • BookingHistoryList — LinkedList for confirmed bookings (newest first)
    ///
    /// Why these structures?
    ///   Queue ensures fairness: requests are processed in arrival order (FIFO).
    ///   LinkedList.AddFirst gives O(1) insertion of new bookings at the head,
    ///   so the most recent booking is always displayed first without sorting.
    ///
    /// Booking statistics:
    ///   GetBookingCount() returns history.Count — the total confirmed bookings.
    ///   GetTicketCount()  sums SeatCount across all confirmed bookings; this
    ///   reflects the actual number of physical tickets issued.
    /// </summary>
    public static class BookingService
    {
        // FIFO queue for pending booking requests (not yet confirmed).
        private static BookingQueue requests = new BookingQueue();

        // LinkedList of confirmed bookings, newest first.
        private static BookingHistoryList history = new BookingHistoryList();

        // Sequential booking number; first booking is B2001.
        private static int nextBookingNumber = 2001;

        /// <summary>
        /// Validates inputs, processes a booking request through the FIFO queue,
        /// confirms seats, and adds the booking to history.
        ///
        /// Booking lifecycle:
        ///   1. Validate movie and seat inputs.
        ///   2. Check seat availability via SeatService.
        ///   3. Build the pending booking request.
        ///   4. Enqueue the request (FIFO — demonstrates Queue data structure).
        ///   5. Dequeue the request (FIFO — oldest request is processed first).
        ///   6. Re-validate availability (guards against concurrent changes).
        ///   7. Book seats via SeatService.BookSeats (single source of truth).
        ///   8. Insert into history via history.AddFirst (newest first).
        ///   9. Return the confirmed booking.
        ///
        /// Time complexity breakdown:
        ///   Input validation   — O(n) where n = number of seat names
        ///   Availability check — O(n) via SeatService
        ///   Enqueue / Dequeue  — O(1) each
        ///   AddFirst           — O(1)
        ///   Total              — O(n)
        /// </summary>
        /// <param name="movie">The movie to book.</param>
        /// <param name="seatNames">Collection of seat name strings, e.g. ["A1","A2"].</param>
        /// <param name="seatCount">Number of seats selected.</param>
        /// <returns>The confirmed Booking object.</returns>
        /// <exception cref="ArgumentException">Thrown for invalid input parameters.</exception>
        /// <exception cref="InvalidOperationException">Thrown when selected seats are unavailable.</exception>
        public static Booking Confirm(Movie movie, IEnumerable<string> seatNames, int seatCount)
        {
            // ── Step 1: Validate inputs ──────────────────────────────────────────
            if (movie == null)
                throw new ArgumentException("No movie selected. Please select a valid movie.");

            // Verify the movie still exists in MovieService (not deleted by an admin).
            if (MovieService.GetMovieById(movie.Id) == null)
                throw new ArgumentException($"The movie \"{movie.Title}\" is no longer available.");

            if (seatCount <= 0)
                throw new ArgumentException("Seat count must be greater than zero.");

            if (seatNames == null)
                throw new ArgumentException("No seats selected. Please select at least one seat.");

            // Materialise the enumerable once for reuse.
            List<string> seatList = new List<string>(seatNames);

            if (seatList.Count == 0)
                throw new ArgumentException("No seats selected. Please select at least one seat.");

            // ── Step 2: Check seat availability before creating the request ──────
            if (!SeatService.AreSeatsAvailable(seatList))
                throw new InvalidOperationException(
                    "One or more of the selected seats are already booked. " +
                    "Please choose different seats.");

            // ── Step 3: Determine the customer name ──────────────────────────────
            // Use the authenticated customer's full name, or fall back to "Guest".
            string customerName = (AuthenticationService.CurrentCustomer != null)
                ? AuthenticationService.CurrentCustomer.FullName
                : "Guest";

            // ── Step 4: Create the pending booking request ───────────────────────
            string bookingId       = $"B{nextBookingNumber}";
            decimal totalPrice     = movie.Price * seatCount;
            string seatsDisplay    = string.Join(", ", seatList);

            // "request" is the pending, unconfirmed booking that enters the queue.
            Booking request = new Booking(
                id:          bookingId,
                customer:    customerName,
                movie:       movie,
                seats:       seatsDisplay,
                seatCount:   seatCount,
                totalPrice:  totalPrice,
                bookingDate: DateTime.Now);

            // ── Step 5: Enqueue — FIFO queue receives the request ────────────────
            // Demonstrates Queue data structure: request is added to the back.
            requests.Enqueue(request);

            // ── Step 6: Dequeue — FIFO processes the oldest request first ────────
            // In a real multi-user system this loop would process all queued items;
            // here we process one request per call to demonstrate FIFO behaviour.
            Booking confirmedBooking = requests.Dequeue();

            // ── Step 7: Re-validate availability (guard against race conditions) ─
            if (!SeatService.AreSeatsAvailable(seatList))
                throw new InvalidOperationException(
                    "The selected seats were taken by another booking just before confirmation. " +
                    "Please choose different seats.");

            // ── Step 8: Book seats through SeatService (single source of truth) ──
            SeatService.BookSeats(seatList);

            // ── Step 9: Insert confirmed booking at head of LinkedList ────────────
            // AddFirst keeps newest booking at the front: O(1) insertion.
            history.AddFirst(confirmedBooking);

            // Advance the sequential booking ID counter.
            nextBookingNumber++;

            return confirmedBooking;
        }

        /// <summary>
        /// Returns all confirmed bookings in newest-first order.
        /// Delegates to the BookingHistoryList (LinkedList).
        /// </summary>
        public static IEnumerable<Booking> GetHistory()
        {
            return history.Items;
        }

        /// <summary>
        /// Returns the total number of confirmed bookings.
        /// Time complexity: O(1) — directly reads LinkedList.Count.
        /// </summary>
        public static int GetBookingCount()
        {
            return history.Count;
        }

        /// <summary>
        /// Returns the total number of tickets issued across all confirmed bookings.
        /// Each booking may cover multiple seats, so we sum SeatCount.
        ///
        /// Example:
        ///   Booking 1: 2 seats
        ///   Booking 2: 3 seats
        ///   Booking 3: 1 seat
        ///   Total tickets = 6
        ///
        /// Time complexity: O(n) where n = number of confirmed bookings.
        /// </summary>
        public static int GetTicketCount()
        {
            int total = 0;
            foreach (var booking in history.Items)
                total += booking.SeatCount;
            return total;
        }
    }
}

