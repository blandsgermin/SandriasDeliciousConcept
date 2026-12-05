using System.Drawing;
using System.Windows.Forms;

namespace SandriasDeliciousConcept.Purchasing
{
    partial class PurchaseHistoryForm
    {
        private System.ComponentModel.IContainer components = null;

        private FlowLayoutPanel pnlTop;
        private Label lblSearch;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnViewDetails;
        private Button btnPrintHistory;
        private Button btnExportHistory;
        private Button btnRefresh;
        private DataGridView dgvPurchaseHistory;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlTop = new FlowLayoutPanel();
            lblSearch = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnViewDetails = new Button();
            btnPrintHistory = new Button();
            btnExportHistory = new Button();
            btnRefresh = new Button();
            dgvPurchaseHistory = new DataGridView();

            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPurchaseHistory).BeginInit();
            SuspendLayout();

            // 
            // pnlTop
            // 
            pnlTop.AutoSize = true;
            pnlTop.Controls.Add(lblSearch);
            pnlTop.Controls.Add(txtSearch);
            pnlTop.Controls.Add(btnSearch);
            pnlTop.Controls.Add(btnViewDetails);
            pnlTop.Controls.Add(btnPrintHistory);
            pnlTop.Controls.Add(btnExportHistory);
            pnlTop.Controls.Add(btnRefresh);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Padding = new Padding(8);
            pnlTop.Size = new Size(1050, 46);
            pnlTop.TabIndex = 0;

            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Margin = new Padding(0, 7, 4, 0);
            lblSearch.Name = "lblSearch";
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Search:";

            // 
            // txtSearch
            // 
            txtSearch.Margin = new Padding(3, 4, 4, 3);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search purchase history...";
            txtSearch.Size = new Size(210, 23);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;

            // 
            // btnSearch
            // 
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 27);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;

            // 
            // btnViewDetails
            // 
            btnViewDetails.Name = "btnViewDetails";
            btnViewDetails.Size = new Size(90, 27);
            btnViewDetails.TabIndex = 3;
            btnViewDetails.Text = "View Details";
            btnViewDetails.UseVisualStyleBackColor = true;
            btnViewDetails.Click += btnViewDetails_Click;

            // 
            // btnPrintHistory
            // 
            btnPrintHistory.Name = "btnPrintHistory";
            btnPrintHistory.Size = new Size(95, 27);
            btnPrintHistory.TabIndex = 4;
            btnPrintHistory.Text = "Print History";
            btnPrintHistory.UseVisualStyleBackColor = true;
            btnPrintHistory.Click += btnPrintHistory_Click;

            // 
            // btnExportHistory
            // 
            btnExportHistory.Name = "btnExportHistory";
            btnExportHistory.Size = new Size(105, 27);
            btnExportHistory.TabIndex = 5;
            btnExportHistory.Text = "Export History";
            btnExportHistory.UseVisualStyleBackColor = true;
            btnExportHistory.Click += btnExportHistory_Click;

            // 
            // btnRefresh
            // 
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(75, 27);
            btnRefresh.TabIndex = 6;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;

            // 
            // dgvPurchaseHistory
            // 
            dgvPurchaseHistory.AllowUserToAddRows = false;
            dgvPurchaseHistory.AllowUserToDeleteRows = false;
            dgvPurchaseHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPurchaseHistory.Dock = DockStyle.Fill;
            dgvPurchaseHistory.Location = new Point(0, 46);
            dgvPurchaseHistory.MultiSelect = false;
            dgvPurchaseHistory.Name = "dgvPurchaseHistory";
            dgvPurchaseHistory.ReadOnly = true;
            dgvPurchaseHistory.RowHeadersVisible = false;
            dgvPurchaseHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPurchaseHistory.Size = new Size(1050, 554);
            dgvPurchaseHistory.TabIndex = 1;

            // 
            // PurchaseHistoryForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1050, 600);
            Controls.Add(dgvPurchaseHistory);
            Controls.Add(pnlTop);
            MinimumSize = new Size(920, 480);
            Name = "PurchaseHistoryForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Purchase History";

            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPurchaseHistory).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}