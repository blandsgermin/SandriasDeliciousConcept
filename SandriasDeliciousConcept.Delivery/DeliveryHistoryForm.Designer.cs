using System.Drawing;
using System.Windows.Forms;

namespace SandriasDeliciousConcept.Delivery
{
    partial class DeliveryHistoryForm
    {
        private System.ComponentModel.IContainer? components = null;

        private FlowLayoutPanel pnlTop;
        private Label lblDelivery;
        private ComboBox cmbDelivery;
        private Button btnRefresh;
        private Label lblHistoryCount;
        private Label lblHistoryInfo;
        private DataGridView dgvHistory;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlTop = new FlowLayoutPanel();
            lblDelivery = new Label();
            cmbDelivery = new ComboBox();
            btnRefresh = new Button();
            lblHistoryCount = new Label();
            lblHistoryInfo = new Label();
            dgvHistory = new DataGridView();

            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).BeginInit();
            SuspendLayout();

            // 
            // pnlTop
            // 
            pnlTop.AutoSize = true;
            pnlTop.Controls.Add(lblDelivery);
            pnlTop.Controls.Add(cmbDelivery);
            pnlTop.Controls.Add(btnRefresh);
            pnlTop.Controls.Add(lblHistoryCount);
            pnlTop.Controls.Add(lblHistoryInfo);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Padding = new Padding(8);
            pnlTop.Size = new Size(1050, 46);
            pnlTop.TabIndex = 0;

            // 
            // lblDelivery
            // 
            lblDelivery.AutoSize = true;
            lblDelivery.Margin = new Padding(0, 7, 4, 0);
            lblDelivery.Name = "lblDelivery";
            lblDelivery.TabIndex = 0;
            lblDelivery.Text = "Select Delivery:";

            // 
            // cmbDelivery
            // 
            cmbDelivery.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDelivery.FormattingEnabled = true;
            cmbDelivery.Margin = new Padding(3, 4, 6, 3);
            cmbDelivery.Name = "cmbDelivery";
            cmbDelivery.Size = new Size(240, 23);
            cmbDelivery.TabIndex = 1;

            // 
            // btnRefresh
            // 
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(75, 27);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;

            // 
            // lblHistoryCount
            // 
            lblHistoryCount.AutoSize = true;
            lblHistoryCount.ForeColor = SystemColors.GrayText;
            lblHistoryCount.Margin = new Padding(10, 7, 6, 0);
            lblHistoryCount.Name = "lblHistoryCount";
            lblHistoryCount.TabIndex = 3;
            lblHistoryCount.Text = "0 history records";

            // 
            // lblHistoryInfo
            // 
            lblHistoryInfo.AutoSize = true;
            lblHistoryInfo.ForeColor = SystemColors.GrayText;
            lblHistoryInfo.Margin = new Padding(6, 7, 0, 0);
            lblHistoryInfo.Name = "lblHistoryInfo";
            lblHistoryInfo.TabIndex = 4;
            lblHistoryInfo.Text = "Select a delivery to view its status history.";

            // 
            // dgvHistory
            // 
            dgvHistory.AllowUserToAddRows = false;
            dgvHistory.AllowUserToDeleteRows = false;
            dgvHistory.AutoGenerateColumns = true;
            dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistory.Dock = DockStyle.Fill;
            dgvHistory.Location = new Point(0, 46);
            dgvHistory.MultiSelect = false;
            dgvHistory.Name = "dgvHistory";
            dgvHistory.ReadOnly = true;
            dgvHistory.RowHeadersVisible = false;
            dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHistory.Size = new Size(1050, 554);
            dgvHistory.TabIndex = 1;

            // 
            // DeliveryHistoryForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1050, 600);
            Controls.Add(dgvHistory);
            Controls.Add(pnlTop);
            MinimumSize = new Size(850, 480);
            Name = "DeliveryHistoryForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Delivery History";

            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}