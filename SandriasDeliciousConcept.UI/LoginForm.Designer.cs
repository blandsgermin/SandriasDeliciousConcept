#nullable disable
namespace SandriasDeliciousConcept.UI
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlCard = new Panel();
            pnlBrandBadge = new Panel();
            lblBrandInitials = new Label();
            lblTitle = new Label();
            lblSubtitle = new Label();
            lblUsername = new Label();
            pnlUsernameBox = new Panel();
            txtUsername = new TextBox();
            lblPassword = new Label();
            pnlPasswordBox = new Panel();
            txtPassword = new TextBox();
            lblError = new Label();
            btnLogin = new Button();
            btnExit = new Button();
            pnlCard.SuspendLayout();
            pnlBrandBadge.SuspendLayout();
            pnlUsernameBox.SuspendLayout();
            pnlPasswordBox.SuspendLayout();
            SuspendLayout();
            // 
            // pnlCard
            // 
            pnlCard.BackColor = Color.White;
            pnlCard.BorderStyle = BorderStyle.FixedSingle;
            pnlCard.Controls.Add(pnlBrandBadge);
            pnlCard.Controls.Add(lblTitle);
            pnlCard.Controls.Add(lblSubtitle);
            pnlCard.Controls.Add(lblUsername);
            pnlCard.Controls.Add(pnlUsernameBox);
            pnlCard.Controls.Add(lblPassword);
            pnlCard.Controls.Add(pnlPasswordBox);
            pnlCard.Controls.Add(lblError);
            pnlCard.Controls.Add(btnLogin);
            pnlCard.Controls.Add(btnExit);
            pnlCard.Location = new Point(27, 32);
            pnlCard.Margin = new Padding(3, 4, 3, 4);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(448, 549);
            pnlCard.TabIndex = 0;
            // 
            // pnlBrandBadge
            // 
            pnlBrandBadge.BackColor = Color.FromArgb(17, 24, 39);
            pnlBrandBadge.Controls.Add(lblBrandInitials);
            pnlBrandBadge.Location = new Point(37, 37);
            pnlBrandBadge.Margin = new Padding(3, 4, 3, 4);
            pnlBrandBadge.Name = "pnlBrandBadge";
            pnlBrandBadge.Size = new Size(46, 53);
            pnlBrandBadge.TabIndex = 0;
            // 
            // lblBrandInitials
            // 
            lblBrandInitials.Dock = DockStyle.Fill;
            lblBrandInitials.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblBrandInitials.ForeColor = Color.White;
            lblBrandInitials.Location = new Point(0, 0);
            lblBrandInitials.Name = "lblBrandInitials";
            lblBrandInitials.Size = new Size(46, 53);
            lblBrandInitials.TabIndex = 0;
            lblBrandInitials.Text = "SC";
            lblBrandInitials.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(17, 24, 39);
            lblTitle.Location = new Point(34, 109);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(269, 35);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Sandria's Commissary";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblSubtitle.Location = new Point(35, 149);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(279, 21);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "Sign in to manage inventory and stock.";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUsername.ForeColor = Color.FromArgb(31, 41, 55);
            lblUsername.Location = new Point(35, 203);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(80, 20);
            lblUsername.TabIndex = 3;
            lblUsername.Text = "Username";
            // 
            // pnlUsernameBox
            // 
            pnlUsernameBox.BackColor = Color.FromArgb(249, 250, 251);
            pnlUsernameBox.BorderStyle = BorderStyle.FixedSingle;
            pnlUsernameBox.Controls.Add(txtUsername);
            pnlUsernameBox.Location = new Point(37, 231);
            pnlUsernameBox.Margin = new Padding(3, 4, 3, 4);
            pnlUsernameBox.Name = "pnlUsernameBox";
            pnlUsernameBox.Padding = new Padding(11, 9, 11, 9);
            pnlUsernameBox.Size = new Size(375, 50);
            pnlUsernameBox.TabIndex = 4;
            // 
            // txtUsername
            // 
            txtUsername.BackColor = Color.FromArgb(249, 250, 251);
            txtUsername.BorderStyle = BorderStyle.None;
            txtUsername.Dock = DockStyle.Fill;
            txtUsername.Font = new Font("Segoe UI", 10.5F);
            txtUsername.ForeColor = Color.FromArgb(17, 24, 39);
            txtUsername.Location = new Point(11, 9);
            txtUsername.Margin = new Padding(3, 4, 3, 4);
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Enter your username";
            txtUsername.Size = new Size(351, 24);
            txtUsername.TabIndex = 0;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPassword.ForeColor = Color.FromArgb(31, 41, 55);
            lblPassword.Location = new Point(35, 301);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(76, 20);
            lblPassword.TabIndex = 5;
            lblPassword.Text = "Password";
            // 
            // pnlPasswordBox
            // 
            pnlPasswordBox.BackColor = Color.FromArgb(249, 250, 251);
            pnlPasswordBox.BorderStyle = BorderStyle.FixedSingle;
            pnlPasswordBox.Controls.Add(txtPassword);
            pnlPasswordBox.Location = new Point(37, 329);
            pnlPasswordBox.Margin = new Padding(3, 4, 3, 4);
            pnlPasswordBox.Name = "pnlPasswordBox";
            pnlPasswordBox.Padding = new Padding(11, 9, 11, 9);
            pnlPasswordBox.Size = new Size(375, 50);
            pnlPasswordBox.TabIndex = 6;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.FromArgb(249, 250, 251);
            txtPassword.BorderStyle = BorderStyle.None;
            txtPassword.Dock = DockStyle.Fill;
            txtPassword.Font = new Font("Segoe UI", 10.5F);
            txtPassword.ForeColor = Color.FromArgb(17, 24, 39);
            txtPassword.Location = new Point(11, 9);
            txtPassword.Margin = new Padding(3, 4, 3, 4);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "••••••••";
            txtPassword.Size = new Size(351, 24);
            txtPassword.TabIndex = 0;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblError
            // 
            lblError.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
            lblError.ForeColor = Color.FromArgb(185, 28, 28);
            lblError.Location = new Point(37, 391);
            lblError.Name = "lblError";
            lblError.Size = new Size(375, 27);
            lblError.TabIndex = 7;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(17, 24, 39);
            btnLogin.Cursor = Cursors.Hand;
            btnLogin.FlatAppearance.BorderSize = 0;
            btnLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 65, 81);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(37, 429);
            btnLogin.Margin = new Padding(3, 4, 3, 4);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(247, 53);
            btnLogin.TabIndex = 8;
            btnLogin.Text = "Sign In";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.White;
            btnExit.Cursor = Cursors.Hand;
            btnExit.DialogResult = DialogResult.Cancel;
            btnExit.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnExit.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnExit.ForeColor = Color.FromArgb(55, 65, 81);
            btnExit.Location = new Point(295, 429);
            btnExit.Margin = new Padding(3, 4, 3, 4);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(117, 53);
            btnExit.TabIndex = 9;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = false;
            // 
            // LoginForm
            // 
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            CancelButton = btnExit;
            ClientSize = new Size(503, 613);
            Controls.Add(pnlCard);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sandria's Commissary — Sign In";
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            pnlBrandBadge.ResumeLayout(false);
            pnlUsernameBox.ResumeLayout(false);
            pnlUsernameBox.PerformLayout();
            pnlPasswordBox.ResumeLayout(false);
            pnlPasswordBox.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCard;
        private Panel pnlBrandBadge;
        private Label lblBrandInitials;
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblUsername;
        private Panel pnlUsernameBox;
        private TextBox txtUsername;
        private Label lblPassword;
        private Panel pnlPasswordBox;
        private TextBox txtPassword;
        private Label lblError;
        private Button btnLogin;
        private Button btnExit;
    }
}