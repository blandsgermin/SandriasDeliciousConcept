using System.Drawing;
using System.Windows.Forms;

namespace SandriasDeliciousConcept.Purchasing
{
    partial class QuotationsForm
    {
        private System.ComponentModel.IContainer components = null;

        private FlowLayoutPanel pnlTop;
        private Label label12;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnNewQuotation;
        private Button btnSelectSupplier;
        private Button btnViewDetails;
        private Button btnEditQuotation;
        private Button btnPrintQuotation;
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
            pnlTop = new FlowLayoutPanel();
            label12 = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnNewQuotation = new Button();
            btnSelectSupplier = new Button();
            btnViewDetails = new Button();
            btnEditQuotation = new Button();
            btnPrintQuotation = new Button();
            dgvQuotations = new DataGridView();

            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvQuotations).BeginInit();
            SuspendLayout();

            // 
            // pnlTop
            // 
            pnlTop.AutoSize = true;
            pnlTop.Controls.Add(label12);
            pnlTop.Controls.Add(txtSearch);
            pnlTop.Controls.Add(btnSearch);
            pnlTop.Controls.Add(btnNewQuotation);
            pnlTop.Controls.Add(btnSelectSupplier);
            pnlTop.Controls.Add(btnViewDetails);
            pnlTop.Controls.Add(btnEditQuotation);
            pnlTop.Controls.Add(btnPrintQuotation);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Padding = new Padding(8);
            pnlTop.Size = new Size(1050, 46);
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
            txtSearch.PlaceholderText = "Search quotations...";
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
            // btnNewQuotation
            // 
            btnNewQuotation.Name = "btnNewQuotation";
            btnNewQuotation.Size = new Size(110, 27);
            btnNewQuotation.TabIndex = 3;
            btnNewQuotation.Text = "New Quotation";
            btnNewQuotation.UseVisualStyleBackColor = true;
            btnNewQuotation.Click += btnNewQuotation_Click;

            // 
            // btnSelectSupplier
            // 
            btnSelectSupplier.Name = "btnSelectSupplier";
            btnSelectSupplier.Size = new Size(105, 27);
            btnSelectSupplier.TabIndex = 4;
            btnSelectSupplier.Text = "Select Supplier";
            btnSelectSupplier.UseVisualStyleBackColor = true;
            btnSelectSupplier.Click += btnSelectSupplier_Click;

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
            // btnEditQuotation
            // 
            btnEditQuotation.Name = "btnEditQuotation";
            btnEditQuotation.Size = new Size(100, 27);
            btnEditQuotation.TabIndex = 6;
            btnEditQuotation.Text = "Edit Quotation";
            btnEditQuotation.UseVisualStyleBackColor = true;
            btnEditQuotation.Click += btnEditQuotation_Click;

            // 
            // btnPrintQuotation
            // 
            btnPrintQuotation.Name = "btnPrintQuotation";
            btnPrintQuotation.Size = new Size(105, 27);
            btnPrintQuotation.TabIndex = 7;
            btnPrintQuotation.Text = "Print Quotation";
            btnPrintQuotation.UseVisualStyleBackColor = true;
            btnPrintQuotation.Click += btnPrintQuotation_Click;

            // 
            // dgvQuotations
            // 
            dgvQuotations.AllowUserToAddRows = false;
            dgvQuotations.AllowUserToDeleteRows = false;
            dgvQuotations.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvQuotations.Dock = DockStyle.Fill;
            dgvQuotations.Location = new Point(0, 46);
            dgvQuotations.MultiSelect = false;
            dgvQuotations.Name = "dgvQuotations";
            dgvQuotations.ReadOnly = true;
            dgvQuotations.RowHeadersVisible = false;
            dgvQuotations.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvQuotations.Size = new Size(1050, 554);
            dgvQuotations.TabIndex = 1;

            // 
            // QuotationsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1050, 600);
            Controls.Add(dgvQuotations);
            Controls.Add(pnlTop);
            MinimumSize = new Size(920, 480);
            Name = "QuotationsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quotations";

            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvQuotations).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}