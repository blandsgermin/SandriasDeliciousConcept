using System.Drawing;
using System.Windows.Forms;

namespace SandriasDeliciousConcept.Purchasing
{
    partial class PurchaseOrderForm
    {
        private System.ComponentModel.IContainer components = null;

        private FlowLayoutPanel pnlTop;
        private Label label12;
        private TextBox txtSearch;
        private Button btnSearch;
        private Button btnNewPurchaseOrder;
        private Button btnSelectQuotation;
        private Button btnViewDetails;
        private Button btnEditPurchaseOrder;
        private Button btnPrintPurchaseOrder;
        private DataGridView dgvPurchaseOrders;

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
            btnNewPurchaseOrder = new Button();
            btnSelectQuotation = new Button();
            btnViewDetails = new Button();
            btnEditPurchaseOrder = new Button();
            btnPrintPurchaseOrder = new Button();
            dgvPurchaseOrders = new DataGridView();

            pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPurchaseOrders).BeginInit();
            SuspendLayout();

            // 
            // pnlTop
            // 
            pnlTop.AutoSize = true;
            pnlTop.Controls.Add(label12);
            pnlTop.Controls.Add(txtSearch);
            pnlTop.Controls.Add(btnSearch);
            pnlTop.Controls.Add(btnNewPurchaseOrder);
            pnlTop.Controls.Add(btnSelectQuotation);
            pnlTop.Controls.Add(btnViewDetails);
            pnlTop.Controls.Add(btnEditPurchaseOrder);
            pnlTop.Controls.Add(btnPrintPurchaseOrder);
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
            txtSearch.PlaceholderText = "Search purchase orders...";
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
            // btnNewPurchaseOrder
            // 
            btnNewPurchaseOrder.Name = "btnNewPurchaseOrder";
            btnNewPurchaseOrder.Size = new Size(130, 27);
            btnNewPurchaseOrder.TabIndex = 3;
            btnNewPurchaseOrder.Text = "New Purchase Order";
            btnNewPurchaseOrder.UseVisualStyleBackColor = true;
            btnNewPurchaseOrder.Click += btnNewPurchaseOrder_Click;

            // 
            // btnSelectQuotation
            // 
            btnSelectQuotation.Name = "btnSelectQuotation";
            btnSelectQuotation.Size = new Size(115, 27);
            btnSelectQuotation.TabIndex = 4;
            btnSelectQuotation.Text = "Select Quotation";
            btnSelectQuotation.UseVisualStyleBackColor = true;
            btnSelectQuotation.Click += btnSelectQuotation_Click;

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
            // btnEditPurchaseOrder
            // 
            btnEditPurchaseOrder.Name = "btnEditPurchaseOrder";
            btnEditPurchaseOrder.Size = new Size(125, 27);
            btnEditPurchaseOrder.TabIndex = 6;
            btnEditPurchaseOrder.Text = "Edit Purchase Order";
            btnEditPurchaseOrder.UseVisualStyleBackColor = true;
            btnEditPurchaseOrder.Click += btnEditPurchaseOrder_Click;

            // 
            // btnPrintPurchaseOrder
            // 
            btnPrintPurchaseOrder.Name = "btnPrintPurchaseOrder";
            btnPrintPurchaseOrder.Size = new Size(130, 27);
            btnPrintPurchaseOrder.TabIndex = 7;
            btnPrintPurchaseOrder.Text = "Print Purchase Order";
            btnPrintPurchaseOrder.UseVisualStyleBackColor = true;
            btnPrintPurchaseOrder.Click += btnPrintPurchaseOrder_Click;

            // 
            // dgvPurchaseOrders
            // 
            dgvPurchaseOrders.AllowUserToAddRows = false;
            dgvPurchaseOrders.AllowUserToDeleteRows = false;
            dgvPurchaseOrders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPurchaseOrders.Dock = DockStyle.Fill;
            dgvPurchaseOrders.Location = new Point(0, 46);
            dgvPurchaseOrders.MultiSelect = false;
            dgvPurchaseOrders.Name = "dgvPurchaseOrders";
            dgvPurchaseOrders.ReadOnly = true;
            dgvPurchaseOrders.RowHeadersVisible = false;
            dgvPurchaseOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPurchaseOrders.Size = new Size(1100, 554);
            dgvPurchaseOrders.TabIndex = 1;

            // 
            // PurchaseOrderForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 600);
            Controls.Add(dgvPurchaseOrders);
            Controls.Add(pnlTop);
            MinimumSize = new Size(960, 480);
            Name = "PurchaseOrderForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Purchase Order";

            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPurchaseOrders).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}