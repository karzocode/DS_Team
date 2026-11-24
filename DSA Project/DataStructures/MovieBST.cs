using System.Collections.Generic;
using DSA_Project.Models;

namespace DSA_Project.DataStructures
{
    /// <summary>
    /// A Binary Search Tree node for Movie objects, ordered by movie title alphabetically.
    /// Used to support sorted movie listings and efficient search by title.
    /// </summary>
    public class MovieBSTNode
    {
        public Movie Movie { get; set; }
        public MovieBSTNode Left { get; set; }
        public MovieBSTNode Right { get; set; }

        public MovieBSTNode(Movie movie)
        {
            Movie = movie;
        }
    }

    /// <summary>
    /// Binary Search Tree for movies, ordered alphabetically by title.
    /// BST provides O(log n) average-case search, insert, and delete.
    /// </summary>
    public class MovieBST
    {
        private MovieBSTNode root;

        public void Insert(Movie movie)
        {
            root = InsertRec(root, movie);
        }

        private MovieBSTNode InsertRec(MovieBSTNode node, Movie movie)
        {
            if (node == null) return new MovieBSTNode(movie);
            int cmp = string.Compare(movie.Title, node.Movie.Title, System.StringComparison.OrdinalIgnoreCase);
            if (cmp < 0) node.Left = InsertRec(node.Left, movie);
            else if (cmp > 0) node.Right = InsertRec(node.Right, movie);
            return node;
        }

        /// <summary>Returns all movies in sorted order (in-order traversal).</summary>
        public List<Movie> GetSorted()
        {
            var result = new List<Movie>();
            InOrder(root, result);
            return result;
        }

        private void InOrder(MovieBSTNode node, List<Movie> result)
        {
            if (node == null) return;
            InOrder(node.Left, result);
            result.Add(node.Movie);
            InOrder(node.Right, result);
        }

        /// <summary>Search by title prefix (case-insensitive).</summary>
        public List<Movie> Search(string query)
        {
            var result = new List<Movie>();
            SearchRec(root, query.ToLower(), result);
            return result;
        }

        private void SearchRec(MovieBSTNode node, string query, List<Movie> result)
        {
            if (node == null) return;
            if (node.Movie.Title.ToLower().Contains(query))
                result.Add(node.Movie);
            SearchRec(node.Left, query, result);
            SearchRec(node.Right, query, result);
        }
    }
}

