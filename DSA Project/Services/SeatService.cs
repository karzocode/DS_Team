using System;
using System.Collections.Generic;

namespace DSA_Project
{
    public static class SeatService
    {
        public static void AddMovie(Movie movie)
        {
            if (movie == null)
                throw new ArgumentNullException("movie");

            SeatArray.AddMovie(
                movie.Id,
                string.Equals(movie.Title, "Interstellar", StringComparison.OrdinalIgnoreCase));
        }

        public static void RemoveMovie(Movie movie)
        {
            if (movie != null)
                SeatArray.RemoveMovie(movie.Id);
        }

        public static byte GetStatus(Movie movie, int row, int column)
        {
            if (movie == null)
                throw new ArgumentNullException("movie");

            return SeatArray.GetStatus(movie.Id, row, column);
        }

        public static int GetAvailableSeatCount(Movie movie)
        {
            if (movie == null)
                throw new ArgumentNullException("movie");

            int available = 0;
            for (int row = 0; row < SeatArray.Rows; row++)
            {
                for (int column = 0; column < SeatArray.Columns; column++)
                {
                    if (!SeatArray.IsBooked(movie.Id, row, column))
                        available++;
                }
            }

            return available;
        }

        public static bool AreSeatsAvailable(Movie movie, string seatNames)
        {
            if (movie == null || string.IsNullOrWhiteSpace(movie.Id))
                return false;

            List<Seat> seats;
            return TryParseSeats(seatNames, out seats) &&
                   SeatArray.AreAvailable(movie.Id, seats);
        }

        public static bool BookSeats(Movie movie, string seatNames)
        {
            if (movie == null || string.IsNullOrWhiteSpace(movie.Id))
                return false;

            List<Seat> seats;
            return TryParseSeats(seatNames, out seats) &&
                   SeatArray.BookSeats(movie.Id, seats);
        }

        private static bool TryParseSeats(string seatNames, out List<Seat> seats)
        {
            seats = new List<Seat>();
            if (string.IsNullOrWhiteSpace(seatNames))
                return false;

            HashSet<string> uniqueNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string[] names = seatNames.Split(',');
            foreach (string value in names)
            {
                string name = value.Trim().ToUpperInvariant();
                int row;
                int column;
                if (!uniqueNames.Add(name) || !TryGetPosition(name, out row, out column))
                    return false;

                seats.Add(new Seat(name, row, column));
            }

            return seats.Count > 0;
        }

        private static bool TryGetPosition(string seatName, out int row, out int column)
        {
            row = -1;
            column = -1;
            if (string.IsNullOrWhiteSpace(seatName))
                return false;

            string name = seatName.Trim().ToUpperInvariant();
            if (name.Length < 2 || name[0] < 'A' || name[0] >= 'A' + SeatArray.Rows)
                return false;

            int seatNumber;
            if (!int.TryParse(name.Substring(1), out seatNumber) ||
                seatNumber < 1 || seatNumber > SeatArray.Columns)
                return false;

            row = name[0] - 'A';
            column = seatNumber - 1;
            return true;
        }
    }
}
