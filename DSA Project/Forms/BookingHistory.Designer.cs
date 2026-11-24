namespace DSA_Project.Forms
{
    partial class BookingHistory
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support — do not modify the contents
        /// of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelTop     = new System.Windows.Forms.Panel();
            this.picBack      = new System.Windows.Forms.PictureBox();
            this.lblBack      = new System.Windows.Forms.Label();
            this.lblTitle     = new System.Windows.Forms.Label();
            this.panelSearch  = new System.Windows.Forms.Panel();
            this.txtSearch    = new System.Windows.Forms.TextBox();
            this.picSearch    = new System.Windows.Forms.PictureBox();
            this.dgvHistory   = new System.Windows.Forms.DataGridView();

            // DataGridView columns (exact identifiers required by the task sheet)
            this.colBookingID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCustomer  = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMovie     = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSeats     = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colShowTime  = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotal     = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this.panelTop.SuspendLayout();
            this.panelSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBack)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSearch)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).BeginInit();
            this.SuspendLayout();

            // ── panelTop ────────────────────────────────────────────────────
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.panelTop.Dock      = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Height    = 65;
            this.panelTop.Controls.Add(this.picBack);
            this.panelTop.Controls.Add(this.lblBack);
            this.panelTop.Controls.Add(this.lblTitle);

            // ── picBack ─────────────────────────────────────────────────────
            this.picBack.Name      = "picBack";
            this.picBack.Size      = new System.Drawing.Size(40, 40);
            this.picBack.Location  = new System.Drawing.Point(12, 12);
            this.picBack.BackColor = System.Drawing.Color.Transparent;
            this.picBack.Cursor    = System.Windows.Forms.Cursors.Hand;
            this.picBack.SizeMode  = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.picBack.Click    += new System.EventHandler(this.picBack_Click);

            // ── lblBack (arrow text drawn on picBack area) ───────────────────
            this.lblBack.Text      = "←";
            this.lblBack.ForeColor = System.Drawing.Color.White;
            this.lblBack.Font      = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblBack.AutoSize  = true;
            this.lblBack.Location  = new System.Drawing.Point(16, 14);
            this.lblBack.BackColor = System.Drawing.Color.Transparent;
            this.lblBack.Cursor    = System.Windows.Forms.Cursors.Hand;
            this.lblBack.Click    += new System.EventHandler(this.picBack_Click);

            // ── lblTitle ────────────────────────────────────────────────────
            this.lblTitle.Text      = "🎬  Booking History";
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Font      = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.AutoSize  = true;
            this.lblTitle.Location  = new System.Drawing.Point(65, 17);
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;

            // ── panelSearch ─────────────────────────────────────────────────
            this.panelSearch.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.panelSearch.Dock      = System.Windows.Forms.DockStyle.Top;
            this.panelSearch.Height    = 55;
            this.panelSearch.Top       = 65;
            this.panelSearch.Controls.Add(this.txtSearch);
            this.panelSearch.Controls.Add(this.picSearch);

            // ── txtSearch ───────────────────────────────────────────────────
            this.txtSearch.Name         = "txtSearch";
            this.txtSearch.Font         = new System.Drawing.Font("Segoe UI", 11F);
            this.txtSearch.BackColor    = System.Drawing.Color.FromArgb(45, 45, 45);
            this.txtSearch.ForeColor    = System.Drawing.Color.White;
            this.txtSearch.BorderStyle  = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearch.Size         = new System.Drawing.Size(530, 30);
            this.txtSearch.Location     = new System.Drawing.Point(12, 12);
            this.txtSearch.TextChanged  += new System.EventHandler(this.txtSearch_TextChanged);

            // ── picSearch ───────────────────────────────────────────────────
            this.picSearch.Name      = "picSearch";
            this.picSearch.Size      = new System.Drawing.Size(30, 30);
            this.picSearch.Location  = new System.Drawing.Point(548, 12);
            this.picSearch.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.picSearch.Cursor    = System.Windows.Forms.Cursors.Hand;
            this.picSearch.SizeMode  = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.picSearch.Click    += new System.EventHandler(this.picSearch_Click);

            // ── dgvHistory ──────────────────────────────────────────────────
            this.dgvHistory.Name     = "dgvHistory";
            this.dgvHistory.Dock     = System.Windows.Forms.DockStyle.Fill;
            this.dgvHistory.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[]
            {
                this.colBookingID,
                this.colCustomer,
                this.colMovie,
                this.colSeats,
                this.colShowTime,
                this.colTotal
            });
            this.dgvHistory.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHistory_CellDoubleClick);

            // ── Columns (exact Name identifiers from the task sheet) ─────────
            // BookingID
            this.colBookingID.Name        = "BookingID";
            this.colBookingID.HeaderText  = "Booking ID";
            this.colBookingID.Width       = 90;
            this.colBookingID.ReadOnly    = true;

            // Customer
            this.colCustomer.Name        = "Customer";
            this.colCustomer.HeaderText  = "Customer";
            this.colCustomer.Width       = 130;
            this.colCustomer.ReadOnly    = true;

            // Movie
            this.colMovie.Name        = "Movie";
            this.colMovie.HeaderText  = "Movie";
            this.colMovie.Width       = 180;
            this.colMovie.ReadOnly    = true;

            // Seats
            this.colSeats.Name        = "Seats";
            this.colSeats.HeaderText  = "Seats";
            this.colSeats.Width       = 120;
            this.colSeats.ReadOnly    = true;

            // ShowTime
            this.colShowTime.Name        = "ShowTime";
            this.colShowTime.HeaderText  = "Show Time";
            this.colShowTime.Width       = 110;
            this.colShowTime.ReadOnly    = true;

            // Total
            this.colTotal.Name        = "Total";
            this.colTotal.HeaderText  = "Total";
            this.colTotal.Width       = 100;
            this.colTotal.ReadOnly    = true;

            // ── BookingHistory Form ──────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor           = System.Drawing.Color.FromArgb(18, 18, 18);
            this.ClientSize          = new System.Drawing.Size(900, 620);
            this.Controls.Add(this.dgvHistory);
            this.Controls.Add(this.panelSearch);
            this.Controls.Add(this.panelTop);
            this.FormBorderStyle     = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MinimumSize         = new System.Drawing.Size(700, 500);
            this.Name                = "BookingHistory";
            this.StartPosition       = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text                = "Booking History";
            this.Load               += new System.EventHandler(this.BookingHistory_Load);

            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelSearch.ResumeLayout(false);
            this.panelSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBack)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picSearch)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistory)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        // ── Control declarations ─────────────────────────────────────────────
        private System.Windows.Forms.Panel                        panelTop;
        private System.Windows.Forms.PictureBox                   picBack;
        private System.Windows.Forms.Label                        lblBack;
        private System.Windows.Forms.Label                        lblTitle;
        private System.Windows.Forms.Panel                        panelSearch;
        private System.Windows.Forms.TextBox                      txtSearch;
        private System.Windows.Forms.PictureBox                   picSearch;
        private System.Windows.Forms.DataGridView                 dgvHistory;
        private System.Windows.Forms.DataGridViewTextBoxColumn    colBookingID;
        private System.Windows.Forms.DataGridViewTextBoxColumn    colCustomer;
        private System.Windows.Forms.DataGridViewTextBoxColumn    colMovie;
        private System.Windows.Forms.DataGridViewTextBoxColumn    colSeats;
        private System.Windows.Forms.DataGridViewTextBoxColumn    colShowTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn    colTotal;
    }
}

