using System.Drawing;
using System.Windows.Forms;

namespace SandriasDeliciousConcept.Delivery
{
    partial class DeliveryRecordsForm
    {
        private System.ComponentModel.IContainer? components = null;

        private FlowLayoutPanel pnlTop;
        private Label lblSearch;
        private TextBox txtSearch;
        private Label lblStatus;
        private ComboBox cmbStatus;
        private Label lblStatusRemarks;
        private TextBox txtStatusRemarks;
        private Button btnUpdateStatus;
        private Button btnRefresh;
        private Label lblRecordCount;
        private DataGridView dgvRecords;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlTop = new FlowLayoutPanel();
            lblSearch = new Label();
            txtSearch = new TextBox();
            lblStatus = new Label();
            cmbStatus = new ComboBox();
            lblStatusRemarks = new Label();
            txtStatusRemarks = new TextBox();
            btnUpdateStatus = new Button();
            btnRefresh = new Button();
            lblRecordCount = new Label();
            dgvRecords = new DataGridView();

            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecords).BeginInit();
            SuspendLayout();

            // 
            // pnlTop
            // 
            pnlTop.AutoSize = true;
            pnlTop.Controls.Add(lblSearch);
            pnlTop.Controls.Add(txtSearch);
            pnlTop.Controls.Add(lblStatus);
            pnlTop.Controls.Add(cmbStatus);
            pnlTop.Controls.Add(lblStatusRemarks);
            pnlTop.Controls.Add(txtStatusRemarks);
            pnlTop.Controls.Add(btnUpdateStatus);
            pnlTop.Controls.Add(btnRefresh);
            pnlTop.Controls.Add(lblRecordCount);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Padding = new Padding(8);
            pnlTop.Size = new Size(1150, 46);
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
            txtSearch.Margin = new Padding(3, 4, 12, 3);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search delivery records...";
            txtSearch.Size = new Size(195, 23);
            txtSearch.TabIndex = 1;

            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Margin = new Padding(0, 7, 4, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.TabIndex = 2;
            lblStatus.Text = "Status:";

            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Margin = new Padding(3, 4, 8, 3);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(140, 23);
            cmbStatus.TabIndex = 3;

            // 
            // lblStatusRemarks
            // 
            lblStatusRemarks.AutoSize = true;
            lblStatusRemarks.Margin = new Padding(0, 7, 4, 0);
            lblStatusRemarks.Name = "lblStatusRemarks";
            lblStatusRemarks.TabIndex = 4;
            lblStatusRemarks.Text = "Remarks:";

            // 
            // txtStatusRemarks
            // 
            txtStatusRemarks.Margin = new Padding(3, 4, 6, 3);
            txtStatusRemarks.Name = "txtStatusRemarks";
            txtStatusRemarks.PlaceholderText = "Optional remarks...";
            txtStatusRemarks.Size = new Size(170, 23);
            txtStatusRemarks.TabIndex = 5;

            // 
            // btnUpdateStatus
            // 
            btnUpdateStatus.Name = "btnUpdateStatus";
            btnUpdateStatus.Size = new Size(105, 27);
            btnUpdateStatus.TabIndex = 6;
            btnUpdateStatus.Text = "Update Status";
            btnUpdateStatus.UseVisualStyleBackColor = true;

            // 
            // btnRefresh
            // 
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(75, 27);
            btnRefresh.TabIndex = 7;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;

            // 
            // lblRecordCount
            // 
            lblRecordCount.AutoSize = true;
            lblRecordCount.ForeColor = SystemColors.GrayText;
            lblRecordCount.Margin = new Padding(10, 7, 0, 0);
            lblRecordCount.Name = "lblRecordCount";
            lblRecordCount.TabIndex = 8;
            lblRecordCount.Text = "0 delivery records";

            // 
            // dgvRecords
            // 
            dgvRecords.AllowUserToAddRows = false;
            dgvRecords.AllowUserToDeleteRows = false;
            dgvRecords.AutoGenerateColumns = true;
            dgvRecords.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecords.Dock = DockStyle.Fill;
            dgvRecords.Location = new Point(0, 46);
            dgvRecords.MultiSelect = false;
            dgvRecords.Name = "dgvRecords";
            dgvRecords.ReadOnly = true;
            dgvRecords.RowHeadersVisible = false;
            dgvRecords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecords.Size = new Size(1150, 554);
            dgvRecords.TabIndex = 1;

            // 
            // DeliveryRecordsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1150, 600);
            Controls.Add(dgvRecords);
            Controls.Add(pnlTop);
            MinimumSize = new Size(950, 480);
            Name = "DeliveryRecordsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Delivery Records";

            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecords).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}