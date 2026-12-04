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
        public string ShowTime { get; set; }
        public decimal Price { get; set; }
        public Showtime Showtime { get; set; }

    }
}
