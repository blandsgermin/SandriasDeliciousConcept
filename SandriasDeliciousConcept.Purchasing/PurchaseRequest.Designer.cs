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
            pnlTop.Name = "pnlTop";
            pnlTop.Padding = new Padding(8);
            pnlTop.Size = new Size(1100, 46);
            pnlTop.TabIndex = 0;

            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Margin = new Padding(0, 7, 4, 0);
            label12.Name = "label12";
            label12.TabIndex = 0;
            label12.Text = "Search:";

            // 
            // txtSearch
            // 
            txtSearch.Margin = new Padding(3, 4, 4, 3);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search purchase requests...";
            txtSearch.Size = new Size(200, 23);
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
            // btnNewRequest
            // 
            btnNewRequest.Name = "btnNewRequest";
            btnNewRequest.Size = new Size(105, 27);
            btnNewRequest.TabIndex = 3;
            btnNewRequest.Text = "New Request";
            btnNewRequest.UseVisualStyleBackColor = true;
            btnNewRequest.Click += btnNewRequest_Click;

            // 
            // btnLoadRequisition
            // 
            btnLoadRequisition.Name = "btnLoadRequisition";
            btnLoadRequisition.Size = new Size(115, 27);
            btnLoadRequisition.TabIndex = 4;
            btnLoadRequisition.Text = "Load Requisition";
            btnLoadRequisition.UseVisualStyleBackColor = true;
            btnLoadRequisition.Click += btnLoadRequisition_Click;

            // 
            // btnViewDetails
            // 
            btnViewDetails.Name = "btnViewDetails";
            btnViewDetails.Size = new Size(90, 27);
            btnViewDetails.TabIndex = 5;
            btnViewDetails.Text = "View Details";
            btnViewDetails.UseVisualStyleBackColor = true;
            btnViewDetails.Click += btnViewDetails_Click;

            // 
            // btnEditRequest
            // 
            btnEditRequest.Name = "btnEditRequest";
            btnEditRequest.Size = new Size(95, 27);
            btnEditRequest.TabIndex = 6;
            btnEditRequest.Text = "Edit Request";
            btnEditRequest.UseVisualStyleBackColor = true;
            btnEditRequest.Click += btnEditRequest_Click;

            // 
            // btnPrintRequest
            // 
            btnPrintRequest.Name = "btnPrintRequest";
            btnPrintRequest.Size = new Size(95, 27);
            btnPrintRequest.TabIndex = 7;
            btnPrintRequest.Text = "Print Request";
            btnPrintRequest.UseVisualStyleBackColor = true;
            btnPrintRequest.Click += btnPrintRequest_Click;

            // 
            // btnRefresh
            // 
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(75, 27);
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
            dgvPurchaseRequests.Dock = DockStyle.Fill;
            dgvPurchaseRequests.Location = new Point(0, 46);
            dgvPurchaseRequests.MultiSelect = false;
            dgvPurchaseRequests.Name = "dgvPurchaseRequests";
            dgvPurchaseRequests.ReadOnly = true;
            dgvPurchaseRequests.RowHeadersVisible = false;
            dgvPurchaseRequests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPurchaseRequests.Size = new Size(1100, 554);
            dgvPurchaseRequests.TabIndex = 1;

            // 
            // PurchaseRequest
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 600);
            Controls.Add(dgvPurchaseRequests);
            Controls.Add(pnlTop);
            MinimumSize = new Size(950, 480);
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