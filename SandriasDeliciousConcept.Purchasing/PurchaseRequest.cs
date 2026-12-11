using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using SandriasDeliciousConcept.Contracts;

namespace SandriasDeliciousConcept.Purchasing
{
    public partial class PurchaseRequest : Form
    {
        private readonly PurchaseRequestService _service = new();
        private readonly PrintDocument _printDocument = new();
        private readonly CurrentUser? _user;
        private string _printContent = string.Empty;

        public PurchaseRequest(CurrentUser? user = null)
        {
            InitializeComponent();
            _user = user;

            Load += PurchaseRequest_Load;
            dgvPurchaseRequests.SelectionChanged += DgvPurchaseRequests_SelectionChanged;
            dgvPurchaseRequests.CellClick += (_, _) => UpdateRowActionButtons();
            dgvPurchaseRequests.DataBindingComplete += (_, _) => UpdateRowActionButtons();
            dgvPurchaseRequests.CellFormatting += DgvPurchaseRequests_CellFormatting;
            _printDocument.PrintPage += PrintDocument_PrintPage;
        }

        public void PrepareForDashboard()
        {
            // Kept for backward compatibility.
        }

        private bool CanEditCoreRequest()
        {
            string role = _user?.Role ?? string.Empty;
            return role.Contains("Owner", StringComparison.OrdinalIgnoreCase)
                || role.Contains("Admin", StringComparison.OrdinalIgnoreCase)
                || role.Contains("Requisition", StringComparison.OrdinalIgnoreCase);
        }

        private void PurchaseRequest_Load(object? sender, EventArgs e)
        {
            LoadPurchaseRequests();
        }

        private void DgvPurchaseRequests_SelectionChanged(object? sender, EventArgs e)
        {
            UpdateRowActionButtons();
        }

        private void DgvPurchaseRequests_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            if (dgvPurchaseRequests.Columns[e.ColumnIndex].Name == "RequestStatus" && e.Value != null)
            {
                string status = e.Value.ToString() ?? string.Empty;
                e.CellStyle!.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

                if (status.Equals("Approved", StringComparison.OrdinalIgnoreCase))
                {
                    e.CellStyle.ForeColor = Color.FromArgb(22, 101, 52);
                    e.CellStyle.BackColor = Color.FromArgb(220, 252, 231);
                }
                else if (status.Equals("Pending", StringComparison.OrdinalIgnoreCase))
                {
                    e.CellStyle.ForeColor = Color.FromArgb(146, 64, 14);
                    e.CellStyle.BackColor = Color.FromArgb(254, 243, 199);
                }
                else if (status.Equals("Rejected", StringComparison.OrdinalIgnoreCase))
                {
                    e.CellStyle.ForeColor = Color.FromArgb(153, 27, 27);
                    e.CellStyle.BackColor = Color.FromArgb(254, 226, 226);
                }
            }
        }

        private void UpdateRowActionButtons()
        {
            bool hasSelection =
                dgvPurchaseRequests.Rows.Count > 0 &&
                (dgvPurchaseRequests.CurrentRow != null || dgvPurchaseRequests.SelectedRows.Count > 0);

            btnViewDetails.Enabled = hasSelection;
            btnEditRequest.Enabled = hasSelection;
            btnApproveRequest.Enabled = hasSelection;
            btnPrintRequest.Enabled = hasSelection;

            btnEditRequest.Text = CanEditCoreRequest()
                ? "Edit Request"
                : "Edit Remarks";
        }

        private void LoadPurchaseRequests()
        {
            try
            {
                DataTable dt = _service.GetAllPurchaseRequests();
                dgvPurchaseRequests.DataSource = dt;

                FormatGrid();

                if (dgvPurchaseRequests.Rows.Count > 0)
                {
                    dgvPurchaseRequests.Rows[0].Selected = true;
                }

                UpdateRowActionButtons();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load purchase requests.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void FormatGrid()
        {
            foreach (var hidden in new[] { "PurchaseRequestID", "RFId" })
            {
                if (dgvPurchaseRequests.Columns.Contains(hidden))
                    dgvPurchaseRequests.Columns[hidden]!.Visible = false;
            }

            if (dgvPurchaseRequests.Columns.Contains("PRNumber"))
                dgvPurchaseRequests.Columns["PRNumber"]!.HeaderText = "PR Number";

            if (dgvPurchaseRequests.Columns.Contains("RequisitionReference"))
                dgvPurchaseRequests.Columns["RequisitionReference"]!.HeaderText = "RF Reference";

            if (dgvPurchaseRequests.Columns.Contains("RequestedBy"))
                dgvPurchaseRequests.Columns["RequestedBy"]!.HeaderText = "Requested By";

            if (dgvPurchaseRequests.Columns.Contains("RequestDate"))
            {
                dgvPurchaseRequests.Columns["RequestDate"]!.HeaderText = "Request Date";
                dgvPurchaseRequests.Columns["RequestDate"]!.DefaultCellStyle.Format = "MMM dd, yyyy";
            }

            if (dgvPurchaseRequests.Columns.Contains("RequiredDate"))
            {
                dgvPurchaseRequests.Columns["RequiredDate"]!.HeaderText = "Required Date";
                dgvPurchaseRequests.Columns["RequiredDate"]!.DefaultCellStyle.Format = "MMM dd, yyyy";
            }

            if (dgvPurchaseRequests.Columns.Contains("EstimatedBudget"))
            {
                dgvPurchaseRequests.Columns["EstimatedBudget"]!.HeaderText = "Est. Budget";
                dgvPurchaseRequests.Columns["EstimatedBudget"]!.DefaultCellStyle.Format = "N2";
            }

            if (dgvPurchaseRequests.Columns.Contains("TotalEstimatedAmount"))
            {
                dgvPurchaseRequests.Columns["TotalEstimatedAmount"]!.HeaderText = "Est. Amount";
                dgvPurchaseRequests.Columns["TotalEstimatedAmount"]!.DefaultCellStyle.Format = "N2";
            }

            if (dgvPurchaseRequests.Columns.Contains("RequestStatus"))
                dgvPurchaseRequests.Columns["RequestStatus"]!.HeaderText = "Status";

            if (dgvPurchaseRequests.Columns.Contains("ApprovedBy"))
                dgvPurchaseRequests.Columns["ApprovedBy"]!.HeaderText = "Approved By";

            if (dgvPurchaseRequests.Columns.Contains("ApprovalDate"))
            {
                dgvPurchaseRequests.Columns["ApprovalDate"]!.HeaderText = "Approval Date";
                dgvPurchaseRequests.Columns["ApprovalDate"]!.DefaultCellStyle.Format = "MMM dd, yyyy";
            }
        }

        private int GetSelectedRequestID()
        {
            if (dgvPurchaseRequests.CurrentRow == null)
            {
                MessageBox.Show(
                    "Please select a purchase request first.",
                    "No Selection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return 0;
            }

            if (!dgvPurchaseRequests.Columns.Contains("PurchaseRequestID"))
            {
                MessageBox.Show(
                    "The PurchaseRequestID column was not returned by the database.",
                    "Missing Column",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return 0;
            }

            object? value = dgvPurchaseRequests.CurrentRow.Cells["PurchaseRequestID"].Value;

            if (value == null ||
                value == DBNull.Value ||
                !int.TryParse(value.ToString(), out int id))
            {
                MessageBox.Show(
                    "Unable to identify the selected request.",
                    "Invalid Selection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return 0;
            }

            return id;
        }

        private void btnSearch_Click(object? sender, EventArgs e) => SearchPurchaseRequests();
        private void txtSearch_TextChanged(object? sender, EventArgs e) => SearchPurchaseRequests();

        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadPurchaseRequests();
        }

        private void SearchPurchaseRequests()
        {
            try
            {
                string keyword = txtSearch.Text.Trim();
                DataTable dt = string.IsNullOrWhiteSpace(keyword)
                    ? _service.GetAllPurchaseRequests()
                    : _service.SearchPurchaseRequests(keyword);

                dgvPurchaseRequests.DataSource = dt;
                FormatGrid();
                UpdateRowActionButtons();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Search failed.\n\n" + ex.Message,
                    "Search Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnNewRequest_Click(object? sender, EventArgs e)
        {
            OpenRequestEditor(existingRequestId: null);
        }

        private void btnLoadRequisition_Click(object? sender, EventArgs e)
        {
            OpenRequestEditor(existingRequestId: null, autoLoadShortages: true);
        }

        private void btnEditRequest_Click(object? sender, EventArgs e)
        {
            int requestID = GetSelectedRequestID();
            if (requestID == 0) return;

            OpenRequestEditor(existingRequestId: requestID);
        }

        private void btnApproveRequest_Click(object? sender, EventArgs e)
        {
            int requestID = GetSelectedRequestID();
            if (requestID == 0) return;

            try
            {
                DataSet ds = _service.GetPurchaseRequestById(requestID);
                if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                {
                    MessageBox.Show("Purchase request not found.");
                    return;
                }

                DataRow row = ds.Tables[0].Rows[0];
                string prNumber = GetString(row, "PRNumber");
                string currentStatus = GetString(row, "RequestStatus");

                if (string.Equals(currentStatus, "Approved", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show(
                        $"Purchase Request {prNumber} is already approved.",
                        "Already Approved",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                DialogResult confirm = MessageBox.Show(
                    $"Approve Purchase Request {prNumber}?\n\n" +
                    $"Requested By: {GetString(row, "RequestedBy")}\n" +
                    $"Purpose: {GetString(row, "Purpose")}\n\n" +
                    "Once approved, it will be available in Purchase Orders.",
                    "Approve Purchase Request",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes) return;

                _service.UpdatePurchaseRequestStatus(requestID, "Approved");

                MessageBox.Show(
                    $"Purchase Request {prNumber} has been approved and is ready for Purchase Order creation.",
                    "Approved",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadPurchaseRequests();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to approve purchase request.\n\n" + ex.Message,
                    "Approval Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private static Button CreateStyledButton(string text, Point location, Size size, bool primary = false, bool success = false)
        {
            var btn = new Button
            {
                Text = text,
                Location = location,
                Size = size,
                Cursor = Cursors.Hand,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                UseVisualStyleBackColor = false
            };

            if (success)
            {
                btn.BackColor = Color.FromArgb(22, 163, 74);
                btn.ForeColor = Color.White;
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            }
            else if (primary)
            {
                btn.BackColor = Color.FromArgb(17, 24, 39);
                btn.ForeColor = Color.White;
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(31, 41, 55);
            }
            else
            {
                btn.BackColor = Color.White;
                btn.ForeColor = Color.FromArgb(17, 24, 39);
                btn.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
                btn.FlatAppearance.BorderSize = 1;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(243, 244, 246);
            }

            return btn;
        }

        private void OpenRequestEditor(int? existingRequestId, bool autoLoadShortages = false)
        {
            bool isNew = !existingRequestId.HasValue;
            bool canEditCore = isNew || CanEditCoreRequest();

            DataRow? existingHeader = null;
            DataTable? existingItems = null;
            string existingRemarks = string.Empty;

            if (!isNew)
            {
                DataSet ds = _service.GetPurchaseRequestById(existingRequestId!.Value);
                if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                {
                    MessageBox.Show("Purchase request not found.");
                    return;
                }

                existingHeader = ds.Tables[0].Rows[0];
                existingItems = _service.GetPurchaseRequestItems(existingRequestId.Value);
                existingRemarks = _service.GetPurchaseRequestRemarks(existingRequestId.Value);
            }

            using var dlg = new Form
            {
                Text = isNew
                    ? "New Purchase Request"
                    : canEditCore
                        ? $"Edit Purchase Request — {GetString(existingHeader!, "PRNumber")}"
                        : $"Review Purchase Request & Remarks — {GetString(existingHeader!, "PRNumber")}",
                Size = new Size(900, 645),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.FromArgb(243, 244, 246),
                Font = new Font("Segoe UI", 9F)
            };

            var grpHeader = new GroupBox
            {
                Text = canEditCore
                    ? "Request Information"
                    : "Request Information (Core Fields Locked — Purchasing Can Edit Remarks & Approve)",
                Location = new Point(16, 14),
                Size = new Size(852, 180),
                BackColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(17, 24, 39)
            };

            var regularFont = new Font("Segoe UI", 9F, FontStyle.Regular);

            var lblReqBy = new Label { Text = "Requested By:", Location = new Point(16, 30), AutoSize = true, Font = regularFont };
            var txtReqBy = new TextBox
            {
                Location = new Point(118, 27),
                Size = new Size(275, 23),
                Font = regularFont,
                Text = isNew
                    ? (_user?.FullName ?? string.Empty)
                    : GetString(existingHeader!, "RequestedBy"),
                ReadOnly = !canEditCore
            };

            var lblReqDate = new Label { Text = "Required Date:", Location = new Point(420, 30), AutoSize = true, Font = regularFont };
            var chkHasDate = new CheckBox
            {
                Location = new Point(518, 29),
                Size = new Size(18, 20),
                Checked = isNew || DateTime.TryParse(GetString(existingHeader!, "RequiredDate"), out _),
                Enabled = canEditCore
            };
            var dtpRequired = new DateTimePicker
            {
                Location = new Point(540, 27),
                Size = new Size(292, 23),
                Font = regularFont,
                Format = DateTimePickerFormat.Short,
                Enabled = canEditCore && chkHasDate.Checked
            };
            if (!isNew && DateTime.TryParse(GetString(existingHeader!, "RequiredDate"), out DateTime savedDate))
                dtpRequired.Value = savedDate;
            else
                dtpRequired.Value = DateTime.Today.AddDays(3);

            chkHasDate.CheckedChanged += (_, _) => dtpRequired.Enabled = canEditCore && chkHasDate.Checked;

            var lblPurpose = new Label { Text = "Purpose:", Location = new Point(16, 62), AutoSize = true, Font = regularFont };
            var txtPurpose = new TextBox
            {
                Location = new Point(118, 59),
                Size = new Size(275, 23),
                Font = regularFont,
                Text = isNew ? string.Empty : GetString(existingHeader!, "Purpose"),
                ReadOnly = !canEditCore
            };

            var lblBudget = new Label { Text = "Est. Budget:", Location = new Point(420, 62), AutoSize = true, Font = regularFont };
            var txtBudget = new TextBox
            {
                Location = new Point(518, 59),
                Size = new Size(140, 23),
                Font = regularFont,
                Text = isNew ? string.Empty : GetDecimalString(existingHeader!, "EstimatedBudget"),
                ReadOnly = !canEditCore
            };

            var lblRfRef = new Label { Text = "RF Ref:", Location = new Point(672, 62), AutoSize = true, Font = regularFont };
            var txtRfRef = new TextBox
            {
                Location = new Point(724, 59),
                Size = new Size(108, 23),
                Font = regularFont,
                Text = isNew ? string.Empty : GetString(existingHeader!, "RequisitionReference"),
                ReadOnly = true
            };

            var lblRemarks = new Label { Text = "Remarks:", Location = new Point(16, 96), AutoSize = true, Font = regularFont };
            var txtRemarks = new TextBox
            {
                Location = new Point(118, 93),
                Size = new Size(714, 70),
                Font = regularFont,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                PlaceholderText = "Add or update purchasing remarks here...",
                Text = existingRemarks
            };

            grpHeader.Controls.AddRange(new Control[]
            {
                lblReqBy, txtReqBy, lblReqDate, chkHasDate, dtpRequired,
                lblPurpose, txtPurpose, lblBudget, txtBudget, lblRfRef, txtRfRef,
                lblRemarks, txtRemarks
            });

            var grpItems = new GroupBox
            {
                Text = "Request Items (Units & Item Remarks)",
                Location = new Point(16, 204),
                Size = new Size(852, 338),
                BackColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(17, 24, 39)
            };

            var lblItem = new Label { Text = "Item:", Location = new Point(16, 30), AutoSize = true, Font = regularFont };
            var txtItemName = new TextBox { Location = new Point(54, 27), Size = new Size(190, 23), Font = regularFont, PlaceholderText = "Item name" };

            var lblQty = new Label { Text = "Qty:", Location = new Point(252, 30), AutoSize = true, Font = regularFont };
            var nudQty = new NumericUpDown
            {
                Location = new Point(284, 27),
                Size = new Size(74, 23),
                Font = regularFont,
                DecimalPlaces = 2,
                Minimum = 0.01M,
                Maximum = 100000M,
                Value = 1M
            };

            var lblUnit = new Label { Text = "Unit:", Location = new Point(366, 30), AutoSize = true, Font = regularFont };
            var cmbUnit = new ComboBox
            {
                Location = new Point(402, 27),
                Size = new Size(88, 23),
                Font = regularFont,
                DropDownStyle = ComboBoxStyle.DropDown
            };
            cmbUnit.Items.AddRange(new object[]
            {
                "pcs", "kg", "g", "liters", "ml", "packs", "boxes", "bottles", "cans", "sacks"
            });
            cmbUnit.SelectedIndex = 0;

            var lblPrice = new Label { Text = "Est. Price:", Location = new Point(498, 30), AutoSize = true, Font = regularFont };
            var nudPrice = new NumericUpDown
            {
                Location = new Point(560, 27),
                Size = new Size(86, 23),
                Font = regularFont,
                DecimalPlaces = 2,
                Minimum = 0M,
                Maximum = 1000000M
            };

            var btnAddLine = CreateStyledButton("Add Item", new Point(654, 24), new Size(86, 29), primary: true);
            btnAddLine.Enabled = canEditCore;

            var btnRemoveLine = CreateStyledButton("Remove", new Point(746, 24), new Size(88, 29));
            btnRemoveLine.Enabled = canEditCore;

            lblItem.Enabled = txtItemName.Enabled = lblQty.Enabled = nudQty.Enabled =
                lblUnit.Enabled = cmbUnit.Enabled = lblPrice.Enabled = nudPrice.Enabled = canEditCore;

            var itemsTable = new DataTable();
            itemsTable.Columns.Add("RequestItemID", typeof(int));
            itemsTable.Columns.Add("ItemCode", typeof(string));
            itemsTable.Columns.Add("ItemName", typeof(string));
            itemsTable.Columns.Add("Quantity", typeof(decimal));
            itemsTable.Columns.Add("Unit", typeof(string));
            itemsTable.Columns.Add("EstimatedUnitPrice", typeof(decimal));
            itemsTable.Columns.Add("Remarks", typeof(string));
            itemsTable.Columns.Add("RfItemId", typeof(int));

            if (existingItems != null)
            {
                foreach (DataRow r in existingItems.Rows)
                {
                    itemsTable.Rows.Add(
                        r.Table.Columns.Contains("RequestItemID") && r["RequestItemID"] != DBNull.Value ? Convert.ToInt32(r["RequestItemID"]) : 0,
                        GetString(r, "ItemCode"),
                        GetString(r, "ItemName"),
                        r.Table.Columns.Contains("Quantity") && r["Quantity"] != DBNull.Value ? Convert.ToDecimal(r["Quantity"]) : 0m,
                        string.IsNullOrWhiteSpace(GetString(r, "Unit")) ? "pcs" : GetString(r, "Unit"),
                        r.Table.Columns.Contains("EstimatedUnitPrice") && r["EstimatedUnitPrice"] != DBNull.Value ? Convert.ToDecimal(r["EstimatedUnitPrice"]) : 0m,
                        GetString(r, "Remarks"),
                        DBNull.Value);
                }
            }

            var dgvItems = new DataGridView
            {
                Location = new Point(16, 62),
                Size = new Size(818, 260),
                DataSource = itemsTable,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = regularFont
            };
            dgvItems.ColumnHeadersHeight = 34;
            dgvItems.RowTemplate.Height = 32;

            dgvItems.DataBindingComplete += (_, _) =>
            {
                if (dgvItems.Columns.Contains("RequestItemID")) dgvItems.Columns["RequestItemID"]!.Visible = false;
                if (dgvItems.Columns.Contains("RfItemId")) dgvItems.Columns["RfItemId"]!.Visible = false;

                foreach (DataGridViewColumn col in dgvItems.Columns)
                {
                    col.ReadOnly = col.Name != "Remarks" && !canEditCore;
                }

                if (dgvItems.Columns.Contains("ItemCode")) dgvItems.Columns["ItemCode"]!.HeaderText = "Code";
                if (dgvItems.Columns.Contains("ItemName")) dgvItems.Columns["ItemName"]!.HeaderText = "Item Name";
                if (dgvItems.Columns.Contains("Quantity"))
                {
                    dgvItems.Columns["Quantity"]!.HeaderText = "Quantity";
                    dgvItems.Columns["Quantity"]!.DefaultCellStyle.Format = "N2";
                }
                if (dgvItems.Columns.Contains("Unit")) dgvItems.Columns["Unit"]!.HeaderText = "Unit";
                if (dgvItems.Columns.Contains("EstimatedUnitPrice"))
                {
                    dgvItems.Columns["EstimatedUnitPrice"]!.HeaderText = "Est. Unit Price";
                    dgvItems.Columns["EstimatedUnitPrice"]!.DefaultCellStyle.Format = "N2";
                }
                if (dgvItems.Columns.Contains("Remarks")) dgvItems.Columns["Remarks"]!.HeaderText = "Item Remarks (Editable)";
            };

            btnAddLine.Click += (_, _) =>
            {
                if (string.IsNullOrWhiteSpace(txtItemName.Text))
                {
                    MessageBox.Show("Enter an item name.", "Missing Item", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtItemName.Focus();
                    return;
                }

                string unit = string.IsNullOrWhiteSpace(cmbUnit.Text) ? "pcs" : cmbUnit.Text.Trim();
                itemsTable.Rows.Add(
                    0,
                    string.Empty,
                    txtItemName.Text.Trim(),
                    nudQty.Value,
                    unit,
                    nudPrice.Value,
                    string.Empty,
                    DBNull.Value);

                txtItemName.Clear();
                nudQty.Value = 1M;
                nudPrice.Value = 0M;
                txtItemName.Focus();
            };

            var deletedItemIds = new List<int>();
            btnRemoveLine.Click += (_, _) =>
            {
                if (dgvItems.CurrentRow?.DataBoundItem is DataRowView drv)
                {
                    int itemId = drv["RequestItemID"] != DBNull.Value ? Convert.ToInt32(drv["RequestItemID"]) : 0;
                    if (itemId > 0) deletedItemIds.Add(itemId);
                    drv.Row.Delete();
                }
            };

            grpItems.Controls.AddRange(new Control[]
            {
                lblItem, txtItemName, lblQty, nudQty, lblUnit, cmbUnit,
                lblPrice, nudPrice, btnAddLine, btnRemoveLine, dgvItems
            });

            int? loadedShortageRfId = null;

            var btnLoadShortagesInForm = CreateStyledButton("Load Open Shortages", new Point(16, 556), new Size(165, 34));
            btnLoadShortagesInForm.Visible = isNew;

            void LoadShortagesIntoDialog()
            {
                var inventory = PurchasingContext.Inventory;
                var requisitions = PurchasingContext.Requisition;

                if (requisitions is null)
                {
                    MessageBox.Show("Purchasing is not connected to Requisition.", "Not Connected",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 1. First check Inventory open shortages
                var shortages = inventory?.GetOpenShortages() ?? Array.Empty<ShortageDto>();
                if (shortages.Count > 0)
                {
                    var groups = shortages.GroupBy(s => s.RfId).ToList();
                    var selectedGroup = groups[0];

                    if (groups.Count > 1)
                    {
                        using var picker = new Form
                        {
                            Text = "Select Requisition Shortage",
                            Size = new Size(390, 170),
                            StartPosition = FormStartPosition.CenterParent,
                            FormBorderStyle = FormBorderStyle.FixedDialog,
                            MaximizeBox = false,
                            MinimizeBox = false,
                            Font = regularFont
                        };

                        var cmbRf = new ComboBox
                        {
                            Location = new Point(16, 22),
                            Size = new Size(340, 23),
                            DropDownStyle = ComboBoxStyle.DropDownList
                        };
                        foreach (var g in groups)
                            cmbRf.Items.Add($"{g.First().RfNumber} ({g.Count()} short item(s))");
                        cmbRf.SelectedIndex = 0;

                        var btnOk = CreateStyledButton("Load", new Point(196, 72), new Size(76, 30), primary: true);
                        btnOk.DialogResult = DialogResult.OK;
                        var btnNo = CreateStyledButton("Cancel", new Point(280, 72), new Size(76, 30));
                        btnNo.DialogResult = DialogResult.Cancel;

                        picker.Controls.AddRange(new Control[] { cmbRf, btnOk, btnNo });
                        picker.AcceptButton = btnOk;
                        picker.CancelButton = btnNo;

                        if (picker.ShowDialog(dlg) != DialogResult.OK) return;
                        selectedGroup = groups[cmbRf.SelectedIndex];
                    }

                    int rfId = selectedGroup.Key;
                    var rf = requisitions.GetById(rfId);
                    if (rf is null) return;

                    loadedShortageRfId = rfId;
                    txtRfRef.Text = rf.RfNumber;
                    if (!string.IsNullOrWhiteSpace(rf.Requester)) txtReqBy.Text = rf.Requester;
                    if (!string.IsNullOrWhiteSpace(rf.Purpose)) txtPurpose.Text = rf.Purpose;
                    if (rf.ApprovedBudget.HasValue) txtBudget.Text = rf.ApprovedBudget.Value.ToString("N2");
                    if (rf.RequiredDate.HasValue)
                    {
                        chkHasDate.Checked = true;
                        dtpRequired.Value = rf.RequiredDate.Value;
                    }
                    if (string.IsNullOrWhiteSpace(txtRemarks.Text))
                        txtRemarks.Text = $"Shortage restock for {rf.RfNumber}";

                    itemsTable.Rows.Clear();
                    foreach (var s in selectedGroup)
                    {
                        itemsTable.Rows.Add(
                            0,
                            string.Empty,
                            s.ItemName,
                            s.ShortBy,
                            string.IsNullOrWhiteSpace(s.Unit) ? "pcs" : s.Unit,
                            0m,
                            "Shortage from Inventory",
                            DBNull.Value);
                    }
                    return;
                }

                // 2. Fallback: Load directly from Approved / PendingFulfillment Requisitions
                var activeRfs = requisitions.GetAll()
                    .Where(r => r.Status is RequisitionStatus.Approved or RequisitionStatus.PendingFulfillment)
                    .ToList();

                if (activeRfs.Count == 0)
                {
                    MessageBox.Show(
                        "There are no open shortages or approved requisitions right now.",
                        "Nothing to Load",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                var selectedRfSummary = activeRfs[0];
                if (activeRfs.Count > 1)
                {
                    using var picker = new Form
                    {
                        Text = "Select Requisition to Load",
                        Size = new Size(410, 170),
                        StartPosition = FormStartPosition.CenterParent,
                        FormBorderStyle = FormBorderStyle.FixedDialog,
                        MaximizeBox = false,
                        MinimizeBox = false,
                        Font = regularFont
                    };

                    var cmbRf = new ComboBox
                    {
                        Location = new Point(16, 22),
                        Size = new Size(360, 23),
                        DropDownStyle = ComboBoxStyle.DropDownList
                    };
                    foreach (var r in activeRfs)
                        cmbRf.Items.Add($"{r.RfNumber} — {r.CustomerName} ({r.Status})");
                    cmbRf.SelectedIndex = 0;

                    var btnOk = CreateStyledButton("Load", new Point(216, 72), new Size(76, 30), primary: true);
                    btnOk.DialogResult = DialogResult.OK;
                    var btnNo = CreateStyledButton("Cancel", new Point(300, 72), new Size(76, 30));
                    btnNo.DialogResult = DialogResult.Cancel;

                    picker.Controls.AddRange(new Control[] { cmbRf, btnOk, btnNo });
                    picker.AcceptButton = btnOk;
                    picker.CancelButton = btnNo;

                    if (picker.ShowDialog(dlg) != DialogResult.OK) return;
                    selectedRfSummary = activeRfs[cmbRf.SelectedIndex];
                }

                var fullRf = requisitions.GetById(selectedRfSummary.RfId);
                if (fullRf is null) return;

                loadedShortageRfId = fullRf.RfId;
                txtRfRef.Text = fullRf.RfNumber;
                if (!string.IsNullOrWhiteSpace(fullRf.Requester)) txtReqBy.Text = fullRf.Requester;
                if (!string.IsNullOrWhiteSpace(fullRf.Purpose)) txtPurpose.Text = fullRf.Purpose;
                if (fullRf.ApprovedBudget.HasValue) txtBudget.Text = fullRf.ApprovedBudget.Value.ToString("N2");
                if (fullRf.RequiredDate.HasValue)
                {
                    chkHasDate.Checked = true;
                    dtpRequired.Value = fullRf.RequiredDate.Value;
                }
                if (string.IsNullOrWhiteSpace(txtRemarks.Text))
                    txtRemarks.Text = $"Items from {fullRf.RfNumber}";

                itemsTable.Rows.Clear();
                foreach (var it in fullRf.Items)
                {
                    itemsTable.Rows.Add(
                        0,
                        string.Empty,
                        it.ItemName,
                        it.Quantity,
                        string.IsNullOrWhiteSpace(it.Unit) ? "pcs" : it.Unit,
                        0m,
                        $"From {fullRf.RfNumber}",
                        DBNull.Value);
                }
            }

            btnLoadShortagesInForm.Click += (_, _) => LoadShortagesIntoDialog();

            var btnApproveInDialog = CreateStyledButton("Approve Request", new Point(518, 556), new Size(140, 34), success: true);
            btnApproveInDialog.Visible = !isNew;

            var btnSave = CreateStyledButton(isNew ? "Create Request" : "Save Changes", new Point(666, 556), new Size(116, 34), primary: true);

            var btnCancel = CreateStyledButton("Close", new Point(790, 556), new Size(78, 34));
            btnCancel.DialogResult = DialogResult.Cancel;

            bool SaveDialogData(bool alsoApprove)
            {
                if (string.IsNullOrWhiteSpace(txtReqBy.Text))
                {
                    MessageBox.Show("Requested By is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtReqBy.Focus();
                    return false;
                }

                decimal? budget = null;
                if (!string.IsNullOrWhiteSpace(txtBudget.Text))
                {
                    if (!decimal.TryParse(txtBudget.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal parsedBudget) || parsedBudget < 0)
                    {
                        MessageBox.Show("Please enter a valid estimated budget.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtBudget.Focus();
                        return false;
                    }
                    budget = parsedBudget;
                }

                DateTime? reqDate = chkHasDate.Checked ? dtpRequired.Value.Date : null;

                if (isNew)
                {
                    string prNumber = "PR-" + DateTime.Now.ToString("yyyyMMddHHmmss");
                    int newId = _service.AddPurchaseRequest(
                        prNumber,
                        string.IsNullOrWhiteSpace(txtRfRef.Text) ? null : txtRfRef.Text.Trim(),
                        txtReqBy.Text.Trim(),
                        DateTime.Now,
                        reqDate,
                        string.IsNullOrWhiteSpace(txtPurpose.Text) ? null : txtPurpose.Text.Trim(),
                        budget,
                        loadedShortageRfId,
                        txtRemarks.Text);

                    if (newId <= 0)
                    {
                        MessageBox.Show("The purchase request was not created.", "Save Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }

                    foreach (DataRow itemRow in itemsTable.Rows)
                    {
                        if (itemRow.RowState == DataRowState.Deleted) continue;

                        decimal unitPrice = itemRow["EstimatedUnitPrice"] != DBNull.Value
                            ? Convert.ToDecimal(itemRow["EstimatedUnitPrice"])
                            : 0m;

                        _service.AddPurchaseRequestItem(
                            newId,
                            Convert.ToString(itemRow["ItemCode"]),
                            Convert.ToString(itemRow["ItemName"]) ?? string.Empty,
                            Convert.ToDecimal(itemRow["Quantity"]),
                            Convert.ToString(itemRow["Unit"]) ?? "pcs",
                            unitPrice > 0 ? unitPrice : null,
                            Convert.ToString(itemRow["Remarks"]),
                            null);
                    }

                    if (loadedShortageRfId.HasValue)
                    {
                        PurchasingContext.Inventory?.MarkShortagesOrdered(loadedShortageRfId.Value);
                    }

                    MessageBox.Show(
                        $"Purchase request created successfully.\n\nPR Number: {prNumber}",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    int reqId = existingRequestId!.Value;

                    if (canEditCore)
                    {
                        _service.UpdatePurchaseRequest(
                            reqId,
                            string.IsNullOrWhiteSpace(txtRfRef.Text) ? null : txtRfRef.Text.Trim(),
                            txtReqBy.Text.Trim(),
                            reqDate,
                            string.IsNullOrWhiteSpace(txtPurpose.Text) ? null : txtPurpose.Text.Trim(),
                            budget,
                            txtRemarks.Text);

                        foreach (int delId in deletedItemIds)
                        {
                            _service.DeletePurchaseRequestItem(delId);
                        }

                        foreach (DataRow itemRow in itemsTable.Rows)
                        {
                            if (itemRow.RowState == DataRowState.Deleted) continue;

                            int existingItemId = itemRow["RequestItemID"] != DBNull.Value
                                ? Convert.ToInt32(itemRow["RequestItemID"])
                                : 0;

                            if (existingItemId > 0)
                            {
                                _service.UpdatePurchaseRequestItemRemarks(
                                    existingItemId,
                                    Convert.ToString(itemRow["Remarks"]));
                            }
                            else
                            {
                                decimal unitPrice = itemRow["EstimatedUnitPrice"] != DBNull.Value
                                    ? Convert.ToDecimal(itemRow["EstimatedUnitPrice"])
                                    : 0m;

                                _service.AddPurchaseRequestItem(
                                    reqId,
                                    Convert.ToString(itemRow["ItemCode"]),
                                    Convert.ToString(itemRow["ItemName"]) ?? string.Empty,
                                    Convert.ToDecimal(itemRow["Quantity"]),
                                    Convert.ToString(itemRow["Unit"]) ?? "pcs",
                                    unitPrice > 0 ? unitPrice : null,
                                    Convert.ToString(itemRow["Remarks"]),
                                    null);
                            }
                        }
                    }
                    else
                    {
                        _service.UpdatePurchaseRequestRemarks(reqId, txtRemarks.Text);

                        foreach (DataRow itemRow in itemsTable.Rows)
                        {
                            if (itemRow.RowState == DataRowState.Deleted) continue;

                            int existingItemId = itemRow["RequestItemID"] != DBNull.Value
                                ? Convert.ToInt32(itemRow["RequestItemID"])
                                : 0;

                            if (existingItemId > 0)
                            {
                                _service.UpdatePurchaseRequestItemRemarks(
                                    existingItemId,
                                    Convert.ToString(itemRow["Remarks"]));
                            }
                        }
                    }

                    if (alsoApprove)
                    {
                        _service.UpdatePurchaseRequestStatus(reqId, "Approved");
                    }

                    MessageBox.Show(
                        alsoApprove
                            ? "Purchase request remarks saved and status set to Approved."
                            : "Purchase request updated successfully.",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }

                return true;
            }

            btnSave.Click += (_, _) =>
            {
                try
                {
                    if (SaveDialogData(alsoApprove: false))
                    {
                        dlg.DialogResult = DialogResult.OK;
                        dlg.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Unable to save purchase request.\n\n" + ex.Message, "Save Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            btnApproveInDialog.Click += (_, _) =>
            {
                try
                {
                    if (SaveDialogData(alsoApprove: true))
                    {
                        dlg.DialogResult = DialogResult.OK;
                        dlg.Close();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Unable to approve purchase request.\n\n" + ex.Message, "Approval Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            dlg.Controls.AddRange(new Control[]
            {
                grpHeader, grpItems, btnLoadShortagesInForm, btnApproveInDialog, btnSave, btnCancel
            });
            dlg.CancelButton = btnCancel;

            if (autoLoadShortages)
            {
                dlg.Shown += (_, _) => LoadShortagesIntoDialog();
            }

            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                LoadPurchaseRequests();
            }
        }

        private void btnViewDetails_Click(object? sender, EventArgs e)
        {
            int requestID = GetSelectedRequestID();
            if (requestID == 0) return;

            try
            {
                DataSet ds = _service.GetPurchaseRequestById(requestID);
                if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                {
                    MessageBox.Show("Purchase request not found.");
                    return;
                }

                DataRow row = ds.Tables[0].Rows[0];
                string remarks = _service.GetPurchaseRequestRemarks(requestID);

                string details =
                    "PURCHASE REQUEST DETAILS\n\n" +
                    "PR Number: " + GetString(row, "PRNumber") + "\n" +
                    "Requester: " + GetString(row, "RequestedBy") + "\n" +
                    "Request Date: " + GetDateString(row, "RequestDate") + "\n" +
                    "Required Date: " + GetDateString(row, "RequiredDate") + "\n" +
                    "Purpose: " + GetString(row, "Purpose") + "\n" +
                    "Estimated Budget: " + GetDecimalString(row, "EstimatedBudget") + "\n" +
                    "Total Estimated Amount: " + GetDecimalString(row, "TotalEstimatedAmount") + "\n" +
                    "Status: " + GetString(row, "RequestStatus") + "\n" +
                    "Remarks: " + remarks + "\n\n" +
                    "REQUEST ITEMS\n";

                DataTable items = _service.GetPurchaseRequestItems(requestID);
                if (items.Rows.Count == 0)
                {
                    details += "\nNo items recorded.";
                }
                else
                {
                    foreach (DataRow item in items.Rows)
                    {
                        details +=
                            "\nItem: " + GetString(item, "ItemName") +
                            "\nItem Code: " + GetString(item, "ItemCode") +
                            "\nQuantity: " + GetDecimalString(item, "Quantity") + " " + GetString(item, "Unit") +
                            "\nEstimated Unit Price: " + GetDecimalString(item, "EstimatedUnitPrice") +
                            "\nEstimated Subtotal: " + GetDecimalString(item, "EstimatedSubtotal") +
                            "\nRemarks: " + GetString(item, "Remarks") +
                            "\n------------------------------\n";
                    }
                }

                MessageBox.Show(
                    details,
                    "Purchase Request Details",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to retrieve request details.\n\n" + ex.Message,
                    "Details Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnPrintRequest_Click(object? sender, EventArgs e)
        {
            int requestID = GetSelectedRequestID();
            if (requestID == 0) return;

            try
            {
                DataSet ds = _service.GetPurchaseRequestById(requestID);
                if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                {
                    MessageBox.Show("Purchase request not found.");
                    return;
                }

                DataRow row = ds.Tables[0].Rows[0];
                string remarks = _service.GetPurchaseRequestRemarks(requestID);

                _printContent =
                    "SANDRIA'S DELICIOUS CONCEPT\n" +
                    "PURCHASE REQUEST\n\n" +
                    "PR Number: " + GetString(row, "PRNumber") + "\n" +
                    "Requester: " + GetString(row, "RequestedBy") + "\n" +
                    "Request Date: " + GetDateString(row, "RequestDate") + "\n" +
                    "Required Date: " + GetDateString(row, "RequiredDate") + "\n" +
                    "Purpose: " + GetString(row, "Purpose") + "\n" +
                    "Estimated Budget: " + GetDecimalString(row, "EstimatedBudget") + "\n" +
                    "Total Estimated Amount: " + GetDecimalString(row, "TotalEstimatedAmount") + "\n" +
                    "Status: " + GetString(row, "RequestStatus") + "\n" +
                    "Remarks: " + remarks + "\n\n" +
                    "REQUEST ITEMS\n" +
                    "------------------------------------------\n";

                DataTable items = _service.GetPurchaseRequestItems(requestID);
                foreach (DataRow item in items.Rows)
                {
                    _printContent +=
                        "Item: " + GetString(item, "ItemName") + "\n" +
                        "Code: " + GetString(item, "ItemCode") + "\n" +
                        "Quantity: " + GetDecimalString(item, "Quantity") + " " + GetString(item, "Unit") + "\n" +
                        "Unit Price: " + GetDecimalString(item, "EstimatedUnitPrice") + "\n" +
                        "Subtotal: " + GetDecimalString(item, "EstimatedSubtotal") + "\n" +
                        "Remarks: " + GetString(item, "Remarks") + "\n" +
                        "------------------------------------------\n";
                }

                using PrintPreviewDialog preview = new()
                {
                    Document = _printDocument,
                    Width = 900,
                    Height = 700
                };

                preview.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to prepare the purchase request for printing.\n\n" + ex.Message,
                    "Print Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void PrintDocument_PrintPage(object? sender, PrintPageEventArgs e)
        {
            if (e.Graphics == null) return;
            using Font font = new("Arial", 10);
            e.Graphics.DrawString(_printContent, font, Brushes.Black, e.MarginBounds);
        }

        private string GetString(DataRow row, string column)
        {
            if (!row.Table.Columns.Contains(column) || row[column] == DBNull.Value)
                return string.Empty;
            return Convert.ToString(row[column]) ?? string.Empty;
        }

        private string GetDateString(DataRow row, string column)
        {
            if (!row.Table.Columns.Contains(column) || row[column] == DBNull.Value)
                return string.Empty;
            if (DateTime.TryParse(row[column].ToString(), out DateTime date))
                return date.ToString("MM/dd/yyyy");
            return string.Empty;
        }

        private string GetDecimalString(DataRow row, string column)
        {
            if (!row.Table.Columns.Contains(column) || row[column] == DBNull.Value)
                return string.Empty;
            if (decimal.TryParse(row[column].ToString(), out decimal value))
                return value.ToString("N2");
            return string.Empty;
        }

        private void dgvPurchaseRequests_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}