using SandriasDeliciousConcept.Data;
using System;
using System.Windows.Forms;

namespace SandriasDeliciousConcept.Purchasing
{
    public partial class PurchasingDashboard : Form
    {
        private readonly SupplierRepository _supplierRepo = new SupplierRepository();
        private bool _isLoading;

        public PurchasingDashboard()
        {
            InitializeComponent();
            Load += PurchasingDashboard_Load;
        }

        private void PurchasingDashboard_Load(object? sender, EventArgs e)
        {
            _isLoading = true;
            cboView.Items.AddRange(new object[]
            {
                "Suppliers Overview",
                "Purchase Requests",
                "Quotations",
                "Purchase Orders",
                "Purchase History"
            });
            cboView.SelectedIndex = 0;
            _isLoading = false;

            LoadCurrentView();
        }

        private void cboView_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isLoading) return;
            LoadCurrentView();
        }

        private void LoadCurrentView()
        {
            string selected = cboView.SelectedItem?.ToString() ?? "Suppliers Overview";

            switch (selected)
            {
                case "Purchase Requests":
                    OpenScreen(new PurchaseRequest(), "Purchase Requests");
                    ResetToOverview();
                    break;

                case "Quotations":
                    OpenScreen(new QuotationsForm(), "Quotations");
                    ResetToOverview();
                    break;

                case "Purchase Orders":
                    OpenScreen(new PurchaseOrderForm(), "Purchase Orders");
                    ResetToOverview();
                    break;

                case "Purchase History":
                    OpenScreen(new PurchaseHistoryForm(), "Purchase History");
                    ResetToOverview();
                    break;

                default:
                    LoadSuppliersOverview();
                    break;
            }
        }

        private void ResetToOverview()
        {
            _isLoading = true;
            cboView.SelectedIndex = 0;
            _isLoading = false;
            LoadSuppliersOverview();
        }

        private void LoadSuppliersOverview()
        {
            try
            {
                dgvRequisitionMonitoring.AutoGenerateColumns = true;
                dgvRequisitionMonitoring.DataSource = _supplierRepo.GetAll();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load purchasing overview.\n\n" + ex.Message,
                    "Purchasing",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void OpenScreen(Form form, string screenName)
        {
            try
            {
                using (form)
                {
                    form.StartPosition = FormStartPosition.CenterParent;
                    form.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to open " + screenName + ".\n\n" + ex.Message,
                    "Purchasing",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnSuppliers_Click(object? sender, EventArgs e)
        {
            OpenScreen(new SupplierForm(), "Suppliers");
            LoadSuppliersOverview();
        }

        private void btnPurchaseRequests_Click(object? sender, EventArgs e)
        {
            OpenScreen(new PurchaseRequest(), "Purchase Requests");
            LoadSuppliersOverview();
        }

        private void btnQuotations_Click(object? sender, EventArgs e)
        {
            OpenScreen(new QuotationsForm(), "Quotations");
            LoadSuppliersOverview();
        }

        private void btnPurchaseOrders_Click(object? sender, EventArgs e)
        {
            OpenScreen(new PurchaseOrderForm(), "Purchase Orders");
            LoadSuppliersOverview();
        }

        private void btnPurchaseHistory_Click(object? sender, EventArgs e)
        {
            OpenScreen(new PurchaseHistoryForm(), "Purchase History");
            LoadSuppliersOverview();
        }

        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            LoadSuppliersOverview();
        }
    }
}