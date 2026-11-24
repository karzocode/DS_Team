using System.Collections.Generic;
using DSA_Project.Models;

namespace DSA_Project.DataStructures
{
    /// <summary>
    /// Fixed-size 2D array that represents the cinema seating grid.
    /// Provides O(1) access to any seat by its row and column index.
    /// </summary>
    public class SeatArray
    {
        private Seat[,] seats;
        public int Rows { get; }
        public int Columns { get; }

        public SeatArray(int rows, int columns)
        {
            Rows = rows;
            Columns = columns;
            seats = new Seat[rows, columns];
        }

        public Seat GetSeat(int row, int col)
        {
            if (row < 0 || row >= Rows || col < 0 || col >= Columns)
                return null;
            return seats[row, col];
        }

        public void SetSeat(int row, int col, Seat seat)
        {
            if (row >= 0 && row < Rows && col >= 0 && col < Columns)
                seats[row, col] = seat;
        }

        public IEnumerable<Seat> GetAll()
        {
            for (int r = 0; r < Rows; r++)
                for (int c = 0; c < Columns; c++)
                    if (seats[r, c] != null)
                        yield return seats[r, c];
        }
    }
}

