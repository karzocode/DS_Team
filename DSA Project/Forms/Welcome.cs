using System;
using System.Drawing;
using System.Windows.Forms;

namespace DSA_Project
{
    public partial class Welcome : Form
    {
        private Size originalSize;
        private Point originalLocation;

        public Welcome()
        {
            InitializeComponent();
        }

        private void Welcome_Load(object sender, EventArgs e)
        {
            originalSize = pictureBox1.Size;
            originalLocation = pictureBox1.Location;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Login loginForm = new Login();
            loginForm.Show();
            this.Hide();
        }

        private void pictureBox1_MouseEnter(object sender, EventArgs e)
        {
            pictureBox1.Size = new Size(originalSize.Width + 6, originalSize.Height + 4);
            pictureBox1.Location = new Point(originalLocation.X - 3, originalLocation.Y - 2);
        }

        private void pictureBox1_MouseLeave(object sender, EventArgs e)
        {
            pictureBox1.Size = originalSize;
            pictureBox1.Location = originalLocation;
        }
    }
}
