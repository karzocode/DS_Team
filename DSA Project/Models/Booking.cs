using System;

namespace DSA_Project
{
    public class Booking
    {
        public string Id { get; set; }
        public string Customer { get; set; }
        public Movie Movie { get; set; }
        public string Seats { get; set; }
        public int SeatCount { get; set; }
        public decimal TotalPrice { get; set; }
        public DateTime BookingDate { get; set; }
    }
}
