using System;
using System.Drawing;
using System.Windows.Forms;

namespace DSA_Project
{
    public partial class Login : Form
    {
        private Size loginButtonOriginalSize;
        private Point loginButtonOriginalLocation;

        public Login()
        {
            InitializeComponent();
        }

        public static void ShowLogin()
        {
            foreach (Form form in Application.OpenForms)
            {
                Login login = form as Login;
                if (login != null)
                {
                    login.Show();
                    login.Activate();
                    return;
                }
            }

            new Login().Show();
        }

        private void Login_Load(object sender, EventArgs e)
        {
            loginButtonOriginalSize = pictureBox1.Size;
            loginButtonOriginalLocation = pictureBox1.Location;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            Customer account = AuthenticationService.Authenticate(txtUsername.Text, txtPassword.Text);
            if (account == null)
            {
                MessageBox.Show(
                    "Invalid username or password.",
                    "Login Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            AuthenticationService.CurrentCustomer = account;

            Form nextForm = account.IsAdmin ? (Form)new AdminDashboard() : new Home();
            nextForm.Show();
            this.Hide();
        }

        private void pictureBox1_MouseEnter(object sender, EventArgs e)
        {
            pictureBox1.Size = new Size(loginButtonOriginalSize.Width + 10, loginButtonOriginalSize.Height + 6);
            pictureBox1.Location = new Point(loginButtonOriginalLocation.X - 5, loginButtonOriginalLocation.Y - 3);
        }

        private void pictureBox1_MouseLeave(object sender, EventArgs e)
        {
            pictureBox1.Size = loginButtonOriginalSize;
            pictureBox1.Location = loginButtonOriginalLocation;
        }
    }
}
