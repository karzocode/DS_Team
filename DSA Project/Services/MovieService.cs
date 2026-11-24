using System.Collections.Generic;
using System.Linq;
using DSA_Project.DataStructures;
using DSA_Project.Models;

namespace DSA_Project.Services
{
    /// <summary>
    /// Static service that manages the movie catalogue.
    /// Uses MovieDictionary for O(1) ID lookup and MovieBST for sorted listing.
    /// </summary>
    public static class MovieService
    {
        private static MovieDictionary movieDict = new MovieDictionary();
        private static MovieBST movieBST = new MovieBST();

        static MovieService()
        {
            // Seed demonstration movies.
            AddMovie(new Movie(1, "Dune: Part Two",    "Sci-Fi",  "Epic sci-fi adventure.", 150m, "07:00 PM", 166));
            AddMovie(new Movie(2, "Oppenheimer",       "Drama",   "The story of J. Robert Oppenheimer.", 150m, "04:00 PM", 180));
            AddMovie(new Movie(3, "The Dark Knight",   "Action",  "Batman faces the Joker.", 100m, "09:00 PM", 152));
            AddMovie(new Movie(4, "Interstellar",      "Sci-Fi",  "A team of explorers travel beyond the galaxy.", 120m, "06:30 PM", 169));
            AddMovie(new Movie(5, "Avengers: Endgame", "Action",  "The Avengers assemble one final time.", 130m, "08:00 PM", 181));
        }

        private static void AddMovie(Movie movie)
        {
            movieDict.Add(movie);
            movieBST.Insert(movie);
        }

        /// <summary>Returns all movies in the catalogue.</summary>
        public static IEnumerable<Movie> GetAllMovies()
        {
            return movieDict.GetAll();
        }

        /// <summary>Returns movies sorted alphabetically by title.</summary>
        public static List<Movie> GetSortedMovies()
        {
            return movieBST.GetSorted();
        }

        /// <summary>Finds a movie by its ID; returns null if not found.</summary>
        public static Movie GetMovieById(int id)
        {
            Movie movie;
            movieDict.TryGetValue(id, out movie);
            return movie;
        }

        /// <summary>Returns movies whose titles contain the search query (case-insensitive).</summary>
        public static List<Movie> SearchMovies(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return movieBST.GetSorted();
            return movieBST.Search(query);
        }
    }
}

