namespace DSA_Project.Forms
{
    partial class Login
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
            this.panelMain       = new System.Windows.Forms.Panel();
            this.panelCard       = new System.Windows.Forms.Panel();
            this.lblTitle        = new System.Windows.Forms.Label();
            this.lblSubtitle     = new System.Windows.Forms.Label();
            this.lblUsername     = new System.Windows.Forms.Label();
            this.txtUsername     = new System.Windows.Forms.TextBox();
            this.lblPassword     = new System.Windows.Forms.Label();
            this.txtPassword     = new System.Windows.Forms.TextBox();
            this.btnLogin        = new System.Windows.Forms.Button();
            this.pictureBox1     = new System.Windows.Forms.PictureBox();
            this.lblBack         = new System.Windows.Forms.Label();

            this.panelMain.SuspendLayout();
            this.panelCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();

            // ── panelMain ───────────────────────────────────────────────────
            this.panelMain.BackColor  = System.Drawing.Color.FromArgb(18, 18, 18);
            this.panelMain.Dock       = System.Windows.Forms.DockStyle.Fill;
            this.panelMain.Controls.Add(this.panelCard);
            this.panelMain.Controls.Add(this.pictureBox1);
            this.panelMain.Controls.Add(this.lblBack);

            // ── panelCard ───────────────────────────────────────────────────
            this.panelCard.BackColor  = System.Drawing.Color.FromArgb(30, 30, 30);
            this.panelCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCard.Size       = new System.Drawing.Size(420, 460);
            this.panelCard.Location   = new System.Drawing.Point(130, 90);
            this.panelCard.Controls.Add(this.lblTitle);
            this.panelCard.Controls.Add(this.lblSubtitle);
            this.panelCard.Controls.Add(this.lblUsername);
            this.panelCard.Controls.Add(this.txtUsername);
            this.panelCard.Controls.Add(this.lblPassword);
            this.panelCard.Controls.Add(this.txtPassword);
            this.panelCard.Controls.Add(this.btnLogin);

            // ── lblTitle ────────────────────────────────────────────────────
            this.lblTitle.Text      = "🎬 Cinema Login";
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Font      = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.AutoSize  = true;
            this.lblTitle.Location  = new System.Drawing.Point(85, 40);

            // ── lblSubtitle ─────────────────────────────────────────────────
            this.lblSubtitle.Text      = "Sign in to your account";
            this.lblSubtitle.ForeColor = System.Drawing.Color.Silver;
            this.lblSubtitle.Font      = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSubtitle.AutoSize  = true;
            this.lblSubtitle.Location  = new System.Drawing.Point(130, 90);

            // ── lblUsername ─────────────────────────────────────────────────
            this.lblUsername.Text      = "Username";
            this.lblUsername.ForeColor = System.Drawing.Color.Silver;
            this.lblUsername.Font      = new System.Drawing.Font("Segoe UI", 10F);
            this.lblUsername.AutoSize  = true;
            this.lblUsername.Location  = new System.Drawing.Point(40, 140);

            // ── txtUsername ─────────────────────────────────────────────────
            this.txtUsername.Name       = "txtUsername";
            this.txtUsername.Font       = new System.Drawing.Font("Segoe UI", 11F);
            this.txtUsername.BackColor  = System.Drawing.Color.FromArgb(45, 45, 45);
            this.txtUsername.ForeColor  = System.Drawing.Color.White;
            this.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUsername.Size       = new System.Drawing.Size(340, 30);
            this.txtUsername.Location   = new System.Drawing.Point(40, 165);
            this.txtUsername.KeyDown   += new System.Windows.Forms.KeyEventHandler(this.txtUsername_KeyDown);

            // ── lblPassword ─────────────────────────────────────────────────
            this.lblPassword.Text      = "Password";
            this.lblPassword.ForeColor = System.Drawing.Color.Silver;
            this.lblPassword.Font      = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPassword.AutoSize  = true;
            this.lblPassword.Location  = new System.Drawing.Point(40, 215);

            // ── txtPassword ─────────────────────────────────────────────────
            this.txtPassword.Name         = "txtPassword";
            this.txtPassword.Font         = new System.Drawing.Font("Segoe UI", 11F);
            this.txtPassword.BackColor    = System.Drawing.Color.FromArgb(45, 45, 45);
            this.txtPassword.ForeColor    = System.Drawing.Color.White;
            this.txtPassword.BorderStyle  = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPassword.Size         = new System.Drawing.Size(340, 30);
            this.txtPassword.Location     = new System.Drawing.Point(40, 240);
            this.txtPassword.PasswordChar = '●';   // Mask the password input
            this.txtPassword.KeyDown     += new System.Windows.Forms.KeyEventHandler(this.txtPassword_KeyDown);

            // ── btnLogin ────────────────────────────────────────────────────
            this.btnLogin.Name      = "btnLogin";
            this.btnLogin.Text      = "Sign In";
            this.btnLogin.Font      = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(0, 120, 215);
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.Size      = new System.Drawing.Size(340, 45);
            this.btnLogin.Location  = new System.Drawing.Point(40, 310);
            this.btnLogin.Cursor    = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.Click    += new System.EventHandler(this.btnLogin_Click);

            // ── pictureBox1 (back button icon) ──────────────────────────────
            this.pictureBox1.Name      = "pictureBox1";
            this.pictureBox1.Size      = new System.Drawing.Size(40, 40);
            this.pictureBox1.Location  = new System.Drawing.Point(20, 20);
            this.pictureBox1.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.pictureBox1.Cursor    = System.Windows.Forms.Cursors.Hand;
            this.pictureBox1.SizeMode  = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pictureBox1.MouseEnter += new System.EventHandler(this.pictureBox1_MouseEnter);
            this.pictureBox1.MouseLeave += new System.EventHandler(this.pictureBox1_MouseLeave);

            // ── lblBack ─────────────────────────────────────────────────────
            this.lblBack.Text      = "←";
            this.lblBack.ForeColor = System.Drawing.Color.White;
            this.lblBack.Font      = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBack.AutoSize  = true;
            this.lblBack.Location  = new System.Drawing.Point(27, 25);
            this.lblBack.Cursor    = System.Windows.Forms.Cursors.Hand;

            // ── Login Form ──────────────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor           = System.Drawing.Color.FromArgb(18, 18, 18);
            this.ClientSize          = new System.Drawing.Size(680, 640);
            this.Controls.Add(this.panelMain);
            this.FormBorderStyle     = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox         = false;
            this.Name                = "Login";
            this.StartPosition       = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text                = "Cinema Booking — Login";

            this.panelMain.ResumeLayout(false);
            this.panelCard.ResumeLayout(false);
            this.panelCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        // ── Control declarations ─────────────────────────────────────────────
        private System.Windows.Forms.Panel      panelMain;
        private System.Windows.Forms.Panel      panelCard;
        private System.Windows.Forms.Label      lblTitle;
        private System.Windows.Forms.Label      lblSubtitle;
        private System.Windows.Forms.Label      lblUsername;
        private System.Windows.Forms.TextBox    txtUsername;
        private System.Windows.Forms.Label      lblPassword;
        private System.Windows.Forms.TextBox    txtPassword;
        private System.Windows.Forms.Button     btnLogin;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label      lblBack;
    }
}

