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
        private Button btnLoadRequisition;
        private Button btnNewRequest;

        private Panel pnlMainCanvas;
        private Panel pnlTableCard;
        private Panel pnlToolbar;
        private Label label12;
        private TextBox txtSearch;
        private Button btnSearch;
        private FlowLayoutPanel pnlRowActions;
        private Button btnViewDetails;
        private Button btnEditRequest;
        private Button btnApproveRequest;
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
            btnLoadRequisition = new Button();
            btnNewRequest = new Button();

            pnlMainCanvas = new Panel();
            pnlTableCard = new Panel();
            pnlToolbar = new Panel();
            label12 = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            pnlRowActions = new FlowLayoutPanel();
            btnViewDetails = new Button();
            btnEditRequest = new Button();
            btnApproveRequest = new Button();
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
            pnlPageHeader.Size = new Size(1220, 74);
            pnlPageHeader.TabIndex = 0;

            // 
            // pnlBrandBadge
            // 
            pnlBrandBadge.BackColor = Color.FromArgb(17, 24, 39);
            pnlBrandBadge.Controls.Add(lblBrandInitials);
            pnlBrandBadge.Location = new Point(24, 17);
            pnlBrandBadge.Name = "pnlBrandBadge";
            pnlBrandBadge.Size = new Size(40, 40);
            pnlBrandBadge.TabIndex = 0;

            // 
            // lblBrandInitials
            // 
            lblBrandInitials.Dock = DockStyle.Fill;
            lblBrandInitials.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblBrandInitials.ForeColor = Color.White;
            lblBrandInitials.Location = new Point(0, 0);
            lblBrandInitials.Name = "lblBrandInitials";
            lblBrandInitials.Size = new Size(40, 40);
            lblBrandInitials.Text = "PR";
            lblBrandInitials.TextAlign = ContentAlignment.MiddleCenter;

            // 
            // lblPageTitle
            // 
            lblPageTitle.AutoSize = true;
            lblPageTitle.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            lblPageTitle.ForeColor = Color.FromArgb(17, 24, 39);
            lblPageTitle.Location = new Point(76, 13);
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
            lblPageSubtitle.Location = new Point(77, 42);
            lblPageSubtitle.Name = "lblPageSubtitle";
            lblPageSubtitle.Size = new Size(340, 15);
            lblPageSubtitle.TabIndex = 2;
            lblPageSubtitle.Text = "Create, review remarks, approve, and print purchase requests.";

            // 
            // btnLoadRequisition
            // 
            btnLoadRequisition.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLoadRequisition.BackColor = Color.White;
            btnLoadRequisition.Cursor = Cursors.Hand;
            btnLoadRequisition.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnLoadRequisition.FlatAppearance.BorderSize = 1;
            btnLoadRequisition.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 244, 246);
            btnLoadRequisition.FlatStyle = FlatStyle.Flat;
            btnLoadRequisition.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLoadRequisition.ForeColor = Color.FromArgb(17, 24, 39);
            btnLoadRequisition.Location = new Point(884, 19);
            btnLoadRequisition.Name = "btnLoadRequisition";
            btnLoadRequisition.Size = new Size(146, 36);
            btnLoadRequisition.TabIndex = 3;
            btnLoadRequisition.Text = "Load Open Shortages";
            btnLoadRequisition.UseVisualStyleBackColor = false;
            btnLoadRequisition.Click += btnLoadRequisition_Click;

            // 
            // btnNewRequest
            // 
            btnNewRequest.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNewRequest.BackColor = Color.FromArgb(17, 24, 39);
            btnNewRequest.Cursor = Cursors.Hand;
            btnNewRequest.FlatAppearance.BorderSize = 0;
            btnNewRequest.FlatAppearance.MouseOverBackColor = Color.FromArgb(31, 41, 55);
            btnNewRequest.FlatStyle = FlatStyle.Flat;
            btnNewRequest.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNewRequest.ForeColor = Color.White;
            btnNewRequest.Location = new Point(1040, 19);
            btnNewRequest.Name = "btnNewRequest";
            btnNewRequest.Size = new Size(156, 36);
            btnNewRequest.TabIndex = 4;
            btnNewRequest.Text = "+ New Request";
            btnNewRequest.UseVisualStyleBackColor = false;
            btnNewRequest.Click += btnNewRequest_Click;

            // 
            // pnlMainCanvas
            // 
            pnlMainCanvas.BackColor = Color.FromArgb(243, 244, 246);
            pnlMainCanvas.Controls.Add(pnlTableCard);
            pnlMainCanvas.Dock = DockStyle.Fill;
            pnlMainCanvas.Location = new Point(0, 74);
            pnlMainCanvas.Name = "pnlMainCanvas";
            pnlMainCanvas.Padding = new Padding(24, 18, 24, 24);
            pnlMainCanvas.Size = new Size(1220, 546);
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
            pnlTableCard.Location = new Point(24, 18);
            pnlTableCard.Name = "pnlTableCard";
            pnlTableCard.Size = new Size(1172, 504);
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
            pnlToolbar.Size = new Size(1170, 58);
            pnlToolbar.TabIndex = 0;

            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label12.ForeColor = Color.FromArgb(55, 65, 81);
            label12.Location = new Point(18, 21);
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
            txtSearch.Location = new Point(72, 17);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search PR number, requester, status...";
            txtSearch.Size = new Size(220, 24);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;

            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.White;
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnSearch.FlatAppearance.BorderSize = 1;
            btnSearch.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 244, 246);
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSearch.ForeColor = Color.FromArgb(17, 24, 39);
            btnSearch.Location = new Point(300, 13);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(76, 32);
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
            pnlRowActions.Controls.Add(btnApproveRequest);
            pnlRowActions.Controls.Add(btnPrintRequest);
            pnlRowActions.Controls.Add(btnRefresh);
            pnlRowActions.Location = new Point(564, 13);
            pnlRowActions.Name = "pnlRowActions";
            pnlRowActions.Size = new Size(590, 32);
            pnlRowActions.TabIndex = 3;
            pnlRowActions.WrapContents = false;

            // 
            // btnViewDetails
            // 
            btnViewDetails.BackColor = Color.White;
            btnViewDetails.Cursor = Cursors.Hand;
            btnViewDetails.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnViewDetails.FlatAppearance.BorderSize = 1;
            btnViewDetails.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 244, 246);
            btnViewDetails.FlatStyle = FlatStyle.Flat;
            btnViewDetails.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnViewDetails.ForeColor = Color.FromArgb(17, 24, 39);
            btnViewDetails.Margin = new Padding(0, 0, 8, 0);
            btnViewDetails.Name = "btnViewDetails";
            btnViewDetails.Size = new Size(100, 32);
            btnViewDetails.TabIndex = 4;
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
            btnEditRequest.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 244, 246);
            btnEditRequest.FlatStyle = FlatStyle.Flat;
            btnEditRequest.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEditRequest.ForeColor = Color.FromArgb(17, 24, 39);
            btnEditRequest.Margin = new Padding(0, 0, 8, 0);
            btnEditRequest.Name = "btnEditRequest";
            btnEditRequest.Size = new Size(116, 32);
            btnEditRequest.TabIndex = 5;
            btnEditRequest.Text = "Edit Remarks";
            btnEditRequest.UseVisualStyleBackColor = false;
            btnEditRequest.Click += btnEditRequest_Click;

            // 
            // btnApproveRequest
            // 
            btnApproveRequest.BackColor = Color.FromArgb(22, 163, 74);
            btnApproveRequest.Cursor = Cursors.Hand;
            btnApproveRequest.FlatAppearance.BorderSize = 0;
            btnApproveRequest.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            btnApproveRequest.FlatStyle = FlatStyle.Flat;
            btnApproveRequest.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnApproveRequest.ForeColor = Color.White;
            btnApproveRequest.Margin = new Padding(0, 0, 8, 0);
            btnApproveRequest.Name = "btnApproveRequest";
            btnApproveRequest.Size = new Size(132, 32);
            btnApproveRequest.TabIndex = 6;
            btnApproveRequest.Text = "Approve Request";
            btnApproveRequest.UseVisualStyleBackColor = false;
            btnApproveRequest.Click += btnApproveRequest_Click;

            // 
            // btnPrintRequest
            // 
            btnPrintRequest.BackColor = Color.White;
            btnPrintRequest.Cursor = Cursors.Hand;
            btnPrintRequest.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnPrintRequest.FlatAppearance.BorderSize = 1;
            btnPrintRequest.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 244, 246);
            btnPrintRequest.FlatStyle = FlatStyle.Flat;
            btnPrintRequest.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPrintRequest.ForeColor = Color.FromArgb(17, 24, 39);
            btnPrintRequest.Margin = new Padding(0, 0, 8, 0);
            btnPrintRequest.Name = "btnPrintRequest";
            btnPrintRequest.Size = new Size(106, 32);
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
            btnRefresh.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 244, 246);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.FromArgb(17, 24, 39);
            btnRefresh.Margin = new Padding(0);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(76, 32);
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
            pnlToolbarDivider.Size = new Size(1170, 1);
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
            pnlGridWrapper.Size = new Size(1170, 443);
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
            defaultCellStyle.SelectionBackColor = Color.FromArgb(243, 244, 246);
            defaultCellStyle.SelectionForeColor = Color.FromArgb(17, 24, 39);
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
            dgvPurchaseRequests.Size = new Size(1138, 415);
            dgvPurchaseRequests.TabIndex = 1;
            dgvPurchaseRequests.CellContentClick += dgvPurchaseRequests_CellContentClick;

            // 
            // PurchaseRequest
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            ClientSize = new Size(1220, 620);
            Controls.Add(pnlMainCanvas);
            Controls.Add(pnlPageHeader);
            MinimumSize = new Size(1060, 500);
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