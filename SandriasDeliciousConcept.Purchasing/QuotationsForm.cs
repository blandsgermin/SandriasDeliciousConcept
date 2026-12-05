using System;
using System.Windows.Forms;

namespace SandriasDeliciousConcept.Purchasing
{
    public partial class QuotationsForm : Form
    {
        public QuotationsForm()
        {
            InitializeComponent();

            Load += QuotationsForm_Load;
            dgvQuotations.SelectionChanged += DgvQuotations_SelectionChanged;
        }

        public void PrepareForDashboard()
        {
            // Kept for backward compatibility if called by any caller
        }

        private void QuotationsForm_Load(object? sender, EventArgs e)
        {
            UpdateRowActionButtons();
        }

        private void DgvQuotations_SelectionChanged(object? sender, EventArgs e)
        {
            UpdateRowActionButtons();
        }

        private void UpdateRowActionButtons()
        {
            bool hasSelection =
                dgvQuotations.CurrentRow != null &&
                dgvQuotations.SelectedRows.Count > 0;

            btnViewDetails.Enabled = hasSelection;
            btnEditQuotation.Enabled = hasSelection;
            btnPrintQuotation.Enabled = hasSelection;
        }

        private void btnNewQuotation_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("New Quotation form will be implemented next.");
        }

        private void btnSelectSupplier_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Supplier selection will be implemented next.");
        }

        private void btnPrintQuotation_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Quotation printing will be implemented next.");
        }

        private void btnViewDetails_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Quotation details will be implemented next.");
        }

        private void btnEditQuotation_Click(object? sender, EventArgs e)
        {
            MessageBox.Show("Quotation editing will be implemented next.");
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            MessageBox.Show(
                "Quotation search will be connected to the database.",
                "Search Quotations",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            // Search functionality will be connected to the repository.
        }
    }
}