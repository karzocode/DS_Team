using System;
using System.Collections.Generic;
using System.Windows.Forms;
using DSA_Project.Models;
using DSA_Project.Services;

namespace DSA_Project.Forms
{
    /// <summary>
    /// Booking confirmation form — shown after seat selection.
    /// Owned by another team member; this skeleton allows the solution to compile.
    /// Calls BookingService.Confirm and TicketService.CreateTicketText.
    /// </summary>
    public partial class MyBookingForm : Form
    {
        private Movie _movie;
        private List<string> _selectedSeats;
        private int _seatCount;

        public MyBookingForm(Movie movie, List<string> selectedSeats, int seatCount)
        {
            InitializeComponent();
            _movie         = movie;
            _selectedSeats = selectedSeats;
            _seatCount     = seatCount;
        }

        private void MyBookingForm_Load(object sender, EventArgs e)
        {
            if (_movie == null) return;
            lblMovieTitle.Text  = _movie.Title;
            lblSeats.Text       = string.Join(", ", _selectedSeats);
            lblTotal.Text       = $"{_movie.Price * _seatCount} EGP";
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            try
            {
                Booking booking = BookingService.Confirm(_movie, _selectedSeats, _seatCount);
                string ticket   = TicketService.CreateTicketText(booking);

                MessageBox.Show(ticket, "Booking Confirmed — " + booking.Id,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Booking Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

