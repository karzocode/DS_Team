using System;
using System.Windows.Forms;
using DSA_Project.Services;

namespace DSA_Project.Forms
{
    /// <summary>
    /// Administrator dashboard.
    /// Owned by another team member; this skeleton allows the solution to compile.
    /// Exposes the minimum surface needed by Task 03 routing and Task 05 history.
    /// </summary>
    public partial class AdminDashboard : Form
    {
        public AdminDashboard()
        {
            InitializeComponent();
        }

        private void AdminDashboard_Load(object sender, EventArgs e)
        {
            RefreshStats();
        }

        /// <summary>Refreshes booking statistics from BookingService (single source of truth).</summary>
        public void RefreshStats()
        {
            lblBookingCount.Text = $"Total Bookings : {BookingService.GetBookingCount()}";
            lblTicketCount.Text  = $"Total Tickets  : {BookingService.GetTicketCount()}";
        }

        private void btnAllBookings_Click(object sender, EventArgs e)
        {
            BookingHistory historyForm = new BookingHistory(isCustomerView: false);
            historyForm.Show();
            this.Hide();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            AuthenticationService.Logout();
            Login loginForm = new Login();
            loginForm.Show();
            this.Close();
        }
    }
}

