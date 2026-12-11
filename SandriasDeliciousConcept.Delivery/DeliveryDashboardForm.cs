using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace SandriasDeliciousConcept.Delivery
{
    public partial class DeliveryDashboardForm : Form
    {
        private readonly DeliveryService _deliveryService;
        private readonly Button _btnViewHistory;
        private bool _isLoading;

        public DeliveryDashboardForm()
        {
            InitializeComponent();
            _deliveryService = new DeliveryService();

            _btnViewHistory = new Button
            {
                BackColor = Color.White,
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(17, 24, 39),
                Margin = new Padding(0, 0, 8, 0),
                Name = "btnViewHistory",
                Size = new Size(112, 34),
                Text = "View History",
                UseVisualStyleBackColor = false,
                Enabled = false
            };
            _btnViewHistory.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            _btnViewHistory.FlatAppearance.BorderSize = 1;
            _btnViewHistory.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            _btnViewHistory.Click += btnViewHistory_Click;

            pnlRowActions.Controls.Add(_btnViewHistory);
            pnlRowActions.Controls.SetChildIndex(_btnViewHistory, 0);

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
            _btnViewHistory.Enabled = isDeliveriesView && hasSelection;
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
                    FormatApprovedRequestColumns();
                }
                else if (view == "Delivery Personnel")
                {
                    DataTable dt = _deliveryService.GetDeliveryPersonnel();
                    dgvDeliveries.DataSource = FilterTable(dt, keyword);
                    FormatPersonnelColumns();
                }
                else if (view == "Delivery History")
                {
                    DataTable dt = BuildAllDeliveryHistoryTable();
                    dgvDeliveries.DataSource = FilterTable(dt, keyword);
                    FormatHistoryColumns();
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

        private DataTable BuildAllDeliveryHistoryTable()
        {
            DataTable deliveries = _deliveryService.GetAllDeliveries();
            var combined = new DataTable();
            bool schemaInitialized = false;

            foreach (DataRow delRow in deliveries.Rows)
            {
                if (!deliveries.Columns.Contains("DeliveryId") || delRow["DeliveryId"] == DBNull.Value)
                    continue;

                int deliveryId = Convert.ToInt32(delRow["DeliveryId"]);
                string deliveryNumber = deliveries.Columns.Contains("DeliveryNumber")
                    ? Convert.ToString(delRow["DeliveryNumber"]) ?? string.Empty
                    : $"DLV-{deliveryId}";
                string rfNumber = deliveries.Columns.Contains("RfNumber")
                    ? Convert.ToString(delRow["RfNumber"]) ?? string.Empty
                    : string.Empty;

                DataTable hist = _deliveryService.GetDeliveryHistory(deliveryId);

                if (!schemaInitialized)
                {
                    combined.Columns.Add("DeliveryNumber", typeof(string));
                    combined.Columns.Add("RfNumber", typeof(string));
                    foreach (DataColumn col in hist.Columns)
                    {
                        if (!combined.Columns.Contains(col.ColumnName))
                            combined.Columns.Add(col.ColumnName, col.DataType);
                    }
                    schemaInitialized = true;
                }

                foreach (DataRow hRow in hist.Rows)
                {
                    DataRow newRow = combined.NewRow();
                    newRow["DeliveryNumber"] = deliveryNumber;
                    newRow["RfNumber"] = rfNumber;

                    foreach (DataColumn col in hist.Columns)
                    {
                        newRow[col.ColumnName] = hRow[col];
                    }

                    combined.Rows.Add(newRow);
                }
            }

            if (!schemaInitialized)
            {
                combined.Columns.Add("Message", typeof(string));
                combined.Rows.Add("No delivery history records found.");
            }

            return combined;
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

        private void FormatApprovedRequestColumns()
        {
            dgvDeliveries.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            SetColumnVisibility("RfId", false);
            SetColumnHeader("RfNumber", "Approved Request");
            SetColumnHeader("Venue", "Delivery Address / Venue");
        }

        private void FormatPersonnelColumns()
        {
            dgvDeliveries.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            SetColumnVisibility("UserId", false);
            SetColumnHeader("FullName", "Personnel Name");
            SetColumnHeader("Role", "Role");
        }

        private void FormatHistoryColumns()
        {
            dgvDeliveries.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            SetColumnVisibility("HistoryId", false);
            SetColumnVisibility("DeliveryId", false);
            SetColumnVisibility("ChangedBy", false);

            SetColumnHeader("DeliveryNumber", "Delivery Number");
            SetColumnHeader("RfNumber", "RF Number");
            SetColumnHeader("OldStatus", "Previous Status");
            SetColumnHeader("NewStatus", "New Status");
            SetColumnHeader("ChangedByName", "Updated By");
            SetColumnHeader("ChangedAt", "Date & Time");
            SetColumnHeader("Remarks", "Remarks");

            SetColumnFormat("ChangedAt", "MMM dd, yyyy hh:mm tt");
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

        private void btnViewHistory_Click(object? sender, EventArgs e)
        {
            if (dgvDeliveries.CurrentRow == null ||
                !dgvDeliveries.Columns.Contains("DeliveryId"))
            {
                return;
            }

            object? idValue = dgvDeliveries.CurrentRow.Cells["DeliveryId"].Value;
            if (idValue == null ||
                idValue == DBNull.Value ||
                !int.TryParse(idValue.ToString(), out int deliveryId))
            {
                return;
            }

            string deliveryNumber = dgvDeliveries.Columns.Contains("DeliveryNumber")
                ? Convert.ToString(dgvDeliveries.CurrentRow.Cells["DeliveryNumber"].Value) ?? $"DLV-{deliveryId}"
                : $"DLV-{deliveryId}";

            DataTable history = _deliveryService.GetDeliveryHistory(deliveryId);

            using var dlg = new Form
            {
                Text = $"Delivery History — {deliveryNumber}",
                Size = new Size(760, 420),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 9F)
            };

            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                DataSource = history,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None
            };

            dlg.Controls.Add(grid);
            dlg.ShowDialog(this);
        }

        private void btnUpdateStatus_Click(object? sender, EventArgs e)
        {
            if (dgvDeliveries.CurrentRow == null ||
                !dgvDeliveries.Columns.Contains("DeliveryId"))
            {
                MessageBox.Show(
                    "Please select a delivery first.",
                    "No Selection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            object? idValue =
                dgvDeliveries.CurrentRow.Cells["DeliveryId"].Value;

            if (idValue == null ||
                idValue == DBNull.Value ||
                !int.TryParse(idValue.ToString(), out int deliveryId))
            {
                MessageBox.Show(
                    "Invalid delivery selected.",
                    "Delivery",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string currentStatus = string.Empty;

            if (dgvDeliveries.Columns.Contains("Status"))
            {
                currentStatus = Convert.ToString(
                    dgvDeliveries.CurrentRow.Cells["Status"].Value
                ) ?? string.Empty;
            }

            string? newStatus = ShowStatusSelectionDialog(currentStatus);

            if (string.IsNullOrWhiteSpace(newStatus))
                return;

            if (MessageBox.Show(
                $"Update the selected delivery status to '{newStatus}'?",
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
                    newStatus,
                    null,
                    "Status updated from Delivery.");

                MessageBox.Show(
                    "Delivery status updated successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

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

        private string? ShowStatusSelectionDialog(string currentStatus)
        {
            string[] statuses =
            {
        "Scheduled",
        "Preparing",
        "Out for Delivery",
        "Delivered",
        "Cancelled"
    };

            using var dialog = new Form
            {
                Text = "Update Delivery Status",
                Size = new Size(420, 235),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                ShowInTaskbar = false,
                BackColor = Color.White,
                Font = new Font("Segoe UI", 9F)
            };

            var lblStatus = new Label
            {
                Text = "Select the new delivery status:",
                Location = new Point(25, 25),
                AutoSize = true,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(17, 24, 39)
            };

            var cboStatus = new ComboBox
            {
                Location = new Point(25, 65),
                Size = new Size(350, 35),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10F),
                BackColor = Color.White
            };

            cboStatus.Items.AddRange(statuses);

            int currentIndex = Array.FindIndex(
                statuses,
                status => status.Equals(
                    currentStatus,
                    StringComparison.OrdinalIgnoreCase));

            cboStatus.SelectedIndex = currentIndex >= 0
                ? currentIndex
                : 0;

            var btnUpdate = new Button
            {
                Text = "Update Status",
                Size = new Size(125, 38),
                Location = new Point(125, 130),
                BackColor = Color.FromArgb(17, 24, 39),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                DialogResult = DialogResult.OK,
                Cursor = Cursors.Hand
            };

            btnUpdate.FlatAppearance.BorderSize = 0;

            var btnCancel = new Button
            {
                Text = "Cancel",
                Size = new Size(90, 38),
                Location = new Point(260, 130),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(17, 24, 39),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                DialogResult = DialogResult.Cancel,
                Cursor = Cursors.Hand
            };

            btnCancel.FlatAppearance.BorderColor =
                Color.FromArgb(209, 213, 219);

            dialog.Controls.Add(lblStatus);
            dialog.Controls.Add(cboStatus);
            dialog.Controls.Add(btnUpdate);
            dialog.Controls.Add(btnCancel);

            dialog.AcceptButton = btnUpdate;
            dialog.CancelButton = btnCancel;

            if (dialog.ShowDialog(this) != DialogResult.OK)
                return null;

            return cboStatus.SelectedItem?.ToString();
        }

    }
}