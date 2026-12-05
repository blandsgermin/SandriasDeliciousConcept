using System;
using System.Windows.Forms;

namespace SandriasDeliciousConcept.Purchasing
{
    public partial class PurchaseOrderForm : Form
    {
        public PurchaseOrderForm()
        {
            InitializeComponent();

            Load += PurchaseOrderForm_Load;
            dgvPurchaseOrders.SelectionChanged += DgvPurchaseOrders_SelectionChanged;
        }

        public void PrepareForDashboard()
        {
            // Kept for backward compatibility if called by any caller
        }

        private void PurchaseOrderForm_Load(object? sender, EventArgs e)
        {
            UpdateRowActionButtons();
        }

        private void DgvPurchaseOrders_SelectionChanged(object? sender, EventArgs e)
        {
            UpdateRowActionButtons();
        }

        private void UpdateRowActionButtons()
        {
            bool hasSelection =
                dgvPurchaseOrders.CurrentRow != null &&
                dgvPurchaseOrders.SelectedRows.Count > 0;

            btnViewDetails.Enabled = hasSelection;
            btnEditPurchaseOrder.Enabled = hasSelection;
            btnPrintPurchaseOrder.Enabled = hasSelection;
        }

        private void btnNewPurchaseOrder_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("New Purchase Order form will be implemented next.");
        }

        private void btnSelectQuotation_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Quotation selection will be implemented next.");
        }

        private void btnPrintPurchaseOrder_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Purchase Order printing will be implemented next.");
        }

        private void btnViewDetails_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Purchase Order details will be implemented next.");
        }

        private void btnEditPurchaseOrder_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Purchase Order editing will be implemented next.");
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            MessageBox.Show(
                "Purchase Order search will be connected to the database.",
                "Search Purchase Orders",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            // Search functionality will be connected to the repository.
        }
    }
}