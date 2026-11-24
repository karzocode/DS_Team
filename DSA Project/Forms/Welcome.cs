using System;
using System.Windows.Forms;

namespace DSA_Project.Forms
{
    /// <summary>
    /// Welcome screen — the application entry point.
    /// Owned by another team member; this is a skeleton stub so the solution compiles.
    /// Do NOT modify the business logic of this file.
    /// </summary>
    public partial class Welcome : Form
    {
        public Welcome()
        {
            InitializeComponent();
        }

        private void btnGetStarted_Click(object sender, EventArgs e)
        {
            Login loginForm = new Login();
            loginForm.Show();
            this.Hide();
        }

        private void btnGetStarted_MouseEnter(object sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                btn.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            }
        }

        private void btnGetStarted_MouseLeave(object sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                btn.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            }
        }
    }
}

