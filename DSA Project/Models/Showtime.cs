using System;

namespace DSA_Project.Models
{
    /// <summary>
    /// Represents a showtime for a specific movie.
    /// </summary>
    public class Showtime
    {
        public int Id { get; set; }
        public Movie Movie { get; set; }
        public string Time { get; set; }
        public DateTime Date { get; set; }

        public Showtime(int id, Movie movie, string time, DateTime date)
        {
            Id = id;
            Movie = movie;
            Time = time;
            Date = date;
        }
    }
}

