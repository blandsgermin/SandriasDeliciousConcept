
using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace SandriasDeliciousConcept.Delivery
{
    public partial class DeliveryDashboardForm : Form
    {
        private readonly DeliveryService _deliveryService;
        private bool _isLoading;

        public DeliveryDashboardForm()
        {
            InitializeComponent();
            _deliveryService = new DeliveryService();

            Load += DeliveryDashboardForm_Load;
            dgvDeliveries.SelectionChanged += DgvDeliveries_SelectionChanged;
        }

        private void DeliveryDashboardForm_Load(object? sender, EventArgs e)
        {
            _isLoading = true;

            cboView.Items.AddRange(new object[]
            {
                "All Deliveries",
                "Approved Requests",
                "Delivery Personnel",
                "Delivery History"
            });

            cboView.SelectedIndex = 0;
            _isLoading = false;

            LoadCurrentView();
        }

        private void DgvDeliveries_SelectionChanged(object? sender, EventArgs e)
        {
            bool isDeliveriesView = cboView.SelectedIndex == 0;
            bool hasSelection =
                dgvDeliveries.CurrentRow != null &&
                dgvDeliveries.SelectedRows.Count > 0;

            btnUpdateStatus.Enabled = isDeliveriesView && hasSelection;
        }

        private void cboView_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_isLoading)
                return;

            txtSearch.Clear();
            LoadCurrentView();
        }

        private void LoadCurrentView()
        {
            try
            {
                string view = cboView.SelectedItem?.ToString() ?? "All Deliveries";
                string keyword = txtSearch.Text.Trim();

                if (view == "Approved Requests")
                {
                    DataTable dt = _deliveryService.GetApprovedRequests();
                    dgvDeliveries.DataSource = FilterTable(dt, keyword);
                    dgvDeliveries.AutoSizeColumnsMode =
                        DataGridViewAutoSizeColumnsMode.Fill;
                }
                else if (view == "Delivery Personnel")
                {
                    DataTable dt = _deliveryService.GetDeliveryPersonnel();
                    dgvDeliveries.DataSource = FilterTable(dt, keyword);
                    dgvDeliveries.AutoSizeColumnsMode =
                        DataGridViewAutoSizeColumnsMode.Fill;
                }
                else if (view == "Delivery History")
                {
                    using var historyForm = new DeliveryHistoryForm();
                    historyForm.ShowDialog(this);

                    _isLoading = true;
                    cboView.SelectedIndex = 0;
                    _isLoading = false;

                    LoadCurrentView();
                    return;
                }
                else
                {
                    DataTable dt = string.IsNullOrWhiteSpace(keyword)
                        ? _deliveryService.GetAllDeliveries()
                        : _deliveryService.SearchDeliveries(keyword);

                    dgvDeliveries.DataSource = dt;
                    FormatDeliveryColumns();
                }

                DgvDeliveries_SelectionChanged(null, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load data.\n\n" + ex.Message,
                    "Delivery",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private static DataTable FilterTable(DataTable source, string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return source;

            DataTable filtered = source.Clone();

            foreach (DataRow row in source.Rows)
            {
                foreach (DataColumn col in source.Columns)
                {
                    string val = Convert.ToString(row[col]) ?? string.Empty;

                    if (val.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                    {
                        filtered.ImportRow(row);
                        break;
                    }
                }
            }

            return filtered;
        }

        private void FormatDeliveryColumns()
        {
            dgvDeliveries.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.AllCells;

            SetColumnVisibility("DeliveryId", false);
            SetColumnVisibility("AssignedUserId", false);

            SetColumnHeader("DeliveryNumber", "Delivery Number");
            SetColumnHeader("RfId", "Request ID");
            SetColumnHeader("RfNumber", "RF Number");
            SetColumnHeader("CustomerName", "Customer Name");
            SetColumnHeader("EventDate", "Event Date");
            SetColumnHeader("AssignedUserName", "Assigned Personnel");
            SetColumnHeader("PersonnelRole", "Personnel Role");
            SetColumnHeader("ScheduledDate", "Scheduled Date");
            SetColumnHeader("ActualDeliveryDate", "Actual Delivery");
            SetColumnHeader("DeliveryAddress", "Delivery Address");

            SetColumnFormat("EventDate", "MMM dd, yyyy");
            SetColumnFormat("ScheduledDate", "MMM dd, yyyy");
            SetColumnFormat("ActualDeliveryDate", "MMM dd, yyyy");
        }

        private void SetColumnVisibility(string columnName, bool visible)
        {
            if (!dgvDeliveries.Columns.Contains(columnName))
                return;

            DataGridViewColumn? column = dgvDeliveries.Columns[columnName];

            if (column != null)
                column.Visible = visible;
        }

        private void SetColumnHeader(string columnName, string header)
        {
            if (!dgvDeliveries.Columns.Contains(columnName))
                return;

            DataGridViewColumn? column = dgvDeliveries.Columns[columnName];

            if (column != null)
                column.HeaderText = header;
        }

        private void SetColumnFormat(string columnName, string format)
        {
            if (!dgvDeliveries.Columns.Contains(columnName))
                return;

            DataGridViewColumn? column = dgvDeliveries.Columns[columnName];

            if (column != null)
                column.DefaultCellStyle.Format = format;
        }

        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            LoadCurrentView();
        }

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            LoadCurrentView();
        }

        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadCurrentView();
        }

        private void btnSchedule_Click(object? sender, EventArgs e)
        {
            using var form = new DeliveryScheduleForm();

            if (form.ShowDialog(this) == DialogResult.OK)
            {
                _isLoading = true;
                cboView.SelectedIndex = 0;
                _isLoading = false;

                LoadCurrentView();
            }
        }

        private void btnUpdateStatus_Click(object? sender, EventArgs e)
        {
            if (dgvDeliveries.CurrentRow == null ||
                !dgvDeliveries.Columns.Contains("DeliveryId"))
            {
                return;
            }

            object? idValue =
                dgvDeliveries.CurrentRow.Cells["DeliveryId"].Value;

            if (idValue == null ||
                idValue == DBNull.Value ||
                !int.TryParse(idValue.ToString(), out int deliveryId))
            {
                return;
            }

            string newStatus = Interaction.InputBox(
                "Enter the new delivery status:\n\nScheduled\nPreparing\nOut for Delivery\nDelivered\nCancelled",
                "Update Delivery Status",
                "").Trim();

            if (string.IsNullOrWhiteSpace(newStatus))
                return;

            string[] validStatuses =
            {
                "Scheduled",
                "Preparing",
                "Out for Delivery",
                "Delivered",
                "Cancelled"
            };

            string? matchedStatus = Array.Find(
                validStatuses,
                status => status.Equals(
                    newStatus,
                    StringComparison.OrdinalIgnoreCase));

            if (matchedStatus == null)
            {
                MessageBox.Show(
                    "Invalid status. Please enter one of the listed statuses.",
                    "Invalid Status",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (MessageBox.Show(
                $"Update the selected delivery to '{matchedStatus}'?",
                "Confirm Status Update",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _deliveryService.UpdateDeliveryStatus(
                    deliveryId,
                    matchedStatus,
                    null,
                    "Status updated from Delivery.");

                LoadCurrentView();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to update delivery status.\n\n" + ex.Message,
                    "Update Status Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
