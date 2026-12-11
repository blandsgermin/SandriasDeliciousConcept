#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace SandriasDeliciousConcept.Delivery
{
    partial class ApprovedRequestsForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlPageHeader;
        private Panel pnlBrandBadge;
        private Label lblBrandInitials;
        private Label lblPageTitle;
        private Label lblPageSubtitle;
        private Label lblRequestCount;

        private Panel pnlMainCanvas;
        private Panel pnlTableCard;
        private Panel pnlToolbar;
        private Label lblSearch;
        private TextBox txtSearch;
        private Button btnRefresh;
        private Panel pnlToolbarDivider;
        private Panel pnlGridWrapper;
        private DataGridView dgvApprovedRequests;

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
            lblRequestCount = new Label();

            pnlMainCanvas = new Panel();
            pnlTableCard = new Panel();
            pnlToolbar = new Panel();
            lblSearch = new Label();
            txtSearch = new TextBox();
            btnRefresh = new Button();
            pnlToolbarDivider = new Panel();
            pnlGridWrapper = new Panel();
            dgvApprovedRequests = new DataGridView();

            pnlPageHeader.SuspendLayout();
            pnlBrandBadge.SuspendLayout();
            pnlMainCanvas.SuspendLayout();
            pnlTableCard.SuspendLayout();
            pnlToolbar.SuspendLayout();
            pnlGridWrapper.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvApprovedRequests).BeginInit();
            SuspendLayout();

            // 
            // pnlPageHeader
            // 
            pnlPageHeader.BackColor = Color.White;
            pnlPageHeader.Controls.Add(pnlBrandBadge);
            pnlPageHeader.Controls.Add(lblPageTitle);
            pnlPageHeader.Controls.Add(lblPageSubtitle);
            pnlPageHeader.Controls.Add(lblRequestCount);
            pnlPageHeader.Dock = DockStyle.Top;
            pnlPageHeader.Location = new Point(0, 0);
            pnlPageHeader.Name = "pnlPageHeader";
            pnlPageHeader.Size = new Size(1080, 76);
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
            lblPageTitle.Size = new Size(192, 28);
            lblPageTitle.TabIndex = 1;
            lblPageTitle.Text = "Approved Requests";

            // 
            // lblPageSubtitle
            // 
            lblPageSubtitle.AutoSize = true;
            lblPageSubtitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblPageSubtitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblPageSubtitle.Location = new Point(77, 43);
            lblPageSubtitle.Name = "lblPageSubtitle";
            lblPageSubtitle.Size = new Size(288, 15);
            lblPageSubtitle.TabIndex = 2;
            lblPageSubtitle.Text = "View approved requisitions ready for dispatch scheduling.";

            // 
            // lblRequestCount
            // 
            lblRequestCount.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblRequestCount.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRequestCount.ForeColor = Color.FromArgb(107, 114, 128);
            lblRequestCount.Location = new Point(856, 28);
            lblRequestCount.Name = "lblRequestCount";
            lblRequestCount.Size = new Size(200, 20);
            lblRequestCount.TabIndex = 3;
            lblRequestCount.Text = "0 approved requests";
            lblRequestCount.TextAlign = ContentAlignment.MiddleRight;

            // 
            // pnlMainCanvas
            // 
            pnlMainCanvas.BackColor = Color.FromArgb(243, 244, 246);
            pnlMainCanvas.Controls.Add(pnlTableCard);
            pnlMainCanvas.Dock = DockStyle.Fill;
            pnlMainCanvas.Location = new Point(0, 76);
            pnlMainCanvas.Name = "pnlMainCanvas";
            pnlMainCanvas.Padding = new Padding(24, 20, 24, 24);
            pnlMainCanvas.Size = new Size(1080, 544);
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
            pnlTableCard.Size = new Size(1032, 500);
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
            pnlToolbar.Size = new Size(1030, 58);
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
            txtSearch.PlaceholderText = "Search approved requests...";
            txtSearch.Size = new Size(260, 24);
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
            btnRefresh.Location = new Point(926, 12);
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
            pnlToolbarDivider.Size = new Size(1030, 1);
            pnlToolbarDivider.TabIndex = 1;

            // 
            // pnlGridWrapper
            // 
            pnlGridWrapper.BackColor = Color.White;
            pnlGridWrapper.Controls.Add(dgvApprovedRequests);
            pnlGridWrapper.Dock = DockStyle.Fill;
            pnlGridWrapper.Location = new Point(0, 59);
            pnlGridWrapper.Name = "pnlGridWrapper";
            pnlGridWrapper.Padding = new Padding(16, 12, 16, 16);
            pnlGridWrapper.Size = new Size(1030, 439);
            pnlGridWrapper.TabIndex = 2;

            // 
            // dgvApprovedRequests
            // 
            dgvApprovedRequests.AllowUserToAddRows = false;
            dgvApprovedRequests.AllowUserToDeleteRows = false;
            dgvApprovedRequests.AllowUserToResizeRows = false;
            dgvApprovedRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvApprovedRequests.BackgroundColor = Color.White;
            dgvApprovedRequests.BorderStyle = BorderStyle.None;
            dgvApprovedRequests.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvApprovedRequests.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = Color.FromArgb(249, 250, 251);
            headerStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            headerStyle.ForeColor = Color.FromArgb(107, 114, 128);
            headerStyle.Padding = new Padding(10, 0, 10, 0);
            headerStyle.SelectionBackColor = Color.FromArgb(249, 250, 251);
            headerStyle.SelectionForeColor = Color.FromArgb(107, 114, 128);
            headerStyle.WrapMode = DataGridViewTriState.True;
            dgvApprovedRequests.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvApprovedRequests.ColumnHeadersHeight = 40;
            dgvApprovedRequests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            defaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            defaultCellStyle.BackColor = Color.White;
            defaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            defaultCellStyle.ForeColor = Color.FromArgb(17, 24, 39);
            defaultCellStyle.Padding = new Padding(10, 0, 10, 0);
            defaultCellStyle.SelectionBackColor = Color.FromArgb(17, 24, 39);
            defaultCellStyle.SelectionForeColor = Color.White;
            defaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvApprovedRequests.DefaultCellStyle = defaultCellStyle;
            alternatingCellStyle.BackColor = Color.FromArgb(252, 252, 253);
            dgvApprovedRequests.AlternatingRowsDefaultCellStyle = alternatingCellStyle;
            dgvApprovedRequests.Dock = DockStyle.Fill;
            dgvApprovedRequests.EnableHeadersVisualStyles = false;
            dgvApprovedRequests.GridColor = Color.FromArgb(243, 244, 246);
            dgvApprovedRequests.Location = new Point(16, 12);
            dgvApprovedRequests.MultiSelect = false;
            dgvApprovedRequests.Name = "dgvApprovedRequests";
            dgvApprovedRequests.ReadOnly = true;
            dgvApprovedRequests.RowHeadersVisible = false;
            dgvApprovedRequests.RowTemplate.Height = 38;
            dgvApprovedRequests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvApprovedRequests.Size = new Size(998, 411);
            dgvApprovedRequests.TabIndex = 1;

            // 
            // ApprovedRequestsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            ClientSize = new Size(1080, 620);
            Controls.Add(pnlMainCanvas);
            Controls.Add(pnlPageHeader);
            MinimumSize = new Size(880, 480);
            Name = "ApprovedRequestsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sandria's Commissary — Approved Requests";

            pnlPageHeader.ResumeLayout(false);
            pnlPageHeader.PerformLayout();
            pnlBrandBadge.ResumeLayout(false);
            pnlMainCanvas.ResumeLayout(false);
            pnlTableCard.ResumeLayout(false);
            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            pnlGridWrapper.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvApprovedRequests).EndInit();
            ResumeLayout(false);
        }
    }
}