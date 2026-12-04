using System;
using System.Drawing;
using System.Windows.Forms;

namespace DSA_Project
{
    public partial class Home : Form
    {
        private readonly Panel[] moviePanels;

        public Home()
        {
            InitializeComponent();
            moviePanels = new[] { panel1, panel2, panel3 };
            foreach (Panel panel in moviePanels)
            {
                panel.Cursor = Cursors.Hand;
                panel.Click += MoviePanel_Click;
            }
        }

        private void Home_Load(object sender, EventArgs e)
        {
            SetupRecentBookingsGrid();
            LoadDiscoverMovies();
            LoadRecentBookings();
        }

        private void picDiscover_Click(object sender, EventArgs e)
        {
            LoadDiscoverMovies();
            LoadRecentBookings();
        }

        private void picSearchMovies_Click(object sender, EventArgs e)
        {
            using (SearchMovieForm form = new SearchMovieForm())
                form.ShowDialog(this);
        }

        private void picMyBookings_Click(object sender, EventArgs e)
        {
            using (BookingHistory form = new BookingHistory(true))
                form.ShowDialog(this);
        }

        private void picLogout_Click(object sender, EventArgs e)
        {
            AuthenticationService.CurrentCustomer = null;
            Login.ShowLogin();
            Close();
        }

        private void SetupRecentBookingsGrid()
        {
            dgvRecentBookings.AllowUserToAddRows = false;
            dgvRecentBookings.AllowUserToDeleteRows = false;
            dgvRecentBookings.ReadOnly = true;
            dgvRecentBookings.RowHeadersVisible = false;
            dgvRecentBookings.MultiSelect = false;
            dgvRecentBookings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecentBookings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecentBookings.BackgroundColor = Color.FromArgb(40, 30, 38);
            dgvRecentBookings.BorderStyle = BorderStyle.None;
            dgvRecentBookings.EnableHeadersVisualStyles = false;
            dgvRecentBookings.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(108, 64, 70);
            dgvRecentBookings.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvRecentBookings.DefaultCellStyle.BackColor = Color.FromArgb(40, 30, 38);
            dgvRecentBookings.DefaultCellStyle.ForeColor = Color.White;
            dgvRecentBookings.DefaultCellStyle.SelectionBackColor = Color.FromArgb(108, 64, 70);
            dgvRecentBookings.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvRecentBookings.Columns.Clear();
            dgvRecentBookings.Columns.Add("Movie", "Movie");
            dgvRecentBookings.Columns.Add("Seats", "Seats");
            dgvRecentBookings.Columns.Add("BookingDate", "Booked");
        }

        private void LoadDiscoverMovies()
        {
            System.Collections.Generic.List<Movie> movies = MovieService.GetAllMovies();
            for (int i = 0; i < moviePanels.Length; i++)
                moviePanels[i].Tag = i < movies.Count ? movies[i] : null;
        }

        private void MoviePanel_Click(object sender, EventArgs e)
        {
            Panel panel = sender as Panel;
            Movie movie = panel != null ? panel.Tag as Movie : null;
            if (movie == null)
                return;

            using (MovieDetailsForm details = new MovieDetailsForm(movie))
                details.ShowDialog(this);
        }

        private void LoadRecentBookings()
        {
            dgvRecentBookings.Rows.Clear();
            Customer customer = AuthenticationService.CurrentCustomer;
            if (customer == null)
                return;

            foreach (Booking booking in BookingService.GetHistory())
            {
                if (!string.Equals(booking.Customer, customer.FullName, StringComparison.OrdinalIgnoreCase))
                    continue;

                dgvRecentBookings.Rows.Add(
                    booking.Movie != null ? booking.Movie.Title : string.Empty,
                    booking.Seats,
                    booking.BookingDate.ToString("g"));
            }
        }
    }
}
