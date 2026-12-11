#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace SandriasDeliciousConcept.Delivery
{
    partial class DeliveryPersonnelForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlPageHeader;
        private Panel pnlBrandBadge;
        private Label lblBrandInitials;
        private Label lblPageTitle;
        private Label lblPageSubtitle;
        private Label lblPersonnelCount;

        private Panel pnlMainCanvas;
        private Panel pnlTableCard;
        private Panel pnlToolbar;
        private Label lblSearch;
        private TextBox txtSearch;
        private Button btnRefresh;
        private Panel pnlToolbarDivider;
        private Panel pnlGridWrapper;
        private DataGridView dgvPersonnel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle defaultCellStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle alternatingCellStyle = new DataGridViewCellStyle();

            pnlPageHeader = new Panel();
            pnlBrandBadge = new Panel();
            lblBrandInitials = new Label();
            lblPageTitle = new Label();
            lblPageSubtitle = new Label();
            lblPersonnelCount = new Label();

            pnlMainCanvas = new Panel();
            pnlTableCard = new Panel();
            pnlToolbar = new Panel();
            lblSearch = new Label();
            txtSearch = new TextBox();
            btnRefresh = new Button();
            pnlToolbarDivider = new Panel();
            pnlGridWrapper = new Panel();
            dgvPersonnel = new DataGridView();

            pnlPageHeader.SuspendLayout();
            pnlBrandBadge.SuspendLayout();
            pnlMainCanvas.SuspendLayout();
            pnlTableCard.SuspendLayout();
            pnlToolbar.SuspendLayout();
            pnlGridWrapper.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPersonnel).BeginInit();
            SuspendLayout();

            // 
            // pnlPageHeader
            // 
            pnlPageHeader.BackColor = Color.White;
            pnlPageHeader.Controls.Add(pnlBrandBadge);
            pnlPageHeader.Controls.Add(lblPageTitle);
            pnlPageHeader.Controls.Add(lblPageSubtitle);
            pnlPageHeader.Controls.Add(lblPersonnelCount);
            pnlPageHeader.Dock = DockStyle.Top;
            pnlPageHeader.Location = new Point(0, 0);
            pnlPageHeader.Name = "pnlPageHeader";
            pnlPageHeader.Size = new Size(1060, 76);
            pnlPageHeader.TabIndex = 0;

            // 
            // pnlBrandBadge
            // 
            pnlBrandBadge.BackColor = Color.FromArgb(17, 24, 39);
            pnlBrandBadge.Controls.Add(lblBrandInitials);
            pnlBrandBadge.Location = new Point(24, 18);
            pnlBrandBadge.Name = "pnlBrandBadge";
            pnlBrandBadge.Size = new Size(40, 40);
            pnlBrandBadge.TabIndex = 0;

            // 
            // lblBrandInitials
            // 
            lblBrandInitials.Dock = DockStyle.Fill;
            lblBrandInitials.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblBrandInitials.ForeColor = Color.White;
            lblBrandInitials.Location = new Point(0, 0);
            lblBrandInitials.Name = "lblBrandInitials";
            lblBrandInitials.Size = new Size(40, 40);
            lblBrandInitials.Text = "SC";
            lblBrandInitials.TextAlign = ContentAlignment.MiddleCenter;

            // 
            // lblPageTitle
            // 
            lblPageTitle.AutoSize = true;
            lblPageTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblPageTitle.ForeColor = Color.FromArgb(17, 24, 39);
            lblPageTitle.Location = new Point(76, 14);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(187, 28);
            lblPageTitle.TabIndex = 1;
            lblPageTitle.Text = "Delivery Personnel";

            // 
            // lblPageSubtitle
            // 
            lblPageSubtitle.AutoSize = true;
            lblPageSubtitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblPageSubtitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblPageSubtitle.Location = new Point(77, 43);
            lblPageSubtitle.Name = "lblPageSubtitle";
            lblPageSubtitle.Size = new Size(270, 15);
            lblPageSubtitle.TabIndex = 2;
            lblPageSubtitle.Text = "View active delivery staff, usernames, and roles.";

            // 
            // lblPersonnelCount
            // 
            lblPersonnelCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblPersonnelCount.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPersonnelCount.ForeColor = Color.FromArgb(107, 114, 128);
            lblPersonnelCount.Location = new Point(856, 28);
            lblPersonnelCount.Name = "lblPersonnelCount";
            lblPersonnelCount.Size = new Size(180, 20);
            lblPersonnelCount.TabIndex = 3;
            lblPersonnelCount.Text = "0 personnel";
            lblPersonnelCount.TextAlign = ContentAlignment.MiddleRight;

            // 
            // pnlMainCanvas
            // 
            pnlMainCanvas.BackColor = Color.FromArgb(243, 244, 246);
            pnlMainCanvas.Controls.Add(pnlTableCard);
            pnlMainCanvas.Dock = DockStyle.Fill;
            pnlMainCanvas.Location = new Point(0, 76);
            pnlMainCanvas.Name = "pnlMainCanvas";
            pnlMainCanvas.Padding = new Padding(24, 20, 24, 24);
            pnlMainCanvas.Size = new Size(1060, 544);
            pnlMainCanvas.TabIndex = 1;

            // 
            // pnlTableCard
            // 
            pnlTableCard.BackColor = Color.White;
            pnlTableCard.BorderStyle = BorderStyle.FixedSingle;
            pnlTableCard.Controls.Add(pnlGridWrapper);
            pnlTableCard.Controls.Add(pnlToolbarDivider);
            pnlTableCard.Controls.Add(pnlToolbar);
            pnlTableCard.Dock = DockStyle.Fill;
            pnlTableCard.Location = new Point(24, 20);
            pnlTableCard.Name = "pnlTableCard";
            pnlTableCard.Size = new Size(1012, 500);
            pnlTableCard.TabIndex = 0;

            // 
            // pnlToolbar
            // 
            pnlToolbar.BackColor = Color.White;
            pnlToolbar.Controls.Add(lblSearch);
            pnlToolbar.Controls.Add(txtSearch);
            pnlToolbar.Controls.Add(btnRefresh);
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Location = new Point(0, 0);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Size = new Size(1010, 58);
            pnlToolbar.TabIndex = 0;

            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSearch.ForeColor = Color.FromArgb(55, 65, 81);
            lblSearch.Location = new Point(20, 21);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(47, 15);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Search:";

            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.FromArgb(249, 250, 251);
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            txtSearch.ForeColor = Color.FromArgb(17, 24, 39);
            txtSearch.Location = new Point(74, 17);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search by ID, name, username, or role...";
            txtSearch.Size = new Size(280, 24);
            txtSearch.TabIndex = 1;

            // 
            // btnRefresh
            // 
            btnRefresh.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefresh.BackColor = Color.White;
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnRefresh.FlatAppearance.BorderSize = 1;
            btnRefresh.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.FromArgb(17, 24, 39);
            btnRefresh.Location = new Point(906, 12);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(88, 34);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;

            // 
            // pnlToolbarDivider
            // 
            pnlToolbarDivider.BackColor = Color.FromArgb(229, 231, 235);
            pnlToolbarDivider.Dock = DockStyle.Top;
            pnlToolbarDivider.Location = new Point(0, 58);
            pnlToolbarDivider.Name = "pnlToolbarDivider";
            pnlToolbarDivider.Size = new Size(1010, 1);
            pnlToolbarDivider.TabIndex = 1;

            // 
            // pnlGridWrapper
            // 
            pnlGridWrapper.BackColor = Color.White;
            pnlGridWrapper.Controls.Add(dgvPersonnel);
            pnlGridWrapper.Dock = DockStyle.Fill;
            pnlGridWrapper.Location = new Point(0, 59);
            pnlGridWrapper.Name = "pnlGridWrapper";
            pnlGridWrapper.Padding = new Padding(16, 12, 16, 16);
            pnlGridWrapper.Size = new Size(1010, 439);
            pnlGridWrapper.TabIndex = 2;

            // 
            // dgvPersonnel
            // 
            dgvPersonnel.AllowUserToAddRows = false;
            dgvPersonnel.AllowUserToDeleteRows = false;
            dgvPersonnel.AllowUserToResizeRows = false;
            dgvPersonnel.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPersonnel.BackgroundColor = Color.White;
            dgvPersonnel.BorderStyle = BorderStyle.None;
            dgvPersonnel.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvPersonnel.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = Color.FromArgb(249, 250, 251);
            headerStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            headerStyle.ForeColor = Color.FromArgb(107, 114, 128);
            headerStyle.Padding = new Padding(10, 0, 10, 0);
            headerStyle.SelectionBackColor = Color.FromArgb(249, 250, 251);
            headerStyle.SelectionForeColor = Color.FromArgb(107, 114, 128);
            headerStyle.WrapMode = DataGridViewTriState.True;
            dgvPersonnel.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvPersonnel.ColumnHeadersHeight = 40;
            dgvPersonnel.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            defaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            defaultCellStyle.BackColor = Color.White;
            defaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            defaultCellStyle.ForeColor = Color.FromArgb(17, 24, 39);
            defaultCellStyle.Padding = new Padding(10, 0, 10, 0);
            defaultCellStyle.SelectionBackColor = Color.FromArgb(17, 24, 39);
            defaultCellStyle.SelectionForeColor = Color.White;
            defaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvPersonnel.DefaultCellStyle = defaultCellStyle;
            alternatingCellStyle.BackColor = Color.FromArgb(252, 252, 253);
            dgvPersonnel.AlternatingRowsDefaultCellStyle = alternatingCellStyle;
            dgvPersonnel.Dock = DockStyle.Fill;
            dgvPersonnel.EnableHeadersVisualStyles = false;
            dgvPersonnel.GridColor = Color.FromArgb(243, 244, 246);
            dgvPersonnel.Location = new Point(16, 12);
            dgvPersonnel.MultiSelect = false;
            dgvPersonnel.Name = "dgvPersonnel";
            dgvPersonnel.ReadOnly = true;
            dgvPersonnel.RowHeadersVisible = false;
            dgvPersonnel.RowTemplate.Height = 38;
            dgvPersonnel.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPersonnel.Size = new Size(978, 411);
            dgvPersonnel.TabIndex = 1;

            // 
            // DeliveryPersonnelForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            ClientSize = new Size(1060, 620);
            Controls.Add(pnlMainCanvas);
            Controls.Add(pnlPageHeader);
            MinimumSize = new Size(880, 480);
            Name = "DeliveryPersonnelForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sandria's Commissary — Delivery Personnel";

            pnlPageHeader.ResumeLayout(false);
            pnlPageHeader.PerformLayout();
            pnlBrandBadge.ResumeLayout(false);
            pnlMainCanvas.ResumeLayout(false);
            pnlTableCard.ResumeLayout(false);
            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            pnlGridWrapper.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPersonnel).EndInit();
            ResumeLayout(false);
        }
    }
}