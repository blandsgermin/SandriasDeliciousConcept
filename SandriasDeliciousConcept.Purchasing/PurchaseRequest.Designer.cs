#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace SandriasDeliciousConcept.Purchasing
{
    partial class PurchaseRequest
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlPageHeader;
        private Panel pnlBrandBadge;
        private Label lblBrandInitials;
        private Label lblPageTitle;
        private Label lblPageSubtitle;
        private Button btnNewRequest;
        private Button btnLoadRequisition;

        private Panel pnlMainCanvas;
        private Panel pnlTableCard;
        private Panel pnlToolbar;
        private Label label12;
        private TextBox txtSearch;
        private Button btnSearch;
        private FlowLayoutPanel pnlRowActions;
        private Button btnViewDetails;
        private Button btnEditRequest;
        private Button btnPrintRequest;
        private Button btnRefresh;
        private Panel pnlToolbarDivider;
        private Panel pnlGridWrapper;
        private DataGridView dgvPurchaseRequests;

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
            DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle defaultCellStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle alternatingCellStyle = new DataGridViewCellStyle();

            pnlPageHeader = new Panel();
            pnlBrandBadge = new Panel();
            lblBrandInitials = new Label();
            lblPageTitle = new Label();
            lblPageSubtitle = new Label();
            btnNewRequest = new Button();
            btnLoadRequisition = new Button();

            pnlMainCanvas = new Panel();
            pnlTableCard = new Panel();
            pnlToolbar = new Panel();
            label12 = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            pnlRowActions = new FlowLayoutPanel();
            btnViewDetails = new Button();
            btnEditRequest = new Button();
            btnPrintRequest = new Button();
            btnRefresh = new Button();
            pnlToolbarDivider = new Panel();
            pnlGridWrapper = new Panel();
            dgvPurchaseRequests = new DataGridView();

            pnlPageHeader.SuspendLayout();
            pnlBrandBadge.SuspendLayout();
            pnlMainCanvas.SuspendLayout();
            pnlTableCard.SuspendLayout();
            pnlToolbar.SuspendLayout();
            pnlRowActions.SuspendLayout();
            pnlGridWrapper.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPurchaseRequests).BeginInit();
            SuspendLayout();

            // 
            // pnlPageHeader
            // 
            pnlPageHeader.BackColor = Color.White;
            pnlPageHeader.Controls.Add(pnlBrandBadge);
            pnlPageHeader.Controls.Add(lblPageTitle);
            pnlPageHeader.Controls.Add(lblPageSubtitle);
            pnlPageHeader.Controls.Add(btnLoadRequisition);
            pnlPageHeader.Controls.Add(btnNewRequest);
            pnlPageHeader.Dock = DockStyle.Top;
            pnlPageHeader.Location = new Point(0, 0);
            pnlPageHeader.Name = "pnlPageHeader";
            pnlPageHeader.Size = new Size(1160, 76);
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
            lblPageTitle.Size = new Size(182, 28);
            lblPageTitle.TabIndex = 1;
            lblPageTitle.Text = "Purchase Requests";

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
            lblPageSubtitle.Text = "Create purchase requests or load inventory shortages.";

            // 
            // btnLoadRequisition
            // 
            btnLoadRequisition.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLoadRequisition.BackColor = Color.White;
            btnLoadRequisition.Cursor = Cursors.Hand;
            btnLoadRequisition.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnLoadRequisition.FlatAppearance.BorderSize = 1;
            btnLoadRequisition.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnLoadRequisition.FlatStyle = FlatStyle.Flat;
            btnLoadRequisition.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLoadRequisition.ForeColor = Color.FromArgb(17, 24, 39);
            btnLoadRequisition.Location = new Point(858, 19);
            btnLoadRequisition.Name = "btnLoadRequisition";
            btnLoadRequisition.Size = new Size(134, 38);
            btnLoadRequisition.TabIndex = 4;
            btnLoadRequisition.Text = "Load Shortages";
            btnLoadRequisition.UseVisualStyleBackColor = false;
            btnLoadRequisition.Click += btnLoadRequisition_Click;

            // 
            // btnNewRequest
            // 
            btnNewRequest.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNewRequest.BackColor = Color.White;
            btnNewRequest.Cursor = Cursors.Hand;
            btnNewRequest.FlatAppearance.BorderColor = Color.FromArgb(17, 24, 39);
            btnNewRequest.FlatAppearance.BorderSize = 2;
            btnNewRequest.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnNewRequest.FlatStyle = FlatStyle.Flat;
            btnNewRequest.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNewRequest.ForeColor = Color.FromArgb(17, 24, 39);
            btnNewRequest.Location = new Point(1002, 19);
            btnNewRequest.Name = "btnNewRequest";
            btnNewRequest.Size = new Size(134, 38);
            btnNewRequest.TabIndex = 3;
            btnNewRequest.Text = "+ New Request";
            btnNewRequest.UseVisualStyleBackColor = false;
            btnNewRequest.Click += btnNewRequest_Click;

            // 
            // pnlMainCanvas
            // 
            pnlMainCanvas.BackColor = Color.FromArgb(243, 244, 246);
            pnlMainCanvas.Controls.Add(pnlTableCard);
            pnlMainCanvas.Dock = DockStyle.Fill;
            pnlMainCanvas.Location = new Point(0, 76);
            pnlMainCanvas.Name = "pnlMainCanvas";
            pnlMainCanvas.Padding = new Padding(24, 20, 24, 24);
            pnlMainCanvas.Size = new Size(1160, 564);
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
            pnlTableCard.Size = new Size(1112, 520);
            pnlTableCard.TabIndex = 0;

            // 
            // pnlToolbar
            // 
            pnlToolbar.BackColor = Color.White;
            pnlToolbar.Controls.Add(label12);
            pnlToolbar.Controls.Add(txtSearch);
            pnlToolbar.Controls.Add(btnSearch);
            pnlToolbar.Controls.Add(pnlRowActions);
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Location = new Point(0, 0);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Size = new Size(1110, 58);
            pnlToolbar.TabIndex = 0;

            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label12.ForeColor = Color.FromArgb(55, 65, 81);
            label12.Location = new Point(20, 21);
            label12.Name = "label12";
            label12.Size = new Size(47, 15);
            label12.TabIndex = 0;
            label12.Text = "Search:";

            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.FromArgb(249, 250, 251);
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            txtSearch.ForeColor = Color.FromArgb(17, 24, 39);
            txtSearch.Location = new Point(74, 17);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search purchase requests...";
            txtSearch.Size = new Size(230, 24);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;

            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.White;
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnSearch.FlatAppearance.BorderSize = 1;
            btnSearch.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSearch.ForeColor = Color.FromArgb(17, 24, 39);
            btnSearch.Location = new Point(312, 13);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(80, 32);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;

            // 
            // pnlRowActions
            // 
            pnlRowActions.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlRowActions.AutoSize = true;
            pnlRowActions.Controls.Add(btnViewDetails);
            pnlRowActions.Controls.Add(btnEditRequest);
            pnlRowActions.Controls.Add(btnPrintRequest);
            pnlRowActions.Controls.Add(btnRefresh);
            pnlRowActions.Location = new Point(648, 12);
            pnlRowActions.Name = "pnlRowActions";
            pnlRowActions.Size = new Size(446, 34);
            pnlRowActions.TabIndex = 3;
            pnlRowActions.WrapContents = false;

            // 
            // btnViewDetails
            // 
            btnViewDetails.BackColor = Color.White;
            btnViewDetails.Cursor = Cursors.Hand;
            btnViewDetails.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnViewDetails.FlatAppearance.BorderSize = 1;
            btnViewDetails.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnViewDetails.FlatStyle = FlatStyle.Flat;
            btnViewDetails.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnViewDetails.ForeColor = Color.FromArgb(17, 24, 39);
            btnViewDetails.Margin = new Padding(0, 0, 8, 0);
            btnViewDetails.Name = "btnViewDetails";
            btnViewDetails.Size = new Size(106, 34);
            btnViewDetails.TabIndex = 5;
            btnViewDetails.Text = "View Details";
            btnViewDetails.UseVisualStyleBackColor = false;
            btnViewDetails.Click += btnViewDetails_Click;

            // 
            // btnEditRequest
            // 
            btnEditRequest.BackColor = Color.White;
            btnEditRequest.Cursor = Cursors.Hand;
            btnEditRequest.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnEditRequest.FlatAppearance.BorderSize = 1;
            btnEditRequest.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnEditRequest.FlatStyle = FlatStyle.Flat;
            btnEditRequest.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEditRequest.ForeColor = Color.FromArgb(17, 24, 39);
            btnEditRequest.Margin = new Padding(0, 0, 8, 0);
            btnEditRequest.Name = "btnEditRequest";
            btnEditRequest.Size = new Size(110, 34);
            btnEditRequest.TabIndex = 6;
            btnEditRequest.Text = "Edit Request";
            btnEditRequest.UseVisualStyleBackColor = false;
            btnEditRequest.Click += btnEditRequest_Click;

            // 
            // btnPrintRequest
            // 
            btnPrintRequest.BackColor = Color.White;
            btnPrintRequest.Cursor = Cursors.Hand;
            btnPrintRequest.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnPrintRequest.FlatAppearance.BorderSize = 1;
            btnPrintRequest.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnPrintRequest.FlatStyle = FlatStyle.Flat;
            btnPrintRequest.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPrintRequest.ForeColor = Color.FromArgb(17, 24, 39);
            btnPrintRequest.Margin = new Padding(0, 0, 8, 0);
            btnPrintRequest.Name = "btnPrintRequest";
            btnPrintRequest.Size = new Size(114, 34);
            btnPrintRequest.TabIndex = 7;
            btnPrintRequest.Text = "Print Request";
            btnPrintRequest.UseVisualStyleBackColor = false;
            btnPrintRequest.Click += btnPrintRequest_Click;

            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.White;
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnRefresh.FlatAppearance.BorderSize = 1;
            btnRefresh.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.FromArgb(17, 24, 39);
            btnRefresh.Margin = new Padding(0);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(88, 34);
            btnRefresh.TabIndex = 8;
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
            pnlToolbarDivider.Size = new Size(1110, 1);
            pnlToolbarDivider.TabIndex = 1;

            // 
            // pnlGridWrapper
            // 
            pnlGridWrapper.BackColor = Color.White;
            pnlGridWrapper.Controls.Add(dgvPurchaseRequests);
            pnlGridWrapper.Dock = DockStyle.Fill;
            pnlGridWrapper.Location = new Point(0, 59);
            pnlGridWrapper.Name = "pnlGridWrapper";
            pnlGridWrapper.Padding = new Padding(16, 12, 16, 16);
            pnlGridWrapper.Size = new Size(1110, 459);
            pnlGridWrapper.TabIndex = 2;

            // 
            // dgvPurchaseRequests
            // 
            dgvPurchaseRequests.AllowUserToAddRows = false;
            dgvPurchaseRequests.AllowUserToDeleteRows = false;
            dgvPurchaseRequests.AllowUserToResizeRows = false;
            dgvPurchaseRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPurchaseRequests.BackgroundColor = Color.White;
            dgvPurchaseRequests.BorderStyle = BorderStyle.None;
            dgvPurchaseRequests.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvPurchaseRequests.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = Color.FromArgb(249, 250, 251);
            headerStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            headerStyle.ForeColor = Color.FromArgb(107, 114, 128);
            headerStyle.Padding = new Padding(10, 0, 10, 0);
            headerStyle.SelectionBackColor = Color.FromArgb(249, 250, 251);
            headerStyle.SelectionForeColor = Color.FromArgb(107, 114, 128);
            headerStyle.WrapMode = DataGridViewTriState.True;
            dgvPurchaseRequests.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvPurchaseRequests.ColumnHeadersHeight = 40;
            dgvPurchaseRequests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            defaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            defaultCellStyle.BackColor = Color.White;
            defaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            defaultCellStyle.ForeColor = Color.FromArgb(17, 24, 39);
            defaultCellStyle.Padding = new Padding(10, 0, 10, 0);
            defaultCellStyle.SelectionBackColor = Color.FromArgb(17, 24, 39);
            defaultCellStyle.SelectionForeColor = Color.White;
            defaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvPurchaseRequests.DefaultCellStyle = defaultCellStyle;
            alternatingCellStyle.BackColor = Color.FromArgb(252, 252, 253);
            dgvPurchaseRequests.AlternatingRowsDefaultCellStyle = alternatingCellStyle;
            dgvPurchaseRequests.Dock = DockStyle.Fill;
            dgvPurchaseRequests.EnableHeadersVisualStyles = false;
            dgvPurchaseRequests.GridColor = Color.FromArgb(243, 244, 246);
            dgvPurchaseRequests.Location = new Point(16, 12);
            dgvPurchaseRequests.MultiSelect = false;
            dgvPurchaseRequests.Name = "dgvPurchaseRequests";
            dgvPurchaseRequests.ReadOnly = true;
            dgvPurchaseRequests.RowHeadersVisible = false;
            dgvPurchaseRequests.RowTemplate.Height = 38;
            dgvPurchaseRequests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPurchaseRequests.Size = new Size(1078, 431);
            dgvPurchaseRequests.TabIndex = 1;
            dgvPurchaseRequests.CellContentClick += dgvPurchaseRequests_CellContentClick;

            // 
            // PurchaseRequest
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            ClientSize = new Size(1160, 640);
            Controls.Add(pnlMainCanvas);
            Controls.Add(pnlPageHeader);
            MinimumSize = new Size(980, 500);
            Name = "PurchaseRequest";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sandria's Commissary — Purchase Requests";

            pnlPageHeader.ResumeLayout(false);
            pnlPageHeader.PerformLayout();
            pnlBrandBadge.ResumeLayout(false);
            pnlMainCanvas.ResumeLayout(false);
            pnlTableCard.ResumeLayout(false);
            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            pnlRowActions.ResumeLayout(false);
            pnlGridWrapper.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPurchaseRequests).EndInit();
            ResumeLayout(false);
        }

        #endregion
    }
}