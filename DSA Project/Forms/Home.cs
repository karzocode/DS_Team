using System;
using System.Windows.Forms;
using DSA_Project.Services;

namespace DSA_Project.Forms
{
    /// <summary>
    /// Customer home screen.
    /// Owned by another team member; this skeleton allows the solution to compile
    /// and provides the minimum navigation surface needed by Task 03 and Task 05.
    /// </summary>
    public partial class Home : Form
    {
        public Home()
        {
            InitializeComponent();
        }

        private void Home_Load(object sender, EventArgs e)
        {
            // Display the authenticated customer's name.
            if (AuthenticationService.CurrentCustomer != null)
                lblWelcome.Text = $"Welcome, {AuthenticationService.CurrentCustomer.FullName}!";
        }

        private void btnMyBookings_Click(object sender, EventArgs e)
        {
            BookingHistory historyForm = new BookingHistory(isCustomerView: true);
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

