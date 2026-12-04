namespace DSA_Project
{
    public class Movie
    {
        public string Id { get; set; }
        public string Title { get; set; }
        public string Genre { get; set; }
        public int Duration { get; set; }
        public double Rating { get; set; }
        public string Description { get; set; }
        public string Showtimes { get; set; }
        public decimal TicketPrice { get; set; }
        public Showtime Showtime { get; set; }

        public string ShowTime
        {
            get { return Showtimes; }
            set { Showtimes = value; }
        }

        public decimal Price
        {
            get { return TicketPrice; }
            set { TicketPrice = value; }
        }
    }
}
