using System;
using System.Collections.Generic;

namespace DSA_Project
{
    public static class SeatArray
    {
        public const int Rows = 5;
        public const int Columns = 8;

        private static readonly Dictionary<string, byte[,]> movieSeats =
            new Dictionary<string, byte[,]>(StringComparer.OrdinalIgnoreCase);

        public static void AddMovie(string movieId, bool seedBookedSeats)
        {
            if (string.IsNullOrWhiteSpace(movieId))
                throw new ArgumentException("Movie id is required.", "movieId");

            if (movieSeats.ContainsKey(movieId))
                return;

            byte[,] seats = new byte[Rows, Columns];
            if (seedBookedSeats)
            {
                seats[0, 2] = 1;
                seats[0, 3] = 1;
                seats[1, 4] = 1;
                seats[2, 1] = 1;
                seats[3, 5] = 1;
            }

            movieSeats.Add(movieId, seats);
        }

        public static void RemoveMovie(string movieId)
        {
            if (movieId != null)
                movieSeats.Remove(movieId);
        }

        public static byte GetStatus(string movieId, int row, int column)
        {
            ValidatePosition(row, column);
            byte[,] seats;
            if (movieId == null || !movieSeats.TryGetValue(movieId, out seats))
                throw new KeyNotFoundException("No seat map exists for the movie.");

            return seats[row, column];
        }

        public static bool IsBooked(string movieId, int row, int column)
        {
            return GetStatus(movieId, row, column) == 1;
        }

        public static bool AreAvailable(string movieId, IEnumerable<Seat> seats)
        {
            byte[,] seatMap;
            if (seats == null || movieId == null || !movieSeats.TryGetValue(movieId, out seatMap))
                return false;

            foreach (Seat seat in seats)
            {
                if (seat == null || seat.Row < 0 || seat.Row >= Rows ||
                    seat.Column < 0 || seat.Column >= Columns ||
                    seatMap[seat.Row, seat.Column] != 0)
                    return false;
            }

            return true;
        }

        public static bool BookSeats(string movieId, IEnumerable<Seat> seats)
        {
            if (seats == null)
                return false;

            List<Seat> selectedSeats = new List<Seat>(seats);
            if (selectedSeats.Count == 0 || !AreAvailable(movieId, selectedSeats))
                return false;

            byte[,] seatMap = movieSeats[movieId];
            foreach (Seat seat in selectedSeats)
                seatMap[seat.Row, seat.Column] = 1;

            return true;
        }

        private static void ValidatePosition(int row, int column)
        {
            if (row < 0 || row >= Rows)
                throw new ArgumentOutOfRangeException("row");
            if (column < 0 || column >= Columns)
                throw new ArgumentOutOfRangeException("column");
        }
    }
}
﻿
