#nullable disable
namespace SandriasDeliciousConcept.UI
{
    partial class MainMenuForm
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
            pnlMainCard = new Panel();
            pnlHeader = new Panel();
            pnlBrandBadge = new Panel();
            lblBrandInitials = new Label();
            lblWelcome = new Label();
            lblRole = new Label();
            pnlDivider = new Panel();
            lblSectionModules = new Label();
            btnRequisition = new Button();
            btnInventory = new Button();
            btnPurchasing = new Button();
            btnDelivery = new Button();
            pnlFooterDivider = new Panel();
            btnLogout = new Button();
            pnlMainCard.SuspendLayout();
            pnlHeader.SuspendLayout();
            pnlBrandBadge.SuspendLayout();
            SuspendLayout();

            // 
            // pnlMainCard
            // 
            pnlMainCard.BackColor = Color.White;
            pnlMainCard.BorderStyle = BorderStyle.FixedSingle;
            pnlMainCard.Controls.Add(pnlHeader);
            pnlMainCard.Controls.Add(pnlDivider);
            pnlMainCard.Controls.Add(lblSectionModules);
            pnlMainCard.Controls.Add(btnRequisition);
            pnlMainCard.Controls.Add(btnInventory);
            pnlMainCard.Controls.Add(btnPurchasing);
            pnlMainCard.Controls.Add(btnDelivery);
            pnlMainCard.Controls.Add(pnlFooterDivider);
            pnlMainCard.Controls.Add(btnLogout);
            pnlMainCard.Location = new Point(24, 24);
            pnlMainCard.Name = "pnlMainCard";
            pnlMainCard.Size = new Size(492, 412);
            pnlMainCard.TabIndex = 0;

            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(pnlBrandBadge);
            pnlHeader.Controls.Add(lblWelcome);
            pnlHeader.Controls.Add(lblRole);
            pnlHeader.Location = new Point(28, 24);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(434, 52);
            pnlHeader.TabIndex = 0;

            // 
            // pnlBrandBadge
            // 
            pnlBrandBadge.BackColor = Color.FromArgb(17, 24, 39);
            pnlBrandBadge.Controls.Add(lblBrandInitials);
            pnlBrandBadge.Location = new Point(0, 4);
            pnlBrandBadge.Name = "pnlBrandBadge";
            pnlBrandBadge.Size = new Size(42, 42);
            pnlBrandBadge.TabIndex = 0;

            // 
            // lblBrandInitials
            // 
            lblBrandInitials.Dock = DockStyle.Fill;
            lblBrandInitials.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblBrandInitials.ForeColor = Color.White;
            lblBrandInitials.Location = new Point(0, 0);
            lblBrandInitials.Name = "lblBrandInitials";
            lblBrandInitials.Size = new Size(42, 42);
            lblBrandInitials.Text = "SC";
            lblBrandInitials.TextAlign = ContentAlignment.MiddleCenter;

            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Segoe UI", 13.5F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.FromArgb(17, 24, 39);
            lblWelcome.Location = new Point(54, 2);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(92, 25);
            lblWelcome.TabIndex = 1;
            lblWelcome.Text = "Welcome";

            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblRole.ForeColor = Color.FromArgb(107, 114, 128);
            lblRole.Location = new Point(55, 28);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(30, 15);
            lblRole.TabIndex = 2;
            lblRole.Text = "Role";

            // 
            // pnlDivider
            // 
            pnlDivider.BackColor = Color.FromArgb(229, 231, 235);
            pnlDivider.Location = new Point(28, 90);
            pnlDivider.Name = "pnlDivider";
            pnlDivider.Size = new Size(434, 1);
            pnlDivider.TabIndex = 1;

            // 
            // lblSectionModules
            // 
            lblSectionModules.AutoSize = true;
            lblSectionModules.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblSectionModules.ForeColor = Color.FromArgb(107, 114, 128);
            lblSectionModules.Location = new Point(28, 108);
            lblSectionModules.Name = "lblSectionModules";
            lblSectionModules.Size = new Size(148, 15);
            lblSectionModules.TabIndex = 2;
            lblSectionModules.Text = "OPERATIONS && MODULES";

            // 
            // btnRequisition
            // 
            btnRequisition.BackColor = Color.FromArgb(249, 250, 251);
            btnRequisition.Cursor = Cursors.Hand;
            btnRequisition.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnRequisition.FlatAppearance.BorderSize = 1;
            btnRequisition.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnRequisition.FlatStyle = FlatStyle.Flat;
            btnRequisition.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnRequisition.ForeColor = Color.FromArgb(17, 24, 39);
            btnRequisition.Location = new Point(28, 134);
            btnRequisition.Name = "btnRequisition";
            btnRequisition.Padding = new Padding(16, 0, 0, 0);
            btnRequisition.Size = new Size(210, 76);
            btnRequisition.TabIndex = 3;
            btnRequisition.Text = "Requisition";
            btnRequisition.TextAlign = ContentAlignment.MiddleLeft;
            btnRequisition.UseVisualStyleBackColor = false;
            btnRequisition.Click += btnRequisition_Click;

            // 
            // btnInventory
            // 
            btnInventory.BackColor = Color.FromArgb(249, 250, 251);
            btnInventory.Cursor = Cursors.Hand;
            btnInventory.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnInventory.FlatAppearance.BorderSize = 1;
            btnInventory.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnInventory.FlatStyle = FlatStyle.Flat;
            btnInventory.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnInventory.ForeColor = Color.FromArgb(17, 24, 39);
            btnInventory.Location = new Point(252, 134);
            btnInventory.Name = "btnInventory";
            btnInventory.Padding = new Padding(16, 0, 0, 0);
            btnInventory.Size = new Size(210, 76);
            btnInventory.TabIndex = 4;
            btnInventory.Text = "Inventory";
            btnInventory.TextAlign = ContentAlignment.MiddleLeft;
            btnInventory.UseVisualStyleBackColor = false;
            btnInventory.Click += btnInventory_Click;

            // 
            // btnPurchasing
            // 
            btnPurchasing.BackColor = Color.FromArgb(249, 250, 251);
            btnPurchasing.Cursor = Cursors.Hand;
            btnPurchasing.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnPurchasing.FlatAppearance.BorderSize = 1;
            btnPurchasing.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnPurchasing.FlatStyle = FlatStyle.Flat;
            btnPurchasing.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnPurchasing.ForeColor = Color.FromArgb(17, 24, 39);
            btnPurchasing.Location = new Point(28, 224);
            btnPurchasing.Name = "btnPurchasing";
            btnPurchasing.Padding = new Padding(16, 0, 0, 0);
            btnPurchasing.Size = new Size(210, 76);
            btnPurchasing.TabIndex = 5;
            btnPurchasing.Text = "Purchasing";
            btnPurchasing.TextAlign = ContentAlignment.MiddleLeft;
            btnPurchasing.UseVisualStyleBackColor = false;
            btnPurchasing.Click += btnPurchasing_Click;

            // 
            // btnDelivery
            // 
            btnDelivery.BackColor = Color.FromArgb(249, 250, 251);
            btnDelivery.Cursor = Cursors.Hand;
            btnDelivery.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnDelivery.FlatAppearance.BorderSize = 1;
            btnDelivery.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnDelivery.FlatStyle = FlatStyle.Flat;
            btnDelivery.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnDelivery.ForeColor = Color.FromArgb(17, 24, 39);
            btnDelivery.Location = new Point(252, 224);
            btnDelivery.Name = "btnDelivery";
            btnDelivery.Padding = new Padding(16, 0, 0, 0);
            btnDelivery.Size = new Size(210, 76);
            btnDelivery.TabIndex = 6;
            btnDelivery.Text = "Delivery";
            btnDelivery.TextAlign = ContentAlignment.MiddleLeft;
            btnDelivery.UseVisualStyleBackColor = false;
            btnDelivery.Click += btnDelivery_Click;

            // 
            // pnlFooterDivider
            // 
            pnlFooterDivider.BackColor = Color.FromArgb(229, 231, 235);
            pnlFooterDivider.Location = new Point(28, 322);
            pnlFooterDivider.Name = "pnlFooterDivider";
            pnlFooterDivider.Size = new Size(434, 1);
            pnlFooterDivider.TabIndex = 7;

            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.White;
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnLogout.FlatAppearance.BorderSize = 1;
            btnLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLogout.ForeColor = Color.FromArgb(55, 65, 81);
            btnLogout.Location = new Point(342, 342);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(120, 38);
            btnLogout.TabIndex = 8;
            btnLogout.Text = "Log out";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;

            // 
            // MainMenuForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            ClientSize = new Size(540, 460);
            Controls.Add(pnlMainCard);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "MainMenuForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sandria's Commissary — Main Menu";
            pnlMainCard.ResumeLayout(false);
            pnlMainCard.PerformLayout();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBrandBadge.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMainCard;
        private Panel pnlHeader;
        private Panel pnlBrandBadge;
        private Label lblBrandInitials;
        private Label lblWelcome;
        private Label lblRole;
        private Panel pnlDivider;
        private Label lblSectionModules;
        private Button btnRequisition;
        private Button btnInventory;
        private Button btnPurchasing;
        private Button btnDelivery;
        private Panel pnlFooterDivider;
        private Button btnLogout;
    }
}