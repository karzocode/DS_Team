using System;
using System.Drawing;
using System.Windows.Forms;

namespace DSA_Project
{
    public partial class AdminDashboard : Form
    {
        public AdminDashboard()
        {
            InitializeComponent();
        }

        private void AdminDashboard_Load(object sender, EventArgs e)
        {
            SetupRecentBookingsGrid();
            RefreshDashboard();
        }

        private void OverViewPic_Click(object sender, EventArgs e)
        {
            RefreshDashboard();
        }

        private void MovieManagePic_Click(object sender, EventArgs e)
        {
            using (AdminMovieManagement form = new AdminMovieManagement())
                form.ShowDialog(this);
            RefreshDashboard();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            using (BookingHistory form = new BookingHistory())
                form.ShowDialog(this);
            RefreshDashboard();
        }

        private void LogoutPic_Click(object sender, EventArgs e)
        {
            AuthenticationService.CurrentCustomer = null;
            Login.ShowLogin();
            Close();
        }

        private void RefreshDashboard()
        {
            System.Collections.Generic.List<Movie> movies = MovieService.GetAllMovies();
            lblMoviesCount.Text = movies.Count.ToString();
            lblBookingsCount.Text = BookingService.GetBookingCount().ToString();
            lblTicketsSold.Text = BookingService.GetTicketCount().ToString();

            int availableSeats = 0;
            foreach (Movie movie in movies)
                availableSeats += SeatService.GetAvailableSeatCount(movie);
            lblAvailableCount.Text = availableSeats.ToString();

            dgvRecentBookings.Rows.Clear();
            foreach (Booking booking in BookingService.GetHistory())
            {
                int row = dgvRecentBookings.Rows.Add(
                    booking.Id,
                    booking.Customer,
                    booking.Movie != null ? booking.Movie.Title : string.Empty,
                    booking.Seats,
                    booking.TotalPrice.ToString("C2"));
                if (row >= 9)
                    break;
            }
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
            dgvRecentBookings.Columns.Add("BookingID", "Booking ID");
            dgvRecentBookings.Columns.Add("Customer", "Customer");
            dgvRecentBookings.Columns.Add("Movie", "Movie");
            dgvRecentBookings.Columns.Add("Seats", "Seats");
            dgvRecentBookings.Columns.Add("Total", "Total");
        }
    }
}
