namespace DSA_Project.Forms
{
    partial class Home
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.lblWelcome      = new System.Windows.Forms.Label();
            this.btnMyBookings   = new System.Windows.Forms.Button();
            this.btnLogout       = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // lblWelcome
            this.lblWelcome.Text      = "Welcome!";
            this.lblWelcome.ForeColor = System.Drawing.Color.White;
            this.lblWelcome.Font      = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.AutoSize  = true;
            this.lblWelcome.Location  = new System.Drawing.Point(40, 50);

            // btnMyBookings
            this.btnMyBookings.Text      = "My Bookings";
            this.btnMyBookings.Font      = new System.Drawing.Font("Segoe UI", 11F);
            this.btnMyBookings.ForeColor = System.Drawing.Color.White;
            this.btnMyBookings.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.btnMyBookings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMyBookings.FlatAppearance.BorderSize = 0;
            this.btnMyBookings.Size      = new System.Drawing.Size(180, 42);
            this.btnMyBookings.Location  = new System.Drawing.Point(40, 150);
            this.btnMyBookings.Cursor    = System.Windows.Forms.Cursors.Hand;
            this.btnMyBookings.Click    += new System.EventHandler(this.btnMyBookings_Click);

            // btnLogout
            this.btnLogout.Text      = "Logout";
            this.btnLogout.Font      = new System.Drawing.Font("Segoe UI", 11F);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(190, 50, 50);
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.Size      = new System.Drawing.Size(120, 42);
            this.btnLogout.Location  = new System.Drawing.Point(40, 215);
            this.btnLogout.Cursor    = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.Click    += new System.EventHandler(this.btnLogout_Click);

            // Home Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor           = System.Drawing.Color.FromArgb(18, 18, 18);
            this.ClientSize          = new System.Drawing.Size(900, 620);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.btnMyBookings);
            this.Controls.Add(this.btnLogout);
            this.Name                = "Home";
            this.StartPosition       = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text                = "Cinema Home";
            this.Load               += new System.EventHandler(this.Home_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Label  lblWelcome;
        private System.Windows.Forms.Button btnMyBookings;
        private System.Windows.Forms.Button btnLogout;
    }
}

