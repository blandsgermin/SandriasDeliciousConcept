#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace SandriasDeliciousConcept.Purchasing
{
    partial class QuotationsForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlPageHeader;
        private Panel pnlBrandBadge;
        private Label lblBrandInitials;
        private Label lblPageTitle;
        private Label lblPageSubtitle;
        private Button btnNewQuotation;

        private Panel pnlMainCanvas;
        private Panel pnlTableCard;
        private Panel pnlToolbar;
        private Label label12;
        private TextBox txtSearch;
        private Button btnSearch;
        private FlowLayoutPanel pnlRowActions;
        private Button btnSelectSupplier;
        private Button btnViewDetails;
        private Button btnEditQuotation;
        private Button btnPrintQuotation;
        private Panel pnlToolbarDivider;
        private Panel pnlGridWrapper;
        private DataGridView dgvQuotations;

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
            btnNewQuotation = new Button();

            pnlMainCanvas = new Panel();
            pnlTableCard = new Panel();
            pnlToolbar = new Panel();
            label12 = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            pnlRowActions = new FlowLayoutPanel();
            btnSelectSupplier = new Button();
            btnViewDetails = new Button();
            btnEditQuotation = new Button();
            btnPrintQuotation = new Button();
            pnlToolbarDivider = new Panel();
            pnlGridWrapper = new Panel();
            dgvQuotations = new DataGridView();

            pnlPageHeader.SuspendLayout();
            pnlBrandBadge.SuspendLayout();
            pnlMainCanvas.SuspendLayout();
            pnlTableCard.SuspendLayout();
            pnlToolbar.SuspendLayout();
            pnlRowActions.SuspendLayout();
            pnlGridWrapper.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvQuotations).BeginInit();
            SuspendLayout();

            // 
            // pnlPageHeader
            // 
            pnlPageHeader.BackColor = Color.White;
            pnlPageHeader.Controls.Add(pnlBrandBadge);
            pnlPageHeader.Controls.Add(lblPageTitle);
            pnlPageHeader.Controls.Add(lblPageSubtitle);
            pnlPageHeader.Controls.Add(btnNewQuotation);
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
            lblPageTitle.Size = new Size(117, 28);
            lblPageTitle.TabIndex = 1;
            lblPageTitle.Text = "Quotations";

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
            lblPageSubtitle.Text = "Compare supplier price quotes and select vendors.";

            // 
            // btnNewQuotation
            // 
            btnNewQuotation.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNewQuotation.BackColor = Color.White;
            btnNewQuotation.Cursor = Cursors.Hand;
            btnNewQuotation.FlatAppearance.BorderColor = Color.FromArgb(17, 24, 39);
            btnNewQuotation.FlatAppearance.BorderSize = 2;
            btnNewQuotation.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnNewQuotation.FlatStyle = FlatStyle.Flat;
            btnNewQuotation.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNewQuotation.ForeColor = Color.FromArgb(17, 24, 39);
            btnNewQuotation.Location = new Point(994, 19);
            btnNewQuotation.Name = "btnNewQuotation";
            btnNewQuotation.Size = new Size(142, 38);
            btnNewQuotation.TabIndex = 3;
            btnNewQuotation.Text = "+ New Quotation";
            btnNewQuotation.UseVisualStyleBackColor = false;
            btnNewQuotation.Click += btnNewQuotation_Click;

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
            txtSearch.PlaceholderText = "Search quotations...";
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
            btnSearch.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSearch.ForeColor = Color.FromArgb(17, 24, 39);
            btnSearch.Location = new Point(302, 13);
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
            pnlRowActions.Controls.Add(btnSelectSupplier);
            pnlRowActions.Controls.Add(btnViewDetails);
            pnlRowActions.Controls.Add(btnEditQuotation);
            pnlRowActions.Controls.Add(btnPrintQuotation);
            pnlRowActions.Location = new Point(604, 12);
            pnlRowActions.Name = "pnlRowActions";
            pnlRowActions.Size = new Size(490, 34);
            pnlRowActions.TabIndex = 3;
            pnlRowActions.WrapContents = false;

            // 
            // btnSelectSupplier
            // 
            btnSelectSupplier.BackColor = Color.White;
            btnSelectSupplier.Cursor = Cursors.Hand;
            btnSelectSupplier.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnSelectSupplier.FlatAppearance.BorderSize = 1;
            btnSelectSupplier.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnSelectSupplier.FlatStyle = FlatStyle.Flat;
            btnSelectSupplier.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSelectSupplier.ForeColor = Color.FromArgb(17, 24, 39);
            btnSelectSupplier.Margin = new Padding(0, 0, 8, 0);
            btnSelectSupplier.Name = "btnSelectSupplier";
            btnSelectSupplier.Size = new Size(118, 34);
            btnSelectSupplier.TabIndex = 4;
            btnSelectSupplier.Text = "Select Supplier";
            btnSelectSupplier.UseVisualStyleBackColor = false;
            btnSelectSupplier.Click += btnSelectSupplier_Click;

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
            btnViewDetails.Size = new Size(104, 34);
            btnViewDetails.TabIndex = 5;
            btnViewDetails.Text = "View Details";
            btnViewDetails.UseVisualStyleBackColor = false;
            btnViewDetails.Click += btnViewDetails_Click;

            // 
            // btnEditQuotation
            // 
            btnEditQuotation.BackColor = Color.White;
            btnEditQuotation.Cursor = Cursors.Hand;
            btnEditQuotation.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnEditQuotation.FlatAppearance.BorderSize = 1;
            btnEditQuotation.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnEditQuotation.FlatStyle = FlatStyle.Flat;
            btnEditQuotation.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEditQuotation.ForeColor = Color.FromArgb(17, 24, 39);
            btnEditQuotation.Margin = new Padding(0, 0, 8, 0);
            btnEditQuotation.Name = "btnEditQuotation";
            btnEditQuotation.Size = new Size(118, 34);
            btnEditQuotation.TabIndex = 6;
            btnEditQuotation.Text = "Edit Quotation";
            btnEditQuotation.UseVisualStyleBackColor = false;
            btnEditQuotation.Click += btnEditQuotation_Click;

            // 
            // btnPrintQuotation
            // 
            btnPrintQuotation.BackColor = Color.White;
            btnPrintQuotation.Cursor = Cursors.Hand;
            btnPrintQuotation.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnPrintQuotation.FlatAppearance.BorderSize = 1;
            btnPrintQuotation.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnPrintQuotation.FlatStyle = FlatStyle.Flat;
            btnPrintQuotation.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnPrintQuotation.ForeColor = Color.FromArgb(17, 24, 39);
            btnPrintQuotation.Margin = new Padding(0);
            btnPrintQuotation.Name = "btnPrintQuotation";
            btnPrintQuotation.Size = new Size(126, 34);
            btnPrintQuotation.TabIndex = 7;
            btnPrintQuotation.Text = "Print Quotation";
            btnPrintQuotation.UseVisualStyleBackColor = false;
            btnPrintQuotation.Click += btnPrintQuotation_Click;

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
            pnlGridWrapper.Controls.Add(dgvQuotations);
            pnlGridWrapper.Dock = DockStyle.Fill;
            pnlGridWrapper.Location = new Point(0, 59);
            pnlGridWrapper.Name = "pnlGridWrapper";
            pnlGridWrapper.Padding = new Padding(16, 12, 16, 16);
            pnlGridWrapper.Size = new Size(1110, 439);
            pnlGridWrapper.TabIndex = 2;

            // 
            // dgvQuotations
            // 
            dgvQuotations.AllowUserToAddRows = false;
            dgvQuotations.AllowUserToDeleteRows = false;
            dgvQuotations.AllowUserToResizeRows = false;
            dgvQuotations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvQuotations.BackgroundColor = Color.White;
            dgvQuotations.BorderStyle = BorderStyle.None;
            dgvQuotations.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvQuotations.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = Color.FromArgb(249, 250, 251);
            headerStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            headerStyle.ForeColor = Color.FromArgb(107, 114, 128);
            headerStyle.Padding = new Padding(10, 0, 10, 0);
            headerStyle.SelectionBackColor = Color.FromArgb(249, 250, 251);
            headerStyle.SelectionForeColor = Color.FromArgb(107, 114, 128);
            headerStyle.WrapMode = DataGridViewTriState.True;
            dgvQuotations.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvQuotations.ColumnHeadersHeight = 40;
            dgvQuotations.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            defaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            defaultCellStyle.BackColor = Color.White;
            defaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            defaultCellStyle.ForeColor = Color.FromArgb(17, 24, 39);
            defaultCellStyle.Padding = new Padding(10, 0, 10, 0);
            defaultCellStyle.SelectionBackColor = Color.FromArgb(17, 24, 39);
            defaultCellStyle.SelectionForeColor = Color.White;
            defaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvQuotations.DefaultCellStyle = defaultCellStyle;
            alternatingCellStyle.BackColor = Color.FromArgb(252, 252, 253);
            dgvQuotations.AlternatingRowsDefaultCellStyle = alternatingCellStyle;
            dgvQuotations.Dock = DockStyle.Fill;
            dgvQuotations.EnableHeadersVisualStyles = false;
            dgvQuotations.GridColor = Color.FromArgb(243, 244, 246);
            dgvQuotations.Location = new Point(16, 12);
            dgvQuotations.MultiSelect = false;
            dgvQuotations.Name = "dgvQuotations";
            dgvQuotations.ReadOnly = true;
            dgvQuotations.RowHeadersVisible = false;
            dgvQuotations.RowTemplate.Height = 38;
            dgvQuotations.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvQuotations.Size = new Size(1078, 411);
            dgvQuotations.TabIndex = 1;

            // 
            // QuotationsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            ClientSize = new Size(1160, 620);
            Controls.Add(pnlMainCanvas);
            Controls.Add(pnlPageHeader);
            MinimumSize = new Size(980, 500);
            Name = "QuotationsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sandria's Commissary — Quotations";

            pnlPageHeader.ResumeLayout(false);
            pnlPageHeader.PerformLayout();
            pnlBrandBadge.ResumeLayout(false);
            pnlMainCanvas.ResumeLayout(false);
            pnlTableCard.ResumeLayout(false);
            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            pnlRowActions.ResumeLayout(false);
            pnlGridWrapper.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvQuotations).EndInit();
            ResumeLayout(false);
        }

        #endregion
    }
}