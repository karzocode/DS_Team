using System;

namespace DSA_Project.Models
{
    /// <summary>
    /// Represents a seat in the cinema.
    /// </summary>
    public class Seat
    {
        public string Name { get; set; }       // e.g. "A1", "B3"
        public bool IsBooked { get; set; }
        public int Row { get; set; }
        public int Column { get; set; }

        public Seat(string name, int row, int column)
        {
            Name = name;
            Row = row;
            Column = column;
            IsBooked = false;
        }
    }
}

