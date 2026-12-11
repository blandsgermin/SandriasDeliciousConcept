#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace SandriasDeliciousConcept.Purchasing
{
    partial class PurchaseOrderForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlPageHeader;
        private Panel pnlBrandBadge;
        private Label lblBrandInitials;
        private Label lblPageTitle;
        private Label lblPageSubtitle;
        private Button btnNewPurchaseOrder;

        private Panel pnlMainCanvas;
        private Panel pnlTableCard;
        private Panel pnlToolbar;
        private Label label12;
        private TextBox txtSearch;
        private Button btnSearch;
        private FlowLayoutPanel pnlRowActions;
        private Button btnSelectQuotation;
        private Button btnViewDetails;
        private Button btnEditPurchaseOrder;
        private Button btnPrintPurchaseOrder;
        private Panel pnlToolbarDivider;
        private Panel pnlGridWrapper;
        private DataGridView dgvPurchaseOrders;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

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
            btnNewPurchaseOrder = new Button();

            pnlMainCanvas = new Panel();
            pnlTableCard = new Panel();
            pnlToolbar = new Panel();
            label12 = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            pnlRowActions = new FlowLayoutPanel();
            btnSelectQuotation = new Button();
            btnViewDetails = new Button();
            btnEditPurchaseOrder = new Button();
            btnPrintPurchaseOrder = new Button();
            pnlToolbarDivider = new Panel();
            pnlGridWrapper = new Panel();
            dgvPurchaseOrders = new DataGridView();

            pnlPageHeader.SuspendLayout();
            pnlBrandBadge.SuspendLayout();
            pnlMainCanvas.SuspendLayout();
            pnlTableCard.SuspendLayout();
            pnlToolbar.SuspendLayout();
            pnlRowActions.SuspendLayout();
            pnlGridWrapper.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPurchaseOrders).BeginInit();
            SuspendLayout();

            // 
            // pnlPageHeader
            // 
            pnlPageHeader.BackColor = Color.White;
            pnlPageHeader.Controls.Add(pnlBrandBadge);
            pnlPageHeader.Controls.Add(lblPageTitle);
            pnlPageHeader.Controls.Add(lblPageSubtitle);
            pnlPageHeader.Controls.Add(btnNewPurchaseOrder);
            pnlPageHeader.Dock = DockStyle.Top;
            pnlPageHeader.Location = new Point(0, 0);
            pnlPageHeader.Name = "pnlPageHeader";
            pnlPageHeader.Size = new Size(1200, 76);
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
            lblPageTitle.Size = new Size(167, 28);
            lblPageTitle.TabIndex = 1;
            lblPageTitle.Text = "Purchase Orders";

            // 
            // lblPageSubtitle
            // 
            lblPageSubtitle.AutoSize = true;
            lblPageSubtitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblPageSubtitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblPageSubtitle.Location = new Point(77, 43);
            lblPageSubtitle.Name = "lblPageSubtitle";
            lblPageSubtitle.Size = new Size(292, 15);
            lblPageSubtitle.TabIndex = 2;
            lblPageSubtitle.Text = "Issue, review, edit, and print supplier purchase orders.";

            // 
            // btnNewPurchaseOrder
            // 
            btnNewPurchaseOrder.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNewPurchaseOrder.BackColor = Color.White;
            btnNewPurchaseOrder.Cursor = Cursors.Hand;
            btnNewPurchaseOrder.FlatAppearance.BorderColor = Color.FromArgb(17, 24, 39);
            btnNewPurchaseOrder.FlatAppearance.BorderSize = 2;
            btnNewPurchaseOrder.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnNewPurchaseOrder.FlatStyle = FlatStyle.Flat;
            btnNewPurchaseOrder.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNewPurchaseOrder.ForeColor = Color.FromArgb(17, 24, 39);
            btnNewPurchaseOrder.Location = new Point(1002, 19);
            btnNewPurchaseOrder.Name = "btnNewPurchaseOrder";
            btnNewPurchaseOrder.Size = new Size(174, 38);
            btnNewPurchaseOrder.TabIndex = 3;
            btnNewPurchaseOrder.Text = "+ New Purchase Order";
            btnNewPurchaseOrder.UseVisualStyleBackColor = false;
            btnNewPurchaseOrder.Click += btnNewPurchaseOrder_Click;

            // 
            // pnlMainCanvas
            // 
            pnlMainCanvas.BackColor = Color.FromArgb(243, 244, 246);
            pnlMainCanvas.Controls.Add(pnlTableCard);
            pnlMainCanvas.Dock = DockStyle.Fill;
            pnlMainCanvas.Location = new Point(0, 76);
            pnlMainCanvas.Name = "pnlMainCanvas";
            pnlMainCanvas.Padding = new Padding(24, 20, 24, 24);
            pnlMainCanvas.Size = new Size(1200, 544);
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
            pnlTableCard.Size = new Size(1152, 500);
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
            pnlToolbar.Size = new Size(1150, 58);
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
            txtSearch.PlaceholderText = "Search purchase orders...";
            txtSearch.Size = new Size(210, 24);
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
            btnSearch.Location = new Point(292, 13);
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
            pnlRowActions.Controls.Add(btnSelectQuotation);
            pnlRowActions.Controls.Add(btnViewDetails);
            pnlRowActions.Controls.Add(btnEditPurchaseOrder);
            pnlRowActions.Controls.Add(btnPrintPurchaseOrder);
            pnlRowActions.Location = new Point(576, 12);
            pnlRowActions.Name = "pnlRowActions";
            pnlRowActions.Size = new Size(558, 34);
            pnlRowActions.TabIndex = 3;
            pnlRowActions.WrapContents = false;

            // 
            // btnSelectQuotation
            // 
            btnSelectQuotation.BackColor = Color.White;
            btnSelectQuotation.Cursor = Cursors.Hand;
            btnSelectQuotation.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnSelectQuotation.FlatAppearance.BorderSize = 1;
            btnSelectQuotation.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnSelectQuotation.FlatStyle = FlatStyle.Flat;
            btnSelectQuotation.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSelectQuotation.ForeColor = Color.FromArgb(17, 24, 39);
            btnSelectQuotation.Margin = new Padding(0, 0, 8, 0);
            btnSelectQuotation.Name = "btnSelectQuotation";
            btnSelectQuotation.Size = new Size(126, 34);
            btnSelectQuotation.TabIndex = 4;
            btnSelectQuotation.Text = "Select Quotation";
            btnSelectQuotation.UseVisualStyleBackColor = false;
            btnSelectQuotation.Click += btnSelectQuotation_Click;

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
            btnViewDetails.Size = new Size(102, 34);
            btnViewDetails.TabIndex = 5;
            btnViewDetails.Text = "View Details";
            btnViewDetails.UseVisualStyleBackColor = false;
            btnViewDetails.Click += btnViewDetails_Click;

            // 
            // btnEditPurchaseOrder
            // 
            btnEditPurchaseOrder.BackColor = Color.White;
            btnEditPurchaseOrder.Cursor = Cursors.Hand;
            btnEditPurchaseOrder.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnEditPurchaseOrder.FlatAppearance.BorderSize = 1;
            btnEditPurchaseOrder.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnEditPurchaseOrder.FlatStyle = FlatStyle.Flat;
            btnEditPurchaseOrder.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEditPurchaseOrder.ForeColor = Color.FromArgb(17, 24, 39);
            btnEditPurchaseOrder.Margin = new Padding(0, 0, 8, 0);
            btnEditPurchaseOrder.Name = "btnEditPurchaseOrder";
            btnEditPurchaseOrder.Size = new Size(148, 34);
            btnEditPurchaseOrder.TabIndex = 6;
            btnEditPurchaseOrder.Text = "Edit Purchase Order";
            btnEditPurchaseOrder.UseVisualStyleBackColor = false;
            btnEditPurchaseOrder.Click += btnEditPurchaseOrder_Click;

            // 
            // btnPrintPurchaseOrder
            // 
            btnPrintPurchaseOrder.BackColor = Color.White;
            btnPrintPurchaseOrder.Cursor = Cursors.Hand;
            btnPrintPurchaseOrder.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnPrintPurchaseOrder.FlatAppearance.BorderSize = 1;
            btnPrintPurchaseOrder.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnPrintPurchaseOrder.FlatStyle = FlatStyle.Flat;
            btnPrintPurchaseOrder.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPrintPurchaseOrder.ForeColor = Color.FromArgb(17, 24, 39);
            btnPrintPurchaseOrder.Margin = new Padding(0);
            btnPrintPurchaseOrder.Name = "btnPrintPurchaseOrder";
            btnPrintPurchaseOrder.Size = new Size(158, 34);
            btnPrintPurchaseOrder.TabIndex = 7;
            btnPrintPurchaseOrder.Text = "Print Purchase Order";
            btnPrintPurchaseOrder.UseVisualStyleBackColor = false;
            btnPrintPurchaseOrder.Click += btnPrintPurchaseOrder_Click;

            // 
            // pnlToolbarDivider
            // 
            pnlToolbarDivider.BackColor = Color.FromArgb(229, 231, 235);
            pnlToolbarDivider.Dock = DockStyle.Top;
            pnlToolbarDivider.Location = new Point(0, 58);
            pnlToolbarDivider.Name = "pnlToolbarDivider";
            pnlToolbarDivider.Size = new Size(1150, 1);
            pnlToolbarDivider.TabIndex = 1;

            // 
            // pnlGridWrapper
            // 
            pnlGridWrapper.BackColor = Color.White;
            pnlGridWrapper.Controls.Add(dgvPurchaseOrders);
            pnlGridWrapper.Dock = DockStyle.Fill;
            pnlGridWrapper.Location = new Point(0, 59);
            pnlGridWrapper.Name = "pnlGridWrapper";
            pnlGridWrapper.Padding = new Padding(16, 12, 16, 16);
            pnlGridWrapper.Size = new Size(1150, 439);
            pnlGridWrapper.TabIndex = 2;

            // 
            // dgvPurchaseOrders
            // 
            dgvPurchaseOrders.AllowUserToAddRows = false;
            dgvPurchaseOrders.AllowUserToDeleteRows = false;
            dgvPurchaseOrders.AllowUserToResizeRows = false;
            dgvPurchaseOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPurchaseOrders.BackgroundColor = Color.White;
            dgvPurchaseOrders.BorderStyle = BorderStyle.None;
            dgvPurchaseOrders.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvPurchaseOrders.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = Color.FromArgb(249, 250, 251);
            headerStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            headerStyle.ForeColor = Color.FromArgb(107, 114, 128);
            headerStyle.Padding = new Padding(10, 0, 10, 0);
            headerStyle.SelectionBackColor = Color.FromArgb(249, 250, 251);
            headerStyle.SelectionForeColor = Color.FromArgb(107, 114, 128);
            headerStyle.WrapMode = DataGridViewTriState.True;
            dgvPurchaseOrders.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvPurchaseOrders.ColumnHeadersHeight = 40;
            dgvPurchaseOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            defaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            defaultCellStyle.BackColor = Color.White;
            defaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            defaultCellStyle.ForeColor = Color.FromArgb(17, 24, 39);
            defaultCellStyle.Padding = new Padding(10, 0, 10, 0);
            defaultCellStyle.SelectionBackColor = Color.FromArgb(17, 24, 39);
            defaultCellStyle.SelectionForeColor = Color.White;
            defaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvPurchaseOrders.DefaultCellStyle = defaultCellStyle;
            alternatingCellStyle.BackColor = Color.FromArgb(252, 252, 253);
            dgvPurchaseOrders.AlternatingRowsDefaultCellStyle = alternatingCellStyle;
            dgvPurchaseOrders.Dock = DockStyle.Fill;
            dgvPurchaseOrders.EnableHeadersVisualStyles = false;
            dgvPurchaseOrders.GridColor = Color.FromArgb(243, 244, 246);
            dgvPurchaseOrders.Location = new Point(16, 12);
            dgvPurchaseOrders.MultiSelect = false;
            dgvPurchaseOrders.Name = "dgvPurchaseOrders";
            dgvPurchaseOrders.ReadOnly = true;
            dgvPurchaseOrders.RowHeadersVisible = false;
            dgvPurchaseOrders.RowTemplate.Height = 38;
            dgvPurchaseOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPurchaseOrders.Size = new Size(1118, 411);
            dgvPurchaseOrders.TabIndex = 1;

            // 
            // PurchaseOrderForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            ClientSize = new Size(1200, 620);
            Controls.Add(pnlMainCanvas);
            Controls.Add(pnlPageHeader);
            MinimumSize = new Size(1020, 500);
            Name = "PurchaseOrderForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sandria's Commissary — Purchase Orders";

            pnlPageHeader.ResumeLayout(false);
            pnlPageHeader.PerformLayout();
            pnlBrandBadge.ResumeLayout(false);
            pnlMainCanvas.ResumeLayout(false);
            pnlTableCard.ResumeLayout(false);
            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            pnlRowActions.ResumeLayout(false);
            pnlGridWrapper.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPurchaseOrders).EndInit();
            ResumeLayout(false);
        }

        #endregion
    }
}