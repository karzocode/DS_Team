using System;
using System.Windows.Forms;

namespace DSA_Project
{
    public partial class MyBookingForm : Form
    {
        private readonly Movie movie;
        private readonly string seats;

        public MyBookingForm()
            : this(MovieService.SelectedMovie, string.Empty)
        {
        }

        public MyBookingForm(Movie movie, string seats)
        {
            InitializeComponent();
            this.movie = movie;
            this.seats = seats ?? string.Empty;
        }

        private void MyBookingForm_Load(object sender, EventArgs e)
        {
            lblMovieName.Text = movie != null ? movie.Title : "No movie selected";
            lblShowTime.Text = movie != null && !string.IsNullOrWhiteSpace(movie.Showtimes)
                ? movie.Showtimes
                : "No showtime available";
            lblSeats.Text = seats;

            int seatCount = CountSeats(seats);
            lblTicketsCount.Text = seatCount.ToString();
            lblTotalPrice.Text = movie != null
                ? (movie.TicketPrice * seatCount).ToString("C2")
                : 0m.ToString("C2");
            picConfirmBooking.Enabled = movie != null && seatCount > 0;
        }

        private void picConfirm_Click(object sender, EventArgs e)
        {
            int seatCount = CountSeats(seats);
            if (movie == null || seatCount == 0)
            {
                MessageBox.Show(
                    this,
                    "Select a movie and at least one seat before confirming.",
                    "Booking",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Booking booking = BookingService.Confirm(movie, seats, seatCount);
                MessageBox.Show(
                    this,
                    TicketService.CreateTicketText(booking),
                    "Electronic Ticket",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(this, ex.Message, "Invalid booking", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(this, ex.Message, "Booking failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void picBackToSeats_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void picBack_Click(object sender, EventArgs e)
        {
            Close();
        }

        private static int CountSeats(string seatNames)
        {
            if (string.IsNullOrWhiteSpace(seatNames))
                return 0;

            int count = 0;
            foreach (string seat in seatNames.Split(','))
            {
                if (!string.IsNullOrWhiteSpace(seat))
                    count++;
            }

            return count;
        }
    }
}
