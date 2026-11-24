using System;
using System.Collections.Generic;
using System.Linq;
using DSA_Project.DataStructures;
using DSA_Project.Models;

namespace DSA_Project.Services
{
    /// <summary>
    /// Static service that manages cinema seat availability.
    /// SeatService is the single source of truth for seat state.
    /// Uses a SeatArray for O(1) access by row and column.
    /// </summary>
    public static class SeatService
    {
        // 5 rows (A-E) × 10 columns (1-10)
        private const int ROWS = 5;
        private const int COLS = 10;

        private static SeatArray seatArray = new SeatArray(ROWS, COLS);

        // Map seat name → Seat object for quick name-based access.
        private static Dictionary<string, Seat> seatMap = new Dictionary<string, Seat>();

        static SeatService()
        {
            char[] rowLabels = { 'A', 'B', 'C', 'D', 'E' };
            for (int r = 0; r < ROWS; r++)
            {
                for (int c = 0; c < COLS; c++)
                {
                    string name = $"{rowLabels[r]}{c + 1}";
                    var seat = new Seat(name, r, c);
                    seatArray.SetSeat(r, c, seat);
                    seatMap[name] = seat;
                }
            }
        }

        /// <summary>Returns all seats in the cinema.</summary>
        public static IEnumerable<Seat> GetAllSeats()
        {
            return seatArray.GetAll();
        }

        /// <summary>Returns a seat by name, or null if not found.</summary>
        public static Seat GetSeatByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return null;
            Seat seat;
            seatMap.TryGetValue(name.Trim().ToUpper(), out seat);
            return seat;
        }

        /// <summary>
        /// Returns true only if every specified seat name exists and is not already booked.
        /// </summary>
        public static bool AreSeatsAvailable(IEnumerable<string> seatNames)
        {
            if (seatNames == null) return false;
            foreach (var name in seatNames)
            {
                Seat seat = GetSeatByName(name);
                if (seat == null || seat.IsBooked)
                    return false;
            }
            return true;
        }

        /// <summary>
        /// Marks each specified seat as booked.
        /// Must only be called after AreSeatsAvailable returns true.
        /// </summary>
        public static void BookSeats(IEnumerable<string> seatNames)
        {
            foreach (var name in seatNames)
            {
                Seat seat = GetSeatByName(name);
                if (seat != null)
                    seat.IsBooked = true;
            }
        }

        /// <summary>
        /// Releases booked seats (used for undo / cancellation scenarios).
        /// </summary>
        public static void ReleaseSeats(IEnumerable<string> seatNames)
        {
            foreach (var name in seatNames)
            {
                Seat seat = GetSeatByName(name);
                if (seat != null)
                    seat.IsBooked = false;
            }
        }
    }
}

