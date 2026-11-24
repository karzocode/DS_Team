using System.Collections.Generic;
using DSA_Project.Models;

namespace DSA_Project.DataStructures
{
    /// <summary>
    /// A dictionary-based collection that maps movie IDs to Movie objects.
    /// 
    /// Why Dictionary?
    /// Dictionary provides O(1) average-time lookup by key (movie ID),
    /// which is far more efficient than searching a List in O(n) time.
    /// </summary>
    public class MovieDictionary
    {
        // The underlying dictionary mapping movie ID → Movie object.
        private Dictionary<int, Movie> movies = new Dictionary<int, Movie>();

        public int Count => movies.Count;

        public void Add(Movie movie)
        {
            if (movie != null)
                movies[movie.Id] = movie;
        }

        public bool TryGetValue(int id, out Movie movie)
        {
            return movies.TryGetValue(id, out movie);
        }

        public bool Remove(int id)
        {
            return movies.Remove(id);
        }

        public IEnumerable<Movie> GetAll()
        {
            return movies.Values;
        }
    }
}

