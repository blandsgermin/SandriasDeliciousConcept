#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace SandriasDeliciousConcept.Purchasing
{
    partial class PurchasingDashboard : Form
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlPageHeader;
        private Panel pnlBrandBadge;
        private Label lblBrandInitials;
        private Label lblPageTitle;
        private Label lblPageSubtitle;
        private System.Windows.Forms.Button btnPurchaseRequests;
        private System.Windows.Forms.Button btnPurchaseOrders;

        private Panel pnlMainCanvas;
        private Panel pnlTableCard;
        private Panel pnlToolbar;
        private System.Windows.Forms.Label lblView;
        private System.Windows.Forms.ComboBox cboView;
        private FlowLayoutPanel pnlNavButtons;
        private System.Windows.Forms.Button btnSuppliers;
        private System.Windows.Forms.Button btnQuotations;
        private System.Windows.Forms.Button btnPurchaseHistory;
        private System.Windows.Forms.Button btnRefresh;
        private Panel pnlToolbarDivider;
        private Panel pnlGridWrapper;
        private System.Windows.Forms.DataGridView dgvRequisitionMonitoring;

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
            btnPurchaseRequests = new Button();
            btnPurchaseOrders = new Button();

            pnlMainCanvas = new Panel();
            pnlTableCard = new Panel();
            pnlToolbar = new Panel();
            lblView = new Label();
            cboView = new ComboBox();
            pnlNavButtons = new FlowLayoutPanel();
            btnSuppliers = new Button();
            btnQuotations = new Button();
            btnPurchaseHistory = new Button();
            btnRefresh = new Button();
            pnlToolbarDivider = new Panel();
            pnlGridWrapper = new Panel();
            dgvRequisitionMonitoring = new DataGridView();

            pnlPageHeader.SuspendLayout();
            pnlBrandBadge.SuspendLayout();
            pnlMainCanvas.SuspendLayout();
            pnlTableCard.SuspendLayout();
            pnlToolbar.SuspendLayout();
            pnlNavButtons.SuspendLayout();
            pnlGridWrapper.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRequisitionMonitoring).BeginInit();
            SuspendLayout();

            // 
            // pnlPageHeader
            // 
            pnlPageHeader.BackColor = Color.White;
            pnlPageHeader.Controls.Add(pnlBrandBadge);
            pnlPageHeader.Controls.Add(lblPageTitle);
            pnlPageHeader.Controls.Add(lblPageSubtitle);
            pnlPageHeader.Controls.Add(btnPurchaseRequests);
            pnlPageHeader.Controls.Add(btnPurchaseOrders);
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
            lblPageTitle.Size = new Size(116, 28);
            lblPageTitle.TabIndex = 1;
            lblPageTitle.Text = "Purchasing";

            // 
            // lblPageSubtitle
            // 
            lblPageSubtitle.AutoSize = true;
            lblPageSubtitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblPageSubtitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblPageSubtitle.Location = new Point(77, 43);
            lblPageSubtitle.Name = "lblPageSubtitle";
            lblPageSubtitle.Size = new Size(321, 15);
            lblPageSubtitle.TabIndex = 2;
            lblPageSubtitle.Text = "Monitor approved requisitions, requests, quotations, and orders.";

            // 
            // btnPurchaseRequests
            // 
            btnPurchaseRequests.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPurchaseRequests.BackColor = Color.White;
            btnPurchaseRequests.Cursor = Cursors.Hand;
            btnPurchaseRequests.FlatAppearance.BorderColor = Color.FromArgb(17, 24, 39);
            btnPurchaseRequests.FlatAppearance.BorderSize = 2;
            btnPurchaseRequests.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnPurchaseRequests.FlatStyle = FlatStyle.Flat;
            btnPurchaseRequests.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPurchaseRequests.ForeColor = Color.FromArgb(17, 24, 39);
            btnPurchaseRequests.Location = new Point(844, 19);
            btnPurchaseRequests.Name = "btnPurchaseRequests";
            btnPurchaseRequests.Size = new Size(142, 38);
            btnPurchaseRequests.TabIndex = 3;
            btnPurchaseRequests.Text = "Purchase Request";
            btnPurchaseRequests.UseVisualStyleBackColor = false;
            btnPurchaseRequests.Click += btnPurchaseRequests_Click;

            // 
            // btnPurchaseOrders
            // 
            btnPurchaseOrders.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPurchaseOrders.BackColor = Color.White;
            btnPurchaseOrders.Cursor = Cursors.Hand;
            btnPurchaseOrders.FlatAppearance.BorderColor = Color.FromArgb(17, 24, 39);
            btnPurchaseOrders.FlatAppearance.BorderSize = 2;
            btnPurchaseOrders.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnPurchaseOrders.FlatStyle = FlatStyle.Flat;
            btnPurchaseOrders.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPurchaseOrders.ForeColor = Color.FromArgb(17, 24, 39);
            btnPurchaseOrders.Location = new Point(996, 19);
            btnPurchaseOrders.Name = "btnPurchaseOrders";
            btnPurchaseOrders.Size = new Size(140, 38);
            btnPurchaseOrders.TabIndex = 5;
            btnPurchaseOrders.Text = "Purchase Order";
            btnPurchaseOrders.UseVisualStyleBackColor = false;
            btnPurchaseOrders.Click += btnPurchaseOrders_Click;

            // 
            // pnlMainCanvas
            // 
            pnlMainCanvas.BackColor = Color.FromArgb(243, 244, 246);
            pnlMainCanvas.Controls.Add(pnlTableCard);
            pnlMainCanvas.Dock = DockStyle.Fill;
            pnlMainCanvas.Location = new Point(0, 76);
            pnlMainCanvas.Name = "pnlMainCanvas";
            pnlMainCanvas.Padding = new Padding(24, 20, 24, 24);
            pnlMainCanvas.Size = new Size(1160, 544);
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
            pnlTableCard.Size = new Size(1112, 500);
            pnlTableCard.TabIndex = 0;

            // 
            // pnlToolbar
            // 
            pnlToolbar.BackColor = Color.White;
            pnlToolbar.Controls.Add(lblView);
            pnlToolbar.Controls.Add(cboView);
            pnlToolbar.Controls.Add(pnlNavButtons);
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Location = new Point(0, 0);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Size = new Size(1110, 58);
            pnlToolbar.TabIndex = 0;

            // 
            // lblView
            // 
            lblView.AutoSize = true;
            lblView.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblView.ForeColor = Color.FromArgb(55, 65, 81);
            lblView.Location = new Point(20, 21);
            lblView.Name = "lblView";
            lblView.Size = new Size(38, 15);
            lblView.TabIndex = 0;
            lblView.Text = "View:";

            // 
            // cboView
            // 
            cboView.BackColor = Color.FromArgb(249, 250, 251);
            cboView.DropDownStyle = ComboBoxStyle.DropDownList;
            cboView.FlatStyle = FlatStyle.Flat;
            cboView.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            cboView.ForeColor = Color.FromArgb(17, 24, 39);
            cboView.Location = new Point(66, 17);
            cboView.Name = "cboView";
            cboView.Size = new Size(190, 24);
            cboView.TabIndex = 1;
            cboView.SelectedIndexChanged += cboView_SelectedIndexChanged;

            // 
            // pnlNavButtons
            // 
            pnlNavButtons.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlNavButtons.AutoSize = true;
            pnlNavButtons.Controls.Add(btnSuppliers);
            pnlNavButtons.Controls.Add(btnQuotations);
            pnlNavButtons.Controls.Add(btnPurchaseHistory);
            pnlNavButtons.Controls.Add(btnRefresh);
            pnlNavButtons.Location = new Point(656, 12);
            pnlNavButtons.Name = "pnlNavButtons";
            pnlNavButtons.Size = new Size(438, 34);
            pnlNavButtons.TabIndex = 2;
            pnlNavButtons.WrapContents = false;

            // 
            // btnSuppliers
            // 
            btnSuppliers.BackColor = Color.White;
            btnSuppliers.Cursor = Cursors.Hand;
            btnSuppliers.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnSuppliers.FlatAppearance.BorderSize = 1;
            btnSuppliers.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnSuppliers.FlatStyle = FlatStyle.Flat;
            btnSuppliers.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSuppliers.ForeColor = Color.FromArgb(17, 24, 39);
            btnSuppliers.Margin = new Padding(0, 0, 8, 0);
            btnSuppliers.Name = "btnSuppliers";
            btnSuppliers.Size = new Size(92, 34);
            btnSuppliers.TabIndex = 2;
            btnSuppliers.Text = "Suppliers";
            btnSuppliers.UseVisualStyleBackColor = false;
            btnSuppliers.Click += btnSuppliers_Click;

            // 
            // btnQuotations
            // 
            btnQuotations.BackColor = Color.White;
            btnQuotations.Cursor = Cursors.Hand;
            btnQuotations.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnQuotations.FlatAppearance.BorderSize = 1;
            btnQuotations.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnQuotations.FlatStyle = FlatStyle.Flat;
            btnQuotations.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnQuotations.ForeColor = Color.FromArgb(17, 24, 39);
            btnQuotations.Margin = new Padding(0, 0, 8, 0);
            btnQuotations.Name = "btnQuotations";
            btnQuotations.Size = new Size(98, 34);
            btnQuotations.TabIndex = 4;
            btnQuotations.Text = "Quotations";
            btnQuotations.UseVisualStyleBackColor = false;
            btnQuotations.Click += btnQuotations_Click;

            // 
            // btnPurchaseHistory
            // 
            btnPurchaseHistory.BackColor = Color.White;
            btnPurchaseHistory.Cursor = Cursors.Hand;
            btnPurchaseHistory.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnPurchaseHistory.FlatAppearance.BorderSize = 1;
            btnPurchaseHistory.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnPurchaseHistory.FlatStyle = FlatStyle.Flat;
            btnPurchaseHistory.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPurchaseHistory.ForeColor = Color.FromArgb(17, 24, 39);
            btnPurchaseHistory.Margin = new Padding(0, 0, 8, 0);
            btnPurchaseHistory.Name = "btnPurchaseHistory";
            btnPurchaseHistory.Size = new Size(134, 34);
            btnPurchaseHistory.TabIndex = 6;
            btnPurchaseHistory.Text = "Purchase History";
            btnPurchaseHistory.UseVisualStyleBackColor = false;
            btnPurchaseHistory.Click += btnPurchaseHistory_Click;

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
            btnRefresh.TabIndex = 7;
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
            pnlGridWrapper.Controls.Add(dgvRequisitionMonitoring);
            pnlGridWrapper.Dock = DockStyle.Fill;
            pnlGridWrapper.Location = new Point(0, 59);
            pnlGridWrapper.Name = "pnlGridWrapper";
            pnlGridWrapper.Padding = new Padding(16, 12, 16, 16);
            pnlGridWrapper.Size = new Size(1110, 439);
            pnlGridWrapper.TabIndex = 2;

            // 
            // dgvRequisitionMonitoring
            // 
            dgvRequisitionMonitoring.AllowUserToAddRows = false;
            dgvRequisitionMonitoring.AllowUserToDeleteRows = false;
            dgvRequisitionMonitoring.AllowUserToResizeRows = false;
            dgvRequisitionMonitoring.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRequisitionMonitoring.BackgroundColor = Color.White;
            dgvRequisitionMonitoring.BorderStyle = BorderStyle.None;
            dgvRequisitionMonitoring.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvRequisitionMonitoring.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = Color.FromArgb(249, 250, 251);
            headerStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            headerStyle.ForeColor = Color.FromArgb(107, 114, 128);
            headerStyle.Padding = new Padding(10, 0, 10, 0);
            headerStyle.SelectionBackColor = Color.FromArgb(249, 250, 251);
            headerStyle.SelectionForeColor = Color.FromArgb(107, 114, 128);
            headerStyle.WrapMode = DataGridViewTriState.True;
            dgvRequisitionMonitoring.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvRequisitionMonitoring.ColumnHeadersHeight = 40;
            dgvRequisitionMonitoring.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            defaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            defaultCellStyle.BackColor = Color.White;
            defaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            defaultCellStyle.ForeColor = Color.FromArgb(17, 24, 39);
            defaultCellStyle.Padding = new Padding(10, 0, 10, 0);
            defaultCellStyle.SelectionBackColor = Color.FromArgb(17, 24, 39);
            defaultCellStyle.SelectionForeColor = Color.White;
            defaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvRequisitionMonitoring.DefaultCellStyle = defaultCellStyle;
            alternatingCellStyle.BackColor = Color.FromArgb(252, 252, 253);
            dgvRequisitionMonitoring.AlternatingRowsDefaultCellStyle = alternatingCellStyle;
            dgvRequisitionMonitoring.Dock = DockStyle.Fill;
            dgvRequisitionMonitoring.EnableHeadersVisualStyles = false;
            dgvRequisitionMonitoring.GridColor = Color.FromArgb(243, 244, 246);
            dgvRequisitionMonitoring.Location = new Point(16, 12);
            dgvRequisitionMonitoring.MultiSelect = false;
            dgvRequisitionMonitoring.Name = "dgvRequisitionMonitoring";
            dgvRequisitionMonitoring.ReadOnly = true;
            dgvRequisitionMonitoring.RowHeadersVisible = false;
            dgvRequisitionMonitoring.RowTemplate.Height = 38;
            dgvRequisitionMonitoring.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRequisitionMonitoring.Size = new Size(1078, 411);
            dgvRequisitionMonitoring.TabIndex = 1;

            // 
            // PurchasingDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            ClientSize = new Size(1160, 620);
            Controls.Add(pnlMainCanvas);
            Controls.Add(pnlPageHeader);
            MinimumSize = new Size(980, 500);
            Name = "PurchasingDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sandria's Commissary — Purchasing";

            pnlPageHeader.ResumeLayout(false);
            pnlPageHeader.PerformLayout();
            pnlBrandBadge.ResumeLayout(false);
            pnlMainCanvas.ResumeLayout(false);
            pnlTableCard.ResumeLayout(false);
            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            pnlNavButtons.ResumeLayout(false);
            pnlGridWrapper.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRequisitionMonitoring).EndInit();
            ResumeLayout(false);
        }

        #endregion
    }
}