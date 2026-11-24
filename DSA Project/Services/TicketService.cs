using System;
using System.Text;
using DSA_Project.Models;

namespace DSA_Project.Services
{
    /// <summary>
    /// Static service responsible for generating electronic ticket text.
    ///
    /// Ticket formatting lives exclusively here — it must NOT be duplicated
    /// inside any form (MyBookingForm, BookingHistory, etc.).
    ///
    /// All values are read from the Booking model; no hard-coded display values.
    /// </summary>
    public static class TicketService
    {
        /// <summary>
        /// Generates a formatted electronic ticket string from a confirmed Booking.
        ///
        /// Output format:
        /// ================================
        ///        CINEMA E-TICKET
        /// ================================
        ///
        /// Booking ID : B2001
        /// Customer   : Ahmed Ali
        /// Movie      : Dune: Part Two
        /// Show Time  : 07:00 PM
        /// Seats      : A1, A2
        /// Total      : 300 EGP
        ///
        /// ================================
        ///
        /// Time complexity: O(1) — fixed number of string operations regardless of input.
        /// </summary>
        /// <param name="booking">The confirmed booking to generate a ticket for.</param>
        /// <returns>A formatted ticket string, or an error message if input is invalid.</returns>
        public static string CreateTicketText(Booking booking)
        {
            // Guard: return a clear message rather than crashing on null input.
            if (booking == null)
                return "Error: No booking data available to generate a ticket.";

            if (booking.Movie == null)
                return "Error: Booking is missing movie information.";

            // Build the ticket using StringBuilder for efficient string concatenation.
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("================================");
            sb.AppendLine("       CINEMA E-TICKET");
            sb.AppendLine("================================");
            sb.AppendLine();
            sb.AppendLine($"Booking ID : {booking.Id ?? "N/A"}");
            sb.AppendLine($"Customer   : {booking.Customer ?? "Guest"}");
            sb.AppendLine($"Movie      : {booking.Movie.Title ?? "N/A"}");
            sb.AppendLine($"Show Time  : {booking.Movie.ShowTime ?? "N/A"}");
            sb.AppendLine($"Seats      : {booking.Seats ?? "N/A"}");
            sb.AppendLine($"Total      : {booking.TotalPrice} EGP");
            sb.AppendLine();
            sb.AppendLine("================================");
            sb.AppendLine($"Booked on  : {booking.BookingDate:dd/MM/yyyy hh:mm tt}");
            sb.AppendLine("================================");
            sb.AppendLine();
            sb.AppendLine("  Thank you for choosing our cinema!");
            sb.AppendLine("  Please present this ticket at the entrance.");

            return sb.ToString();
        }
    }
}

