namespace DSA_Project.Forms
{
    partial class MyBookingForm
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
            this.lblTitle      = new System.Windows.Forms.Label();
            this.lblMovieTitle = new System.Windows.Forms.Label();
            this.lblSeatsLbl   = new System.Windows.Forms.Label();
            this.lblSeats      = new System.Windows.Forms.Label();
            this.lblTotalLbl   = new System.Windows.Forms.Label();
            this.lblTotal      = new System.Windows.Forms.Label();
            this.btnConfirm    = new System.Windows.Forms.Button();
            this.btnCancel     = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.lblTitle.Text      = "Confirm Booking";
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Font      = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.AutoSize  = true;
            this.lblTitle.Location  = new System.Drawing.Point(40, 30);

            this.lblMovieTitle.Text      = "";
            this.lblMovieTitle.ForeColor = System.Drawing.Color.White;
            this.lblMovieTitle.Font      = new System.Drawing.Font("Segoe UI", 12F);
            this.lblMovieTitle.AutoSize  = true;
            this.lblMovieTitle.Location  = new System.Drawing.Point(40, 90);

            this.lblSeatsLbl.Text      = "Seats:";
            this.lblSeatsLbl.ForeColor = System.Drawing.Color.Silver;
            this.lblSeatsLbl.Font      = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSeatsLbl.AutoSize  = true;
            this.lblSeatsLbl.Location  = new System.Drawing.Point(40, 130);

            this.lblSeats.Text      = "";
            this.lblSeats.ForeColor = System.Drawing.Color.White;
            this.lblSeats.Font      = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSeats.AutoSize  = true;
            this.lblSeats.Location  = new System.Drawing.Point(100, 130);

            this.lblTotalLbl.Text      = "Total:";
            this.lblTotalLbl.ForeColor = System.Drawing.Color.Silver;
            this.lblTotalLbl.Font      = new System.Drawing.Font("Segoe UI", 10F);
            this.lblTotalLbl.AutoSize  = true;
            this.lblTotalLbl.Location  = new System.Drawing.Point(40, 165);

            this.lblTotal.Text      = "";
            this.lblTotal.ForeColor = System.Drawing.Color.LimeGreen;
            this.lblTotal.Font      = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotal.AutoSize  = true;
            this.lblTotal.Location  = new System.Drawing.Point(100, 165);

            this.btnConfirm.Text      = "Confirm Booking";
            this.btnConfirm.Font      = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnConfirm.ForeColor = System.Drawing.Color.White;
            this.btnConfirm.BackColor = System.Drawing.Color.FromArgb(0, 170, 100);
            this.btnConfirm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirm.FlatAppearance.BorderSize = 0;
            this.btnConfirm.Size      = new System.Drawing.Size(180, 42);
            this.btnConfirm.Location  = new System.Drawing.Point(40, 230);
            this.btnConfirm.Cursor    = System.Windows.Forms.Cursors.Hand;
            this.btnConfirm.Click    += new System.EventHandler(this.btnConfirm_Click);

            this.btnCancel.Text      = "Cancel";
            this.btnCancel.Font      = new System.Drawing.Font("Segoe UI", 11F);
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.BackColor = System.Drawing.Color.FromArgb(190, 50, 50);
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.FlatAppearance.BorderSize = 0;
            this.btnCancel.Size      = new System.Drawing.Size(120, 42);
            this.btnCancel.Location  = new System.Drawing.Point(235, 230);
            this.btnCancel.Cursor    = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.Click    += new System.EventHandler(this.btnCancel_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor           = System.Drawing.Color.FromArgb(18, 18, 18);
            this.ClientSize          = new System.Drawing.Size(480, 320);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblMovieTitle);
            this.Controls.Add(this.lblSeatsLbl);
            this.Controls.Add(this.lblSeats);
            this.Controls.Add(this.lblTotalLbl);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.btnConfirm);
            this.Controls.Add(this.btnCancel);
            this.FormBorderStyle     = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox         = false;
            this.Name                = "MyBookingForm";
            this.StartPosition       = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text                = "Confirm Your Booking";
            this.Load               += new System.EventHandler(this.MyBookingForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Label  lblTitle;
        private System.Windows.Forms.Label  lblMovieTitle;
        private System.Windows.Forms.Label  lblSeatsLbl;
        private System.Windows.Forms.Label  lblSeats;
        private System.Windows.Forms.Label  lblTotalLbl;
        private System.Windows.Forms.Label  lblTotal;
        private System.Windows.Forms.Button btnConfirm;
        private System.Windows.Forms.Button btnCancel;
    }
}

