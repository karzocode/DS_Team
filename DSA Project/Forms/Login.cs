using System;
using System.Drawing;
using System.Windows.Forms;
using DSA_Project.Models;
using DSA_Project.Services;

namespace DSA_Project.Forms
{
    /// <summary>
    /// Login form — entry point after the Welcome screen.
    /// Authenticates the user and routes them to the correct dashboard.
    ///
    /// Navigation contract:
    ///   Welcome → Login → AdminDashboard  (if IsAdmin == true)
    ///                  → Home            (if IsAdmin == false)
    ///
    /// This form never stores the current user itself; it always reads from
    /// and writes to AuthenticationService.CurrentCustomer (single source of truth).
    /// </summary>
    public partial class Login : Form
    {
        // ── Hover effect constants (identical to the Welcome screen) ─────────
        // These values must match the Welcome form's hover animation exactly.
        private static readonly Color HOVER_BACK_COLOR   = Color.FromArgb(0, 120, 215);   // Windows accent blue
        private static readonly Color NORMAL_BACK_COLOR  = Color.FromArgb(30, 30, 30);    // Dark background
        private static readonly Color HOVER_FORE_COLOR   = Color.White;
        private static readonly Color NORMAL_FORE_COLOR  = Color.White;

        public Login()
        {
            InitializeComponent();
        }

        // ════════════════════════════════════════════════════════════════════
        //  BUTTON EVENTS
        // ════════════════════════════════════════════════════════════════════

        /// <summary>
        /// Handles the Login button click.
        ///
        /// Steps:
        ///   1. Read username and password from the text boxes.
        ///   2. Call AuthenticationService.Authenticate.
        ///   3. On failure: show error message and keep the form open.
        ///   4. On success: set CurrentCustomer, then open the correct dashboard.
        ///   5. Hide this form after navigating.
        /// </summary>
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            // Guard: reject obviously empty input early with a friendly message.
            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show(
                    "Please enter your username.",
                    "Login Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show(
                    "Please enter your password.",
                    "Login Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            // Delegate authentication to the service — no business logic in the form.
            Customer account = AuthenticationService.Authenticate(username, password);

            if (account == null)
            {
                // Authentication failed: show error, keep Login open.
                MessageBox.Show(
                    "Invalid username or password. Please try again.",
                    "Login Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            // Authentication succeeded — set the single source of truth.
            AuthenticationService.CurrentCustomer = account;

            if (account.IsAdmin)
            {
                // Administrator → AdminDashboard
                AdminDashboard adminForm = new AdminDashboard();
                adminForm.Show();
            }
            else
            {
                // Customer → Home
                Home homeForm = new Home();
                homeForm.Show();
            }

            // Hide (not close) this form so it can be shown again on logout.
            this.Hide();
        }

        // ════════════════════════════════════════════════════════════════════
        //  HOVER EFFECTS (picture box — same values as Welcome screen)
        // ════════════════════════════════════════════════════════════════════

        private void pictureBox1_MouseEnter(object sender, EventArgs e)
        {
            if (sender is PictureBox pb)
            {
                pb.BackColor = HOVER_BACK_COLOR;
                pb.Cursor    = Cursors.Hand;
            }
        }

        private void pictureBox1_MouseLeave(object sender, EventArgs e)
        {
            if (sender is PictureBox pb)
            {
                pb.BackColor = NORMAL_BACK_COLOR;
                pb.Cursor    = Cursors.Default;
            }
        }

        // ════════════════════════════════════════════════════════════════════
        //  ENTER KEY SUPPORT
        // ════════════════════════════════════════════════════════════════════

        /// <summary>Pressing Enter in any text box triggers the login button.</summary>
        private void txtUsername_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnLogin_Click(sender, e);
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
                btnLogin_Click(sender, e);
        }
    }
}

