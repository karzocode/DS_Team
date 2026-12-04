using System;
using System.Drawing;
using System.Windows.Forms;

namespace DSA_Project
{
    public partial class MovieDetailsForm : Form
    {
        private Movie movie;

        public MovieDetailsForm()
        {
            InitializeComponent();
        }

        // Constuctor that receives the selected movie
        public MovieDetailsForm(Movie selectedMovie)
        {
            InitializeComponent();
            movie = selectedMovie;
        }
        private void MovieDetailsForm_Load(object sender, EventArgs e)
        {
            if (movie == null)
            {
                movieTitle.Text = "Movie not found";
                movieInfo.Text = "";
                movieDescription.Text = "";
                movieShowTime.Text = "";
                return;
            }

            movieTitle.Text = movie.Title;

            movieInfo.Text =
                movie.Genre + " | " +
                movie.Duration + " | " +
                movie.Rating + " | " +
                movie.Price;

            movieDescription.Text = movie.Description;

            movieShowTime.Text = movie.Showtime != null
                ? movie.Showtime.DisplayText
                : "No showtime available";
        }

        private void picChooseSeats_Click(object sender, EventArgs e)
        {
             if (movie == null)
                return;

            MovieService.SelectedMovie = movie;

            SeatSelection seatForm = new SeatSelection();
            seatForm.Show();

            this.Hide();
        }

        private void picBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
