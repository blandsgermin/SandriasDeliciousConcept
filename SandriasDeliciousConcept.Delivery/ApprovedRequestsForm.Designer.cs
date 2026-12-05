using System.Drawing;
using System.Windows.Forms;

namespace SandriasDeliciousConcept.Delivery
{
    partial class ApprovedRequestsForm
    {
        private System.ComponentModel.IContainer? components = null;

        private FlowLayoutPanel pnlTop;
        private Label lblSearch;
        private TextBox txtSearch;
        private Button btnRefresh;
        private Label lblRequestCount;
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
            pnlTop = new FlowLayoutPanel();
            lblSearch = new Label();
            txtSearch = new TextBox();
            btnRefresh = new Button();
            lblRequestCount = new Label();
            dgvApprovedRequests = new DataGridView();

            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvApprovedRequests).BeginInit();
            SuspendLayout();

            // 
            // pnlTop
            // 
            pnlTop.AutoSize = true;
            pnlTop.Controls.Add(lblSearch);
            pnlTop.Controls.Add(txtSearch);
            pnlTop.Controls.Add(btnRefresh);
            pnlTop.Controls.Add(lblRequestCount);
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
            txtSearch.Margin = new Padding(3, 4, 6, 3);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search approved requests...";
            txtSearch.Size = new Size(240, 23);
            txtSearch.TabIndex = 1;

            // 
            // btnRefresh
            // 
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(75, 27);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;

            // 
            // lblRequestCount
            // 
            lblRequestCount.AutoSize = true;
            lblRequestCount.ForeColor = SystemColors.GrayText;
            lblRequestCount.Margin = new Padding(10, 7, 0, 0);
            lblRequestCount.Name = "lblRequestCount";
            lblRequestCount.TabIndex = 3;
            lblRequestCount.Text = "0 approved requests";

            // 
            // dgvApprovedRequests
            // 
            dgvApprovedRequests.AllowUserToAddRows = false;
            dgvApprovedRequests.AllowUserToDeleteRows = false;
            dgvApprovedRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvApprovedRequests.Dock = DockStyle.Fill;
            dgvApprovedRequests.Location = new Point(0, 46);
            dgvApprovedRequests.MultiSelect = false;
            dgvApprovedRequests.Name = "dgvApprovedRequests";
            dgvApprovedRequests.ReadOnly = true;
            dgvApprovedRequests.RowHeadersVisible = false;
            dgvApprovedRequests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvApprovedRequests.Size = new Size(1050, 554);
            dgvApprovedRequests.TabIndex = 1;

            // 
            // ApprovedRequestsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1050, 600);
            Controls.Add(dgvApprovedRequests);
            Controls.Add(pnlTop);
            MinimumSize = new Size(850, 480);
            Name = "ApprovedRequestsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Approved Requests";

            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvApprovedRequests).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}