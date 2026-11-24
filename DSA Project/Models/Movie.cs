using System;

namespace DSA_Project.Models
{
    /// <summary>
    /// Represents a movie available for booking in the cinema.
    /// </summary>
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Genre { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string ShowTime { get; set; }
        public int DurationMinutes { get; set; }
        public string ImagePath { get; set; }

        public Movie(int id, string title, string genre, string description, decimal price, string showTime, int durationMinutes = 120, string imagePath = "")
        {
            Id = id;
            Title = title;
            Genre = genre;
            Description = description;
            Price = price;
            ShowTime = showTime;
            DurationMinutes = durationMinutes;
            ImagePath = imagePath;
        }
    }
}

