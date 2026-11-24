namespace DSA_Project.Forms
{
    partial class AdminDashboard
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
            this.lblTitle        = new System.Windows.Forms.Label();
            this.lblBookingCount = new System.Windows.Forms.Label();
            this.lblTicketCount  = new System.Windows.Forms.Label();
            this.btnAllBookings  = new System.Windows.Forms.Button();
            this.btnLogout       = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.Text      = "🎬 Admin Dashboard";
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Font      = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.AutoSize  = true;
            this.lblTitle.Location  = new System.Drawing.Point(40, 40);

            // lblBookingCount
            this.lblBookingCount.Text      = "Total Bookings : 0";
            this.lblBookingCount.ForeColor = System.Drawing.Color.Silver;
            this.lblBookingCount.Font      = new System.Drawing.Font("Segoe UI", 12F);
            this.lblBookingCount.AutoSize  = true;
            this.lblBookingCount.Location  = new System.Drawing.Point(40, 110);

            // lblTicketCount
            this.lblTicketCount.Text      = "Total Tickets  : 0";
            this.lblTicketCount.ForeColor = System.Drawing.Color.Silver;
            this.lblTicketCount.Font      = new System.Drawing.Font("Segoe UI", 12F);
            this.lblTicketCount.AutoSize  = true;
            this.lblTicketCount.Location  = new System.Drawing.Point(40, 145);

            // btnAllBookings
            this.btnAllBookings.Text      = "View All Bookings";
            this.btnAllBookings.Font      = new System.Drawing.Font("Segoe UI", 11F);
            this.btnAllBookings.ForeColor = System.Drawing.Color.White;
            this.btnAllBookings.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.btnAllBookings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAllBookings.FlatAppearance.BorderSize = 0;
            this.btnAllBookings.Size      = new System.Drawing.Size(200, 42);
            this.btnAllBookings.Location  = new System.Drawing.Point(40, 210);
            this.btnAllBookings.Cursor    = System.Windows.Forms.Cursors.Hand;
            this.btnAllBookings.Click    += new System.EventHandler(this.btnAllBookings_Click);

            // btnLogout
            this.btnLogout.Text      = "Logout";
            this.btnLogout.Font      = new System.Drawing.Font("Segoe UI", 11F);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(190, 50, 50);
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.Size      = new System.Drawing.Size(120, 42);
            this.btnLogout.Location  = new System.Drawing.Point(40, 275);
            this.btnLogout.Cursor    = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.Click    += new System.EventHandler(this.btnLogout_Click);

            // AdminDashboard Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor           = System.Drawing.Color.FromArgb(18, 18, 18);
            this.ClientSize          = new System.Drawing.Size(900, 620);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblBookingCount);
            this.Controls.Add(this.lblTicketCount);
            this.Controls.Add(this.btnAllBookings);
            this.Controls.Add(this.btnLogout);
            this.Name                = "AdminDashboard";
            this.StartPosition       = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text                = "Admin Dashboard";
            this.Load               += new System.EventHandler(this.AdminDashboard_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Label  lblTitle;
        private System.Windows.Forms.Label  lblBookingCount;
        private System.Windows.Forms.Label  lblTicketCount;
        private System.Windows.Forms.Button btnAllBookings;
        private System.Windows.Forms.Button btnLogout;
    }
}

