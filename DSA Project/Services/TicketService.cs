using System;
using System.Text;

namespace DSA_Project
{
    public static class TicketService
    {
        public static string CreateTicketText(Booking booking)
        {
            if (booking == null)
                throw new ArgumentNullException("booking");

            string movieTitle = booking.Movie != null ? booking.Movie.Title : "N/A";
            string showTime = booking.Movie != null && !string.IsNullOrWhiteSpace(booking.Movie.Showtimes)
                ? booking.Movie.Showtimes
                : "N/A";

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("========================================");
            sb.AppendLine("           ELECTRONIC TICKET            ");
            sb.AppendLine("========================================");
            sb.AppendLine("Booking ID : " + booking.Id);
            sb.AppendLine("Customer   : " + booking.Customer);
            sb.AppendLine("Movie      : " + movieTitle);
            sb.AppendLine("Show Time  : " + showTime);
            sb.AppendLine("Seats      : " + booking.Seats);
            sb.AppendLine("Tickets    : " + booking.SeatCount);
            sb.AppendLine("Total      : " + booking.TotalPrice.ToString("C2"));
            sb.AppendLine("Date       : " + booking.BookingDate.ToString("g"));
            sb.AppendLine("========================================");
            return sb.ToString();
        }
    }
}
