namespace SandriasDeliciousConcept.Delivery
{
    partial class DeliveryDashboardForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.FlowLayoutPanel pnlTop;
        private System.Windows.Forms.Label lblView;
        private System.Windows.Forms.ComboBox cboView;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnSchedule;
        private System.Windows.Forms.Button btnUpdateStatus;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgvDeliveries;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlTop = new System.Windows.Forms.FlowLayoutPanel();
            lblView = new System.Windows.Forms.Label();
            cboView = new System.Windows.Forms.ComboBox();
            lblSearch = new System.Windows.Forms.Label();
            txtSearch = new System.Windows.Forms.TextBox();
            btnSearch = new System.Windows.Forms.Button();
            btnSchedule = new System.Windows.Forms.Button();
            btnUpdateStatus = new System.Windows.Forms.Button();
            btnRefresh = new System.Windows.Forms.Button();
            dgvDeliveries = new System.Windows.Forms.DataGridView();

            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDeliveries).BeginInit();
            SuspendLayout();

            // 
            // pnlTop
            // 
            pnlTop.AutoSize = true;
            pnlTop.Controls.Add(lblView);
            pnlTop.Controls.Add(cboView);
            pnlTop.Controls.Add(lblSearch);
            pnlTop.Controls.Add(txtSearch);
            pnlTop.Controls.Add(btnSearch);
            pnlTop.Controls.Add(btnSchedule);
            pnlTop.Controls.Add(btnUpdateStatus);
            pnlTop.Controls.Add(btnRefresh);
            pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            pnlTop.Location = new System.Drawing.Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Padding = new System.Windows.Forms.Padding(8);
            pnlTop.Size = new System.Drawing.Size(1100, 48);
            pnlTop.TabIndex = 0;

            // 
            // lblView
            // 
            lblView.AutoSize = true;
            lblView.Margin = new System.Windows.Forms.Padding(0, 8, 4, 0);
            lblView.Name = "lblView";
            lblView.TabIndex = 0;
            lblView.Text = "View:";

            // 
            // cboView
            // 
            cboView.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cboView.Margin = new System.Windows.Forms.Padding(3, 4, 14, 3);
            cboView.Name = "cboView";
            cboView.Size = new System.Drawing.Size(165, 23);
            cboView.TabIndex = 1;
            cboView.SelectedIndexChanged += cboView_SelectedIndexChanged;

            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Margin = new System.Windows.Forms.Padding(0, 8, 4, 0);
            lblSearch.Name = "lblSearch";
            lblSearch.TabIndex = 2;
            lblSearch.Text = "Search:";

            // 
            // txtSearch
            // 
            txtSearch.Margin = new System.Windows.Forms.Padding(3, 4, 6, 3);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search deliveries...";
            txtSearch.Size = new System.Drawing.Size(210, 23);
            txtSearch.TabIndex = 3;
            txtSearch.TextChanged += txtSearch_TextChanged;

            // 
            // btnSearch
            // 
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new System.Drawing.Size(80, 27);
            btnSearch.TabIndex = 4;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;

            // 
            // btnSchedule
            // 
            btnSchedule.Name = "btnSchedule";
            btnSchedule.Size = new System.Drawing.Size(125, 27);
            btnSchedule.TabIndex = 5;
            btnSchedule.Text = "Schedule Delivery";
            btnSchedule.UseVisualStyleBackColor = true;
            btnSchedule.Click += btnSchedule_Click;

            // 
            // btnUpdateStatus
            // 
            btnUpdateStatus.Name = "btnUpdateStatus";
            btnUpdateStatus.Size = new System.Drawing.Size(110, 27);
            btnUpdateStatus.TabIndex = 6;
            btnUpdateStatus.Text = "Update Status";
            btnUpdateStatus.UseVisualStyleBackColor = true;
            btnUpdateStatus.Click += btnUpdateStatus_Click;

            // 
            // btnRefresh
            // 
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new System.Drawing.Size(80, 27);
            btnRefresh.TabIndex = 7;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;

            // 
            // dgvDeliveries
            // 
            dgvDeliveries.AllowUserToAddRows = false;
            dgvDeliveries.AllowUserToDeleteRows = false;
            dgvDeliveries.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvDeliveries.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvDeliveries.Location = new System.Drawing.Point(0, 48);
            dgvDeliveries.MultiSelect = false;
            dgvDeliveries.Name = "dgvDeliveries";
            dgvDeliveries.ReadOnly = true;
            dgvDeliveries.RowHeadersVisible = false;
            dgvDeliveries.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvDeliveries.Size = new System.Drawing.Size(1100, 502);
            dgvDeliveries.TabIndex = 1;

            // 
            // DeliveryDashboardForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1100, 550);
            Controls.Add(dgvDeliveries);
            Controls.Add(pnlTop);
            MinimumSize = new System.Drawing.Size(900, 480);
            Name = "DeliveryDashboardForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Delivery";

            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDeliveries).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}