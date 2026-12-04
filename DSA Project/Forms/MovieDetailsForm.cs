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
            movie = MovieService.SelectedMovie;
        }

        public MovieDetailsForm(Movie selectedMovie)
        {
            InitializeComponent();
            movie = selectedMovie;
        }

        private void MovieDetailsForm_Load(object sender, EventArgs e)
        {
            if (movie == null)
            {
                label1.Text = "Movie not found";
                lblInfo.Text = string.Empty;
                lblDescription.Text = string.Empty;
                lblShowTime.Text = string.Empty;
                return;
            }

            label1.Text = movie.Title;
            lblInfo.Text =
                movie.Genre + " | " +
                movie.Duration + " min | " +
                movie.Rating.ToString("0.0") + " | " +
                movie.TicketPrice.ToString("C2");
            lblDescription.Text = movie.Description;
            lblShowTime.Text = string.IsNullOrWhiteSpace(movie.Showtimes)
                ? "No showtime available"
                : movie.Showtimes;
        }

        private void picChooseSeats_Click(object sender, EventArgs e)
        {
            if (movie == null)
                return;

            MovieService.SelectedMovie = movie;
            using (SeatSelection seatForm = new SeatSelection(movie))
                seatForm.ShowDialog(this);
        }

        private void picBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
