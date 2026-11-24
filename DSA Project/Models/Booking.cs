using System;
using System.Collections.Generic;

namespace DSA_Project.Models
{
    /// <summary>
    /// Represents a confirmed cinema ticket booking.
    /// </summary>
    public class Booking
    {
        /// <summary>Sequential booking identifier, e.g. "B2001".</summary>
        public string Id { get; set; }

        /// <summary>Full name of the customer who made the booking.</summary>
        public string Customer { get; set; }

        /// <summary>The movie that was booked.</summary>
        public Movie Movie { get; set; }

        /// <summary>Comma-separated seat names, e.g. "A1, A2".</summary>
        public string Seats { get; set; }

        /// <summary>Number of seats booked.</summary>
        public int SeatCount { get; set; }

        /// <summary>Total price = Movie.Price * SeatCount.</summary>
        public decimal TotalPrice { get; set; }

        /// <summary>Date and time the booking was confirmed.</summary>
        public DateTime BookingDate { get; set; }

        public Booking(string id, string customer, Movie movie, string seats,
                       int seatCount, decimal totalPrice, DateTime bookingDate)
        {
            Id = id;
            Customer = customer;
            Movie = movie;
            Seats = seats;
            SeatCount = seatCount;
            TotalPrice = totalPrice;
            BookingDate = bookingDate;
        }
    }
}

