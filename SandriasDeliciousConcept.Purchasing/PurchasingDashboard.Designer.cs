using System.Drawing;
using System.Windows.Forms;

namespace SandriasDeliciousConcept.Purchasing
{
    partial class PurchasingDashboard : Form
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.FlowLayoutPanel pnlTop;
        private System.Windows.Forms.Label lblView;
        private System.Windows.Forms.ComboBox cboView;
        private System.Windows.Forms.Button btnSuppliers;
        private System.Windows.Forms.Button btnPurchaseRequests;
        private System.Windows.Forms.Button btnQuotations;
        private System.Windows.Forms.Button btnPurchaseOrders;
        private System.Windows.Forms.Button btnPurchaseHistory;
        private System.Windows.Forms.Button btnRefresh;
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
            pnlTop = new FlowLayoutPanel();
            lblView = new Label();
            cboView = new ComboBox();
            btnSuppliers = new Button();
            btnPurchaseRequests = new Button();
            btnQuotations = new Button();
            btnPurchaseOrders = new Button();
            btnPurchaseHistory = new Button();
            btnRefresh = new Button();
            dgvRequisitionMonitoring = new DataGridView();

            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRequisitionMonitoring).BeginInit();
            SuspendLayout();

            // 
            // pnlTop
            // 
            pnlTop.AutoSize = true;
            pnlTop.Controls.Add(lblView);
            pnlTop.Controls.Add(cboView);
            pnlTop.Controls.Add(btnSuppliers);
            pnlTop.Controls.Add(btnPurchaseRequests);
            pnlTop.Controls.Add(btnQuotations);
            pnlTop.Controls.Add(btnPurchaseOrders);
            pnlTop.Controls.Add(btnPurchaseHistory);
            pnlTop.Controls.Add(btnRefresh);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Padding = new Padding(8);
            pnlTop.Size = new Size(1100, 48);
            pnlTop.TabIndex = 0;

            // 
            // lblView
            // 
            lblView.AutoSize = true;
            lblView.Margin = new Padding(0, 8, 4, 0);
            lblView.Name = "lblView";
            lblView.TabIndex = 0;
            lblView.Text = "View:";

            // 
            // cboView
            // 
            cboView.DropDownStyle = ComboBoxStyle.DropDownList;
            cboView.Margin = new Padding(3, 4, 14, 3);
            cboView.Name = "cboView";
            cboView.Size = new Size(175, 23);
            cboView.TabIndex = 1;
            cboView.SelectedIndexChanged += cboView_SelectedIndexChanged;

            // 
            // btnSuppliers
            // 
            btnSuppliers.Name = "btnSuppliers";
            btnSuppliers.Size = new Size(90, 27);
            btnSuppliers.TabIndex = 2;
            btnSuppliers.Text = "Suppliers";
            btnSuppliers.UseVisualStyleBackColor = true;
            btnSuppliers.Click += btnSuppliers_Click;

            // 
            // btnPurchaseRequests
            // 
            btnPurchaseRequests.Name = "btnPurchaseRequests";
            btnPurchaseRequests.Size = new Size(125, 27);
            btnPurchaseRequests.TabIndex = 3;
            btnPurchaseRequests.Text = "Purchase Request";
            btnPurchaseRequests.UseVisualStyleBackColor = true;
            btnPurchaseRequests.Click += btnPurchaseRequests_Click;

            // 
            // btnQuotations
            // 
            btnQuotations.Name = "btnQuotations";
            btnQuotations.Size = new Size(95, 27);
            btnQuotations.TabIndex = 4;
            btnQuotations.Text = "Quotations";
            btnQuotations.UseVisualStyleBackColor = true;
            btnQuotations.Click += btnQuotations_Click;

            // 
            // btnPurchaseOrders
            // 
            btnPurchaseOrders.Name = "btnPurchaseOrders";
            btnPurchaseOrders.Size = new Size(115, 27);
            btnPurchaseOrders.TabIndex = 5;
            btnPurchaseOrders.Text = "Purchase Order";
            btnPurchaseOrders.UseVisualStyleBackColor = true;
            btnPurchaseOrders.Click += btnPurchaseOrders_Click;

            // 
            // btnPurchaseHistory
            // 
            btnPurchaseHistory.Name = "btnPurchaseHistory";
            btnPurchaseHistory.Size = new Size(115, 27);
            btnPurchaseHistory.TabIndex = 6;
            btnPurchaseHistory.Text = "Purchase History";
            btnPurchaseHistory.UseVisualStyleBackColor = true;
            btnPurchaseHistory.Click += btnPurchaseHistory_Click;

            // 
            // btnRefresh
            // 
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(80, 27);
            btnRefresh.TabIndex = 7;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;

            // 
            // dgvRequisitionMonitoring
            // 
            dgvRequisitionMonitoring.AllowUserToAddRows = false;
            dgvRequisitionMonitoring.AllowUserToDeleteRows = false;
            dgvRequisitionMonitoring.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRequisitionMonitoring.Dock = DockStyle.Fill;
            dgvRequisitionMonitoring.Location = new Point(0, 48);
            dgvRequisitionMonitoring.MultiSelect = false;
            dgvRequisitionMonitoring.Name = "dgvRequisitionMonitoring";
            dgvRequisitionMonitoring.ReadOnly = true;
            dgvRequisitionMonitoring.RowHeadersVisible = false;
            dgvRequisitionMonitoring.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRequisitionMonitoring.Size = new Size(1100, 502);
            dgvRequisitionMonitoring.TabIndex = 1;

            // 
            // PurchasingDashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 550);
            Controls.Add(dgvRequisitionMonitoring);
            Controls.Add(pnlTop);
            MinimumSize = new Size(920, 480);
            Name = "PurchasingDashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Purchasing";

            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRequisitionMonitoring).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}