namespace DSA_Project.Forms
{
    partial class Welcome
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
            this.btnGetStarted  = new System.Windows.Forms.Button();
            this.lblWelcome     = new System.Windows.Forms.Label();
            this.lblSubtitle    = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // btnGetStarted
            this.btnGetStarted.Text      = "Get Started";
            this.btnGetStarted.Font      = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnGetStarted.ForeColor = System.Drawing.Color.White;
            this.btnGetStarted.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.btnGetStarted.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGetStarted.FlatAppearance.BorderSize = 0;
            this.btnGetStarted.Size      = new System.Drawing.Size(220, 50);
            this.btnGetStarted.Location  = new System.Drawing.Point(190, 280);
            this.btnGetStarted.Cursor    = System.Windows.Forms.Cursors.Hand;
            this.btnGetStarted.Click      += new System.EventHandler(this.btnGetStarted_Click);
            this.btnGetStarted.MouseEnter += new System.EventHandler(this.btnGetStarted_MouseEnter);
            this.btnGetStarted.MouseLeave += new System.EventHandler(this.btnGetStarted_MouseLeave);

            // lblWelcome
            this.lblWelcome.Text      = "🎬 Cinema Ticket Booking";
            this.lblWelcome.ForeColor = System.Drawing.Color.White;
            this.lblWelcome.Font      = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.AutoSize  = true;
            this.lblWelcome.Location  = new System.Drawing.Point(60, 130);

            // lblSubtitle
            this.lblSubtitle.Text      = "Book your favourite movies with ease";
            this.lblSubtitle.ForeColor = System.Drawing.Color.Silver;
            this.lblSubtitle.Font      = new System.Drawing.Font("Segoe UI", 12F);
            this.lblSubtitle.AutoSize  = true;
            this.lblSubtitle.Location  = new System.Drawing.Point(130, 185);

            // Welcome Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor           = System.Drawing.Color.FromArgb(18, 18, 18);
            this.ClientSize          = new System.Drawing.Size(600, 420);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.lblSubtitle);
            this.Controls.Add(this.btnGetStarted);
            this.FormBorderStyle     = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox         = false;
            this.Name                = "Welcome";
            this.StartPosition       = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text                = "Cinema Booking System";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Button btnGetStarted;
        private System.Windows.Forms.Label  lblWelcome;
        private System.Windows.Forms.Label  lblSubtitle;
    }
}

