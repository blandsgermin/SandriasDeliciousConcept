
#nullable enable

using System.Drawing;
using System.Windows.Forms;

namespace SandriasDeliciousConcept.Delivery
{
    partial class DeliveryPersonnelForm
    {
        private System.ComponentModel.IContainer? components = null;

        private FlowLayoutPanel pnlTop;
        private Label lblSearch;
        private TextBox txtSearch;
        private Button btnRefresh;
        private Label lblPersonnelCount;
        private DataGridView dgvPersonnel;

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
            lblPersonnelCount = new Label();
            dgvPersonnel = new DataGridView();

            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPersonnel).BeginInit();
            SuspendLayout();

            // 
            // pnlTop
            // 
            pnlTop.AutoSize = true;
            pnlTop.Controls.Add(lblSearch);
            pnlTop.Controls.Add(txtSearch);
            pnlTop.Controls.Add(btnRefresh);
            pnlTop.Controls.Add(lblPersonnelCount);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Padding = new Padding(8);
            pnlTop.Size = new Size(1000, 46);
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
            txtSearch.PlaceholderText = "Search by ID, name, username, or role...";
            txtSearch.Size = new Size(250, 23);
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
            // lblPersonnelCount
            // 
            lblPersonnelCount.AutoSize = true;
            lblPersonnelCount.ForeColor = SystemColors.GrayText;
            lblPersonnelCount.Margin = new Padding(10, 7, 0, 0);
            lblPersonnelCount.Name = "lblPersonnelCount";
            lblPersonnelCount.TabIndex = 3;
            lblPersonnelCount.Text = "0 personnel";

            // 
            // dgvPersonnel
            // 
            dgvPersonnel.AllowUserToAddRows = false;
            dgvPersonnel.AllowUserToDeleteRows = false;
            dgvPersonnel.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvPersonnel.Dock = DockStyle.Fill;
            dgvPersonnel.Location = new Point(0, 46);
            dgvPersonnel.MultiSelect = false;
            dgvPersonnel.Name = "dgvPersonnel";
            dgvPersonnel.ReadOnly = true;
            dgvPersonnel.RowHeadersVisible = false;
            dgvPersonnel.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;
            dgvPersonnel.Size = new Size(1000, 554);
            dgvPersonnel.TabIndex = 1;

            // 
            // DeliveryPersonnelForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 600);
            Controls.Add(dgvPersonnel);
            Controls.Add(pnlTop);
            MinimumSize = new Size(850, 480);
            Name = "DeliveryPersonnelForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Delivery Personnel";

            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPersonnel).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
