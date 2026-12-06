using System.Drawing;
using System.Windows.Forms;

namespace SandriasDeliciousConcept.Purchasing
{
    partial class PurchaseRequest
    {
        private System.ComponentModel.IContainer components = null;

        private FlowLayoutPanel pnlTop;
        private Label label12;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnNewRequest;
        private Button btnLoadRequisition;
        private Button btnViewDetails;
        private Button btnEditRequest;
        private Button btnPrintRequest;
        private Button btnRefresh;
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
            pnlTop = new FlowLayoutPanel();
            label12 = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnNewRequest = new Button();
            btnLoadRequisition = new Button();
            btnViewDetails = new Button();
            btnEditRequest = new Button();
            btnPrintRequest = new Button();
            btnRefresh = new Button();
            dgvPurchaseRequests = new DataGridView();
            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPurchaseRequests).BeginInit();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.AutoSize = true;
            pnlTop.Controls.Add(label12);
            pnlTop.Controls.Add(txtSearch);
            pnlTop.Controls.Add(btnSearch);
            pnlTop.Controls.Add(btnNewRequest);
            pnlTop.Controls.Add(btnLoadRequisition);
            pnlTop.Controls.Add(btnViewDetails);
            pnlTop.Controls.Add(btnEditRequest);
            pnlTop.Controls.Add(btnPrintRequest);
            pnlTop.Controls.Add(btnRefresh);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Margin = new Padding(3, 4, 3, 4);
            pnlTop.Name = "pnlTop";
            pnlTop.Padding = new Padding(9, 11, 9, 11);
            pnlTop.Size = new Size(1257, 66);
            pnlTop.TabIndex = 0;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(9, 20);
            label12.Margin = new Padding(0, 9, 5, 0);
            label12.Name = "label12";
            label12.Size = new Size(56, 20);
            label12.TabIndex = 0;
            label12.Text = "Search:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(73, 16);
            txtSearch.Margin = new Padding(3, 5, 5, 4);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search purchase requests...";
            txtSearch.Size = new Size(228, 27);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(309, 15);
            btnSearch.Margin = new Padding(3, 4, 3, 4);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(86, 36);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnNewRequest
            // 
            btnNewRequest.Location = new Point(401, 15);
            btnNewRequest.Margin = new Padding(3, 4, 3, 4);
            btnNewRequest.Name = "btnNewRequest";
            btnNewRequest.Size = new Size(120, 36);
            btnNewRequest.TabIndex = 3;
            btnNewRequest.Text = "New Request";
            btnNewRequest.UseVisualStyleBackColor = true;
            btnNewRequest.Click += btnNewRequest_Click;
            // 
            // btnLoadRequisition
            // 
            btnLoadRequisition.Location = new Point(527, 15);
            btnLoadRequisition.Margin = new Padding(3, 4, 3, 4);
            btnLoadRequisition.Name = "btnLoadRequisition";
            btnLoadRequisition.RightToLeft = RightToLeft.Yes;
            btnLoadRequisition.Size = new Size(131, 36);
            btnLoadRequisition.TabIndex = 4;
            btnLoadRequisition.Text = "Load Shortages";
            btnLoadRequisition.UseVisualStyleBackColor = true;
            btnLoadRequisition.Click += btnLoadRequisition_Click;
            // 
            // btnViewDetails
            // 
            btnViewDetails.Location = new Point(664, 15);
            btnViewDetails.Margin = new Padding(3, 4, 3, 4);
            btnViewDetails.Name = "btnViewDetails";
            btnViewDetails.Size = new Size(103, 36);
            btnViewDetails.TabIndex = 5;
            btnViewDetails.Text = "View Details";
            btnViewDetails.UseVisualStyleBackColor = true;
            btnViewDetails.Click += btnViewDetails_Click;
            // 
            // btnEditRequest
            // 
            btnEditRequest.Location = new Point(773, 15);
            btnEditRequest.Margin = new Padding(3, 4, 3, 4);
            btnEditRequest.Name = "btnEditRequest";
            btnEditRequest.Size = new Size(109, 36);
            btnEditRequest.TabIndex = 6;
            btnEditRequest.Text = "Edit Request";
            btnEditRequest.UseVisualStyleBackColor = true;
            btnEditRequest.Click += btnEditRequest_Click;
            // 
            // btnPrintRequest
            // 
            btnPrintRequest.Location = new Point(888, 15);
            btnPrintRequest.Margin = new Padding(3, 4, 3, 4);
            btnPrintRequest.Name = "btnPrintRequest";
            btnPrintRequest.Size = new Size(109, 36);
            btnPrintRequest.TabIndex = 7;
            btnPrintRequest.Text = "Print Request";
            btnPrintRequest.UseVisualStyleBackColor = true;
            btnPrintRequest.Click += btnPrintRequest_Click;
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(1003, 15);
            btnRefresh.Margin = new Padding(3, 4, 3, 4);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(86, 36);
            btnRefresh.TabIndex = 8;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // dgvPurchaseRequests
            // 
            dgvPurchaseRequests.AllowUserToAddRows = false;
            dgvPurchaseRequests.AllowUserToDeleteRows = false;
            dgvPurchaseRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPurchaseRequests.ColumnHeadersHeight = 29;
            dgvPurchaseRequests.Dock = DockStyle.Fill;
            dgvPurchaseRequests.Location = new Point(0, 66);
            dgvPurchaseRequests.Margin = new Padding(3, 4, 3, 4);
            dgvPurchaseRequests.MultiSelect = false;
            dgvPurchaseRequests.Name = "dgvPurchaseRequests";
            dgvPurchaseRequests.ReadOnly = true;
            dgvPurchaseRequests.RowHeadersVisible = false;
            dgvPurchaseRequests.RowHeadersWidth = 51;
            dgvPurchaseRequests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPurchaseRequests.Size = new Size(1257, 734);
            dgvPurchaseRequests.TabIndex = 1;
            dgvPurchaseRequests.CellContentClick += dgvPurchaseRequests_CellContentClick;
            // 
            // PurchaseRequest
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1257, 800);
            Controls.Add(dgvPurchaseRequests);
            Controls.Add(pnlTop);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1083, 624);
            Name = "PurchaseRequest";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Purchase Request";
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPurchaseRequests).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}