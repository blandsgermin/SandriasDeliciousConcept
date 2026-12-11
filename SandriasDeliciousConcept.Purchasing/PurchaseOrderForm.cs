using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using SandriasDeliciousConcept.Contracts;
using SandriasDeliciousConcept.Data;

namespace SandriasDeliciousConcept.Purchasing
{
    public partial class PurchaseOrderForm : Form
    {
        private readonly PurchaseOrderRepository _poRepo = new();
        private readonly PurchaseRequestService _prService = new();
        private readonly PrintDocument _printDocument = new();
        private DataTable? _ordersTable;
        private string _printContent = string.Empty;

        public PurchaseOrderForm()
        {
            InitializeComponent();

            Load += PurchaseOrderForm_Load;
            dgvPurchaseOrders.SelectionChanged += DgvPurchaseOrders_SelectionChanged;
            dgvPurchaseOrders.CellClick += (_, _) => UpdateRowActionButtons();
            dgvPurchaseOrders.DataBindingComplete += (_, _) => UpdateRowActionButtons();
            dgvPurchaseOrders.CellFormatting += DgvPurchaseOrders_CellFormatting;
            _printDocument.PrintPage += PrintDocument_PrintPage;
        }

        public void PrepareForDashboard()
        {
            // Kept for backward compatibility if called by any caller
        }

        private void PurchaseOrderForm_Load(object? sender, EventArgs e)
        {
            LoadPurchaseOrders();
        }

        private void DgvPurchaseOrders_SelectionChanged(object? sender, EventArgs e)
        {
            UpdateRowActionButtons();
        }

        private void DgvPurchaseOrders_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            if (dgvPurchaseOrders.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
            {
                string status = e.Value.ToString() ?? string.Empty;
                e.CellStyle!.Font = new Font("Segoe UI", 9F, FontStyle.Bold);

                if (status.Equals("Completed", StringComparison.OrdinalIgnoreCase) ||
                    status.Equals("Confirmed", StringComparison.OrdinalIgnoreCase))
                {
                    e.CellStyle.ForeColor = Color.FromArgb(22, 101, 52);
                    e.CellStyle.BackColor = Color.FromArgb(220, 252, 231);
                }
                else if (status.Equals("Issued", StringComparison.OrdinalIgnoreCase) ||
                         status.Equals("Partially Received", StringComparison.OrdinalIgnoreCase))
                {
                    e.CellStyle.ForeColor = Color.FromArgb(30, 64, 175);
                    e.CellStyle.BackColor = Color.FromArgb(219, 234, 254);
                }
                else if (status.Equals("Cancelled", StringComparison.OrdinalIgnoreCase))
                {
                    e.CellStyle.ForeColor = Color.FromArgb(153, 27, 27);
                    e.CellStyle.BackColor = Color.FromArgb(254, 226, 226);
                }
            }
        }

        private void UpdateRowActionButtons()
        {
            bool hasSelection =
                dgvPurchaseOrders.Rows.Count > 0 &&
                (dgvPurchaseOrders.CurrentRow != null || dgvPurchaseOrders.SelectedRows.Count > 0);

            btnViewDetails.Enabled = hasSelection;
            btnEditPurchaseOrder.Enabled = hasSelection;
            btnPrintPurchaseOrder.Enabled = hasSelection;
        }

        private void LoadPurchaseOrders()
        {
            try
            {
                _ordersTable = _poRepo.GetAll();
                ApplySearchFilter();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load purchase orders.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ApplySearchFilter()
        {
            if (_ordersTable == null) return;

            string keyword = txtSearch.Text.Trim();
            DataTable viewTable = _ordersTable.Clone();

            foreach (DataRow row in _ordersTable.Rows)
            {
                bool matches = keyword.Length == 0;
                if (!matches)
                {
                    foreach (DataColumn col in _ordersTable.Columns)
                    {
                        string val = Convert.ToString(row[col]) ?? string.Empty;
                        if (val.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                        {
                            matches = true;
                            break;
                        }
                    }
                }
                if (matches) viewTable.ImportRow(row);
            }

            dgvPurchaseOrders.DataSource = viewTable;
            FormatGrid();

            if (dgvPurchaseOrders.Rows.Count > 0)
            {
                dgvPurchaseOrders.Rows[0].Selected = true;
            }

            UpdateRowActionButtons();
        }

        private void FormatGrid()
        {
            foreach (var hidden in new[] { "PurchaseOrderID", "PurchaseRequestID", "SupplierID", "QuotationID" })
            {
                if (dgvPurchaseOrders.Columns.Contains(hidden))
                    dgvPurchaseOrders.Columns[hidden]!.Visible = false;
            }

            if (dgvPurchaseOrders.Columns.Contains("PONumber"))
                dgvPurchaseOrders.Columns["PONumber"]!.HeaderText = "PO Number";

            if (dgvPurchaseOrders.Columns.Contains("PRNumber"))
                dgvPurchaseOrders.Columns["PRNumber"]!.HeaderText = "PR Number";

            if (dgvPurchaseOrders.Columns.Contains("SupplierName"))
                dgvPurchaseOrders.Columns["SupplierName"]!.HeaderText = "Supplier";

            if (dgvPurchaseOrders.Columns.Contains("PODate"))
            {
                dgvPurchaseOrders.Columns["PODate"]!.HeaderText = "PO Date";
                dgvPurchaseOrders.Columns["PODate"]!.DefaultCellStyle.Format = "MMM dd, yyyy";
            }

            if (dgvPurchaseOrders.Columns.Contains("ExpectedDeliveryDate"))
            {
                dgvPurchaseOrders.Columns["ExpectedDeliveryDate"]!.HeaderText = "Expected Delivery";
                dgvPurchaseOrders.Columns["ExpectedDeliveryDate"]!.DefaultCellStyle.Format = "MMM dd, yyyy";
            }

            if (dgvPurchaseOrders.Columns.Contains("Status"))
                dgvPurchaseOrders.Columns["Status"]!.HeaderText = "Status";

            if (dgvPurchaseOrders.Columns.Contains("TotalAmount"))
            {
                dgvPurchaseOrders.Columns["TotalAmount"]!.HeaderText = "Total Amount";
                dgvPurchaseOrders.Columns["TotalAmount"]!.DefaultCellStyle.Format = "N2";
            }
        }

        private int GetSelectedPurchaseOrderID()
        {
            if (dgvPurchaseOrders.CurrentRow == null || !dgvPurchaseOrders.Columns.Contains("PurchaseOrderID"))
            {
                MessageBox.Show("Please select a purchase order first.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return 0;
            }

            object? val = dgvPurchaseOrders.CurrentRow.Cells["PurchaseOrderID"].Value;
            if (val == null || val == DBNull.Value || !int.TryParse(val.ToString(), out int id))
                return 0;

            return id;
        }

        private DataTable LoadSuppliersTable()
        {
            using var conn = new SqlConnection(DatabaseInitializer.AppConnection);
            conn.Open();

            using var cmd = new SqlCommand(@"
                IF OBJECT_ID('dbo.Suppliers', 'U') IS NOT NULL
                BEGIN
                    IF COL_LENGTH('dbo.Suppliers', 'IsActive') IS NOT NULL
                        SELECT SupplierID, SupplierName FROM dbo.Suppliers WHERE IsActive = 1 ORDER BY SupplierName;
                    ELSE
                        SELECT SupplierID, SupplierName FROM dbo.Suppliers ORDER BY SupplierName;
                END
                ELSE
                BEGIN
                    SELECT CAST(0 AS INT) AS SupplierID, CAST('' AS NVARCHAR(100)) AS SupplierName WHERE 1 = 0;
                END", conn);

            using var adapter = new SqlDataAdapter(cmd);
            var dt = new DataTable();
            adapter.Fill(dt);
            return dt;
        }

        private int EnsureDefaultSupplierIfEmpty()
        {
            using var conn = new SqlConnection(DatabaseInitializer.AppConnection);
            conn.Open();

            using var cmd = new SqlCommand(@"
                IF OBJECT_ID('dbo.Suppliers', 'U') IS NOT NULL
                AND NOT EXISTS (SELECT 1 FROM dbo.Suppliers)
                BEGIN
                    INSERT INTO dbo.Suppliers (SupplierName)
                    OUTPUT INSERTED.SupplierID
                    VALUES ('General Commissary Supplier');
                END
                ELSE
                BEGIN
                    SELECT TOP 1 SupplierID FROM dbo.Suppliers ORDER BY SupplierID;
                END", conn);

            object? res = cmd.ExecuteScalar();
            return res != null && res != DBNull.Value ? Convert.ToInt32(res) : 0;
        }

        private static Button CreateStyledButton(string text, Point location, Size size, bool primary = false)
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

            if (primary)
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

        private void btnNewPurchaseOrder_Click(object? sender, EventArgs e)
        {
            try
            {
                DataTable allPr = _prService.GetAllPurchaseRequests();
                var approvedRows = allPr.AsEnumerable()
                    .Where(r => string.Equals(
                        Convert.ToString(r["RequestStatus"]),
                        "Approved",
                        StringComparison.OrdinalIgnoreCase))
                    .ToList();

                if (approvedRows.Count == 0)
                {
                    MessageBox.Show(
                        "There are no Approved Purchase Requests yet.\n\n" +
                        "Go to Purchase Requests and approve a request first.",
                        "No Approved Purchase Requests",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                var existingPrIds = new HashSet<int>();
                if (_ordersTable != null && _ordersTable.Columns.Contains("PurchaseRequestID"))
                {
                    foreach (DataRow poRow in _ordersTable.Rows)
                    {
                        if (poRow["PurchaseRequestID"] != DBNull.Value &&
                            int.TryParse(poRow["PurchaseRequestID"].ToString(), out int existingPrId))
                        {
                            existingPrIds.Add(existingPrId);
                        }
                    }
                }

                var pendingForPo = approvedRows
                    .Where(r => !existingPrIds.Contains(Convert.ToInt32(r["PurchaseRequestID"])))
                    .ToList();

                if (pendingForPo.Count == 0)
                {
                    MessageBox.Show(
                        "All Approved Purchase Requests already have Purchase Orders created.",
                        "All Requests Ordered",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                DataTable suppliers = LoadSuppliersTable();
                if (suppliers.Rows.Count == 0)
                {
                    EnsureDefaultSupplierIfEmpty();
                    suppliers = LoadSuppliersTable();
                }

                var regularFont = new Font("Segoe UI", 9F, FontStyle.Regular);

                using var dlg = new Form
                {
                    Text = "Create Purchase Order from Approved Request",
                    Size = new Size(900, 640),
                    StartPosition = FormStartPosition.CenterParent,
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    MaximizeBox = false,
                    MinimizeBox = false,
                    BackColor = Color.FromArgb(243, 244, 246),
                    Font = regularFont
                };

                var grpTop = new GroupBox
                {
                    Text = "Purchase Order Details",
                    Location = new Point(16, 14),
                    Size = new Size(852, 132),
                    BackColor = Color.White,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(17, 24, 39)
                };

                var lblPr = new Label { Text = "Approved PR:", Location = new Point(16, 30), AutoSize = true, Font = regularFont };
                var cmbPr = new ComboBox
                {
                    Location = new Point(115, 27),
                    Size = new Size(330, 23),
                    Font = regularFont,
                    DropDownStyle = ComboBoxStyle.DropDownList
                };

                var prOptions = pendingForPo.Select(r => new
                {
                    Id = Convert.ToInt32(r["PurchaseRequestID"]),
                    Display = $"{r["PRNumber"]} — {r["RequestedBy"]} ({r["Purpose"]})"
                }).ToList();

                cmbPr.DisplayMember = "Display";
                cmbPr.ValueMember = "Id";
                cmbPr.DataSource = prOptions;

                var lblSupplier = new Label { Text = "Supplier:", Location = new Point(465, 30), AutoSize = true, Font = regularFont };
                var cmbSupplier = new ComboBox
                {
                    Location = new Point(532, 27),
                    Size = new Size(302, 23),
                    Font = regularFont,
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    DisplayMember = "SupplierName",
                    ValueMember = "SupplierID",
                    DataSource = suppliers
                };

                var lblPoDate = new Label { Text = "PO Date:", Location = new Point(16, 66), AutoSize = true, Font = regularFont };
                var dtpPoDate = new DateTimePicker
                {
                    Location = new Point(115, 63),
                    Size = new Size(165, 23),
                    Font = regularFont,
                    Format = DateTimePickerFormat.Short,
                    Value = DateTime.Today
                };

                var lblExpDate = new Label { Text = "Expected Delivery:", Location = new Point(310, 66), AutoSize = true, Font = regularFont };
                var dtpExpected = new DateTimePicker
                {
                    Location = new Point(432, 63),
                    Size = new Size(165, 23),
                    Font = regularFont,
                    Format = DateTimePickerFormat.Short,
                    Value = DateTime.Today.AddDays(3)
                };

                var lblRemarks = new Label
                {
                    Text = "PR Remarks:",
                    Location = new Point(16, 98),
                    AutoSize = true,
                    Font = regularFont,
                    ForeColor = Color.FromArgb(107, 114, 128)
                };

                grpTop.Controls.AddRange(new Control[]
                {
                    lblPr, cmbPr, lblSupplier, cmbSupplier,
                    lblPoDate, dtpPoDate, lblExpDate, dtpExpected, lblRemarks
                });

                var grpItems = new GroupBox
                {
                    Text = "Items to Order (Click Unit Price cells to enter supplier pricing)",
                    Location = new Point(16, 156),
                    Size = new Size(852, 380),
                    BackColor = Color.White,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(17, 24, 39)
                };

                var lblAddItem = new Label { Text = "Item:", Location = new Point(16, 30), AutoSize = true, Font = regularFont };
                var txtAddItem = new TextBox { Location = new Point(54, 27), Size = new Size(185, 23), Font = regularFont, PlaceholderText = "Item name" };

                var lblAddQty = new Label { Text = "Qty:", Location = new Point(247, 30), AutoSize = true, Font = regularFont };
                var nudAddQty = new NumericUpDown
                {
                    Location = new Point(279, 27),
                    Size = new Size(72, 23),
                    Font = regularFont,
                    DecimalPlaces = 2,
                    Minimum = 0.01M,
                    Maximum = 100000M,
                    Value = 1M
                };

                var lblAddUnit = new Label { Text = "Unit:", Location = new Point(359, 30), AutoSize = true, Font = regularFont };
                var cmbAddUnit = new ComboBox
                {
                    Location = new Point(395, 27),
                    Size = new Size(82, 23),
                    Font = regularFont,
                    DropDownStyle = ComboBoxStyle.DropDown
                };
                cmbAddUnit.Items.AddRange(new object[] { "pcs", "kg", "g", "liters", "ml", "packs", "boxes", "bottles", "cans", "sacks" });
                cmbAddUnit.SelectedIndex = 0;

                var lblAddPrice = new Label { Text = "Price:", Location = new Point(485, 30), AutoSize = true, Font = regularFont };
                var nudAddPrice = new NumericUpDown
                {
                    Location = new Point(525, 27),
                    Size = new Size(82, 23),
                    Font = regularFont,
                    DecimalPlaces = 2,
                    Minimum = 0M,
                    Maximum = 1000000M
                };

                var btnAddPoItem = CreateStyledButton("+ Add", new Point(615, 24), new Size(72, 29), primary: true);
                var btnLoadRfItems = CreateStyledButton("Load RF Items", new Point(695, 24), new Size(141, 29));

                var itemsTable = new DataTable();
                itemsTable.Columns.Add("RequestItemID", typeof(int));
                itemsTable.Columns.Add("ItemName", typeof(string));
                itemsTable.Columns.Add("Quantity", typeof(decimal));
                itemsTable.Columns.Add("Unit", typeof(string));
                itemsTable.Columns.Add("UnitPrice", typeof(decimal));
                itemsTable.Columns.Add("Subtotal", typeof(decimal), "Quantity * UnitPrice");
                itemsTable.Columns.Add("Remarks", typeof(string));

                var dgvItems = new DataGridView
                {
                    Location = new Point(16, 62),
                    Size = new Size(820, 300),
                    DataSource = itemsTable,
                    AllowUserToAddRows = false,
                    AllowUserToDeleteRows = false,
                    RowHeadersVisible = false,
                    SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                    BackgroundColor = Color.White,
                    BorderStyle = BorderStyle.FixedSingle,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                    Font = regularFont
                };
                dgvItems.ColumnHeadersHeight = 36;
                dgvItems.RowTemplate.Height = 32;

                var lblTotal = new Label
                {
                    Text = "Order Total: ₱0.00",
                    Location = new Point(16, 554),
                    AutoSize = true,
                    Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(17, 24, 39)
                };

                void UpdateTotalLabel()
                {
                    decimal total = 0m;
                    foreach (DataRow r in itemsTable.Rows)
                    {
                        decimal qty = r["Quantity"] != DBNull.Value ? Convert.ToDecimal(r["Quantity"]) : 0m;
                        decimal price = r["UnitPrice"] != DBNull.Value ? Convert.ToDecimal(r["UnitPrice"]) : 0m;
                        total += qty * price;
                    }
                    lblTotal.Text = $"Order Total: ₱{total:N2}";
                }

                dgvItems.CellValueChanged += (_, _) => UpdateTotalLabel();

                void ConfigureItemsGridColumns()
                {
                    if (dgvItems.Columns.Contains("RequestItemID"))
                        dgvItems.Columns["RequestItemID"]!.Visible = false;

                    foreach (DataGridViewColumn col in dgvItems.Columns)
                        col.ReadOnly = col.Name != "UnitPrice" && col.Name != "Quantity";

                    if (dgvItems.Columns.Contains("ItemName")) dgvItems.Columns["ItemName"]!.HeaderText = "Item Name";
                    if (dgvItems.Columns.Contains("Quantity"))
                    {
                        dgvItems.Columns["Quantity"]!.HeaderText = "Qty Ordered";
                        dgvItems.Columns["Quantity"]!.DefaultCellStyle.Format = "N2";
                    }
                    if (dgvItems.Columns.Contains("Unit")) dgvItems.Columns["Unit"]!.HeaderText = "Unit";
                    if (dgvItems.Columns.Contains("UnitPrice"))
                    {
                        dgvItems.Columns["UnitPrice"]!.HeaderText = "Unit Price";
                        dgvItems.Columns["UnitPrice"]!.DefaultCellStyle.Format = "N2";
                    }
                    if (dgvItems.Columns.Contains("Subtotal"))
                    {
                        dgvItems.Columns["Subtotal"]!.HeaderText = "Line Total";
                        dgvItems.Columns["Subtotal"]!.DefaultCellStyle.Format = "N2";
                    }
                    if (dgvItems.Columns.Contains("Remarks")) dgvItems.Columns["Remarks"]!.HeaderText = "Remarks";
                }

                dgvItems.DataBindingComplete += (_, _) => ConfigureItemsGridColumns();

                btnAddPoItem.Click += (_, _) =>
                {
                    if (string.IsNullOrWhiteSpace(txtAddItem.Text))
                    {
                        MessageBox.Show("Enter an item name.", "Missing Item", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtAddItem.Focus();
                        return;
                    }

                    string unit = string.IsNullOrWhiteSpace(cmbAddUnit.Text) ? "pcs" : cmbAddUnit.Text.Trim();
                    itemsTable.Rows.Add(0, txtAddItem.Text.Trim(), nudAddQty.Value, unit, nudAddPrice.Value, 0m, "Added in PO");
                    txtAddItem.Clear();
                    nudAddQty.Value = 1M;
                    nudAddPrice.Value = 0M;
                    UpdateTotalLabel();
                };

                void LoadFromRequisitionFallback(int prId, bool showPickerIfNeeded)
                {
                    if (PurchasingContext.Requisition == null) return;

                    var prRow = pendingForPo.FirstOrDefault(r => Convert.ToInt32(r["PurchaseRequestID"]) == prId);
                    string rfRef = prRow != null && prRow.Table.Columns.Contains("RequisitionReference")
                        ? Convert.ToString(prRow["RequisitionReference"]) ?? string.Empty
                        : string.Empty;

                    int rfId = prRow != null && prRow.Table.Columns.Contains("RFId") && prRow["RFId"] != DBNull.Value
                        ? Convert.ToInt32(prRow["RFId"])
                        : 0;

                    if (rfId == 0 && !string.IsNullOrWhiteSpace(rfRef))
                    {
                        var match = PurchasingContext.Requisition.GetAll()
                            .FirstOrDefault(x => string.Equals(x.RfNumber, rfRef, StringComparison.OrdinalIgnoreCase));
                        if (match != null) rfId = match.RfId;
                    }

                    if (rfId == 0 && showPickerIfNeeded)
                    {
                        var activeRfs = PurchasingContext.Requisition.GetAll()
                            .Where(r => r.Status is RequisitionStatus.Approved or RequisitionStatus.PendingFulfillment)
                            .ToList();

                        if (activeRfs.Count == 1)
                        {
                            rfId = activeRfs[0].RfId;
                        }
                        else if (activeRfs.Count > 1)
                        {
                            using var picker = new Form
                            {
                                Text = "Select Requisition",
                                Size = new Size(400, 165),
                                StartPosition = FormStartPosition.CenterParent,
                                FormBorderStyle = FormBorderStyle.FixedDialog,
                                MaximizeBox = false,
                                MinimizeBox = false,
                                Font = regularFont
                            };
                            var cmb = new ComboBox
                            {
                                Location = new Point(16, 22),
                                Size = new Size(350, 23),
                                DropDownStyle = ComboBoxStyle.DropDownList
                            };
                            foreach (var r in activeRfs)
                                cmb.Items.Add($"{r.RfNumber} — {r.CustomerName}");
                            cmb.SelectedIndex = 0;

                            var ok = CreateStyledButton("Load", new Point(206, 70), new Size(76, 30), primary: true);
                            ok.DialogResult = DialogResult.OK;
                            var cancel = CreateStyledButton("Cancel", new Point(290, 70), new Size(76, 30));
                            cancel.DialogResult = DialogResult.Cancel;

                            picker.Controls.AddRange(new Control[] { cmb, ok, cancel });
                            if (picker.ShowDialog(dlg) != DialogResult.OK) return;
                            rfId = activeRfs[cmb.SelectedIndex].RfId;
                        }
                    }

                    if (rfId <= 0) return;

                    var shortages = PurchasingContext.Inventory?.GetOpenShortages()
                        .Where(s => s.RfId == rfId)
                        .ToList();

                    if (shortages != null && shortages.Count > 0)
                    {
                        foreach (var s in shortages)
                        {
                            itemsTable.Rows.Add(0, s.ItemName, s.ShortBy,
                                string.IsNullOrWhiteSpace(s.Unit) ? "pcs" : s.Unit, 0m, 0m, "Open Shortage");
                        }
                    }
                    else
                    {
                        var rf = PurchasingContext.Requisition.GetById(rfId);
                        if (rf != null)
                        {
                            foreach (var it in rf.Items)
                            {
                                itemsTable.Rows.Add(0, it.ItemName, it.Quantity,
                                    string.IsNullOrWhiteSpace(it.Unit) ? "pcs" : it.Unit, 0m, 0m, $"From {rf.RfNumber}");
                            }
                        }
                    }

                    UpdateTotalLabel();
                }

                btnLoadRfItems.Click += (_, _) =>
                {
                    if (cmbPr.SelectedValue is int prId)
                    {
                        LoadFromRequisitionFallback(prId, showPickerIfNeeded: true);
                    }
                };

                void LoadSelectedPrItems()
                {
                    if (cmbPr.SelectedValue is not int prId) return;

                    itemsTable.Rows.Clear();
                    string prRemarks = _prService.GetPurchaseRequestRemarks(prId);
                    lblRemarks.Text = string.IsNullOrWhiteSpace(prRemarks)
                        ? "PR Remarks: (none)"
                        : $"PR Remarks: {prRemarks}";

                    // 1. Load items saved on the Purchase Request (try GetPurchaseRequestItems, then GetPurchaseRequestById)
                    DataTable prItems = _prService.GetPurchaseRequestItems(prId);
                    if (prItems.Rows.Count == 0)
                    {
                        DataSet ds = _prService.GetPurchaseRequestById(prId);
                        if (ds.Tables.Count > 1) prItems = ds.Tables[1];
                    }

                    foreach (DataRow r in prItems.Rows)
                    {
                        int reqItemId = r.Table.Columns.Contains("RequestItemID") && r["RequestItemID"] != DBNull.Value
                            ? Convert.ToInt32(r["RequestItemID"])
                            : 0;
                        string itemName = r.Table.Columns.Contains("ItemName") && r["ItemName"] != DBNull.Value
                            ? Convert.ToString(r["ItemName"]) ?? string.Empty
                            : string.Empty;
                        decimal qty = r.Table.Columns.Contains("Quantity") && r["Quantity"] != DBNull.Value
                            ? Convert.ToDecimal(r["Quantity"])
                            : 0m;
                        string unit = r.Table.Columns.Contains("Unit") && r["Unit"] != DBNull.Value
                            ? Convert.ToString(r["Unit"]) ?? "pcs"
                            : "pcs";
                        decimal estPrice = r.Table.Columns.Contains("EstimatedUnitPrice") && r["EstimatedUnitPrice"] != DBNull.Value
                            ? Convert.ToDecimal(r["EstimatedUnitPrice"])
                            : 0m;
                        string itemRemarks = r.Table.Columns.Contains("Remarks") && r["Remarks"] != DBNull.Value
                            ? Convert.ToString(r["Remarks"]) ?? string.Empty
                            : string.Empty;

                        itemsTable.Rows.Add(reqItemId, itemName, qty, unit, estPrice, 0m, itemRemarks);
                    }

                    // 2. Fallback: If PR has no saved items yet, pull from linked Requisition / Shortages
                    if (itemsTable.Rows.Count == 0)
                    {
                        LoadFromRequisitionFallback(prId, showPickerIfNeeded: false);
                    }

                    ConfigureItemsGridColumns();
                    UpdateTotalLabel();
                }

                cmbPr.SelectionChangeCommitted += (_, _) => LoadSelectedPrItems();

                grpItems.Controls.AddRange(new Control[]
                {
                    lblAddItem, txtAddItem, lblAddQty, nudAddQty, lblAddUnit, cmbAddUnit,
                    lblAddPrice, nudAddPrice, btnAddPoItem, btnLoadRfItems, dgvItems
                });

                var btnCreate = CreateStyledButton("Create Purchase Order", new Point(592, 550), new Size(190, 34), primary: true);

                var btnCancel = CreateStyledButton("Cancel", new Point(790, 550), new Size(78, 34));
                btnCancel.DialogResult = DialogResult.Cancel;

                btnCreate.Click += (_, _) =>
                {
                    if (cmbPr.SelectedValue is not int prId)
                    {
                        MessageBox.Show("Select an Approved Purchase Request.");
                        return;
                    }

                    if (cmbSupplier.SelectedValue is not int supplierId || supplierId <= 0)
                    {
                        MessageBox.Show("Select a supplier.");
                        return;
                    }

                    if (itemsTable.Rows.Count == 0)
                    {
                        MessageBox.Show("Add at least one item or click 'Load RF Items' before creating the Purchase Order.");
                        return;
                    }

                    // Ensure any added/fallback items have a RequestItemID in dbo.PurchaseRequestItems
                    bool addedMissingPrItems = false;
                    foreach (DataRow itemRow in itemsTable.Rows)
                    {
                        int reqItemId = Convert.ToInt32(itemRow["RequestItemID"]);
                        decimal qty = Convert.ToDecimal(itemRow["Quantity"]);
                        decimal price = Convert.ToDecimal(itemRow["UnitPrice"]);

                        if (reqItemId <= 0 && qty > 0)
                        {
                            _prService.AddPurchaseRequestItem(
                                prId,
                                null,
                                Convert.ToString(itemRow["ItemName"]) ?? string.Empty,
                                qty,
                                Convert.ToString(itemRow["Unit"]) ?? "pcs",
                                price > 0 ? price : null,
                                Convert.ToString(itemRow["Remarks"]),
                                null);
                            addedMissingPrItems = true;
                        }
                    }

                    if (addedMissingPrItems)
                    {
                        DataTable savedPrItems = _prService.GetPurchaseRequestItems(prId);
                        for (int i = 0; i < itemsTable.Rows.Count && i < savedPrItems.Rows.Count; i++)
                        {
                            if (Convert.ToInt32(itemsTable.Rows[i]["RequestItemID"]) <= 0)
                            {
                                itemsTable.Rows[i]["RequestItemID"] = Convert.ToInt32(savedPrItems.Rows[i]["RequestItemID"]);
                            }
                        }
                    }

                    string poNumber = "PO-" + DateTime.Now.ToString("yyyyMMddHHmmss");
                    int newPoId = _poRepo.Add(
                        poNumber,
                        prId,
                        supplierId,
                        null,
                        dtpPoDate.Value.Date,
                        dtpExpected.Value.Date);

                    if (newPoId <= 0)
                    {
                        MessageBox.Show("Failed to create Purchase Order.");
                        return;
                    }

                    foreach (DataRow itemRow in itemsTable.Rows)
                    {
                        int reqItemId = Convert.ToInt32(itemRow["RequestItemID"]);
                        decimal qty = Convert.ToDecimal(itemRow["Quantity"]);
                        decimal price = Convert.ToDecimal(itemRow["UnitPrice"]);

                        if (reqItemId > 0 && qty > 0)
                        {
                            _poRepo.AddItem(newPoId, reqItemId, qty, price);
                        }
                    }

                    MessageBox.Show(
                        $"Purchase Order created successfully.\n\nPO Number: {poNumber}",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    dlg.DialogResult = DialogResult.OK;
                    dlg.Close();
                };

                dlg.Controls.AddRange(new Control[] { grpTop, grpItems, lblTotal, btnCreate, btnCancel });
                dlg.CancelButton = btnCancel;
                dlg.Shown += (_, _) => LoadSelectedPrItems();

                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    LoadPurchaseOrders();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to create Purchase Order.\n\n" + ex.Message,
                    "Purchase Order Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnViewDetails_Click(object? sender, EventArgs e)
        {
            int poId = GetSelectedPurchaseOrderID();
            if (poId == 0) return;

            try
            {
                DataGridViewRow row = dgvPurchaseOrders.CurrentRow!;
                string poNum = dgvPurchaseOrders.Columns.Contains("PONumber") ? Convert.ToString(row.Cells["PONumber"].Value) ?? "" : "";
                string prNum = dgvPurchaseOrders.Columns.Contains("PRNumber") ? Convert.ToString(row.Cells["PRNumber"].Value) ?? "" : "";
                string supplier = dgvPurchaseOrders.Columns.Contains("SupplierName") ? Convert.ToString(row.Cells["SupplierName"].Value) ?? "" : "";
                string status = dgvPurchaseOrders.Columns.Contains("Status") ? Convert.ToString(row.Cells["Status"].Value) ?? "" : "";

                DataTable items = _poRepo.GetItems(poId);

                string details =
                    "PURCHASE ORDER DETAILS\n\n" +
                    $"PO Number: {poNum}\n" +
                    $"PR Reference: {prNum}\n" +
                    $"Supplier: {supplier}\n" +
                    $"Status: {status}\n\n" +
                    "ORDERED ITEMS\n";

                if (items.Rows.Count == 0)
                {
                    details += "\nNo items recorded.";
                }
                else
                {
                    foreach (DataRow item in items.Rows)
                    {
                        string name = item.Table.Columns.Contains("ItemName") ? Convert.ToString(item["ItemName"]) ?? "" : "";
                        string qty = item.Table.Columns.Contains("QuantityOrdered") ? Convert.ToDecimal(item["QuantityOrdered"]).ToString("N2") : "0.00";
                        string unit = item.Table.Columns.Contains("Unit") ? Convert.ToString(item["Unit"]) ?? "" : "";
                        string price = item.Table.Columns.Contains("UnitPrice") ? Convert.ToDecimal(item["UnitPrice"]).ToString("N2") : "0.00";

                        details += $"\n• {name} — {qty} {unit} @ ₱{price}";
                    }
                }

                MessageBox.Show(details, "Purchase Order Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load Purchase Order details.\n\n" + ex.Message,
                    "Details Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEditPurchaseOrder_Click(object? sender, EventArgs e)
        {
            int poId = GetSelectedPurchaseOrderID();
            if (poId == 0) return;

            var regularFont = new Font("Segoe UI", 9F, FontStyle.Regular);

            using var dlg = new Form
            {
                Text = "Update Purchase Order Status",
                Size = new Size(360, 175),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.White,
                Font = regularFont
            };

            var lbl = new Label { Text = "New Status:", Location = new Point(20, 26), AutoSize = true };
            var cmbStatus = new ComboBox
            {
                Location = new Point(108, 22),
                Size = new Size(216, 23),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbStatus.Items.AddRange(new object[] { "Issued", "Confirmed", "Partially Received", "Completed", "Cancelled" });
            cmbStatus.SelectedIndex = 0;

            var btnSave = CreateStyledButton("Update", new Point(156, 76), new Size(80, 32), primary: true);
            btnSave.DialogResult = DialogResult.OK;

            var btnCancel = CreateStyledButton("Cancel", new Point(244, 76), new Size(80, 32));
            btnCancel.DialogResult = DialogResult.Cancel;

            dlg.Controls.AddRange(new Control[] { lbl, cmbStatus, btnSave, btnCancel });
            dlg.AcceptButton = btnSave;
            dlg.CancelButton = btnCancel;

            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                _poRepo.SetStatus(poId, cmbStatus.SelectedItem?.ToString() ?? "Issued");
                LoadPurchaseOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to update status.\n\n" + ex.Message,
                    "Status Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPrintPurchaseOrder_Click(object? sender, EventArgs e)
        {
            int poId = GetSelectedPurchaseOrderID();
            if (poId == 0) return;

            try
            {
                DataGridViewRow row = dgvPurchaseOrders.CurrentRow!;
                string poNum = dgvPurchaseOrders.Columns.Contains("PONumber") ? Convert.ToString(row.Cells["PONumber"].Value) ?? "" : "";
                string prNum = dgvPurchaseOrders.Columns.Contains("PRNumber") ? Convert.ToString(row.Cells["PRNumber"].Value) ?? "" : "";
                string supplier = dgvPurchaseOrders.Columns.Contains("SupplierName") ? Convert.ToString(row.Cells["SupplierName"].Value) ?? "" : "";
                string status = dgvPurchaseOrders.Columns.Contains("Status") ? Convert.ToString(row.Cells["Status"].Value) ?? "" : "";

                DataTable items = _poRepo.GetItems(poId);

                _printContent =
                    "SANDRIA'S DELICIOUS CONCEPT\n" +
                    "PURCHASE ORDER\n\n" +
                    $"PO Number: {poNum}\n" +
                    $"PR Reference: {prNum}\n" +
                    $"Supplier: {supplier}\n" +
                    $"Status: {status}\n\n" +
                    "ORDERED ITEMS\n" +
                    "------------------------------------------\n";

                foreach (DataRow item in items.Rows)
                {
                    string name = item.Table.Columns.Contains("ItemName") ? Convert.ToString(item["ItemName"]) ?? "" : "";
                    string qty = item.Table.Columns.Contains("QuantityOrdered") ? Convert.ToDecimal(item["QuantityOrdered"]).ToString("N2") : "0.00";
                    string unit = item.Table.Columns.Contains("Unit") ? Convert.ToString(item["Unit"]) ?? "" : "";
                    string price = item.Table.Columns.Contains("UnitPrice") ? Convert.ToDecimal(item["UnitPrice"]).ToString("N2") : "0.00";

                    _printContent += $"{name} — {qty} {unit} @ ₱{price}\n";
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
                MessageBox.Show("Unable to prepare print preview.\n\n" + ex.Message,
                    "Print Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PrintDocument_PrintPage(object? sender, PrintPageEventArgs e)
        {
            if (e.Graphics == null) return;
            using Font font = new("Arial", 10);
            e.Graphics.DrawString(_printContent, font, Brushes.Black, e.MarginBounds);
        }

        private void btnSearch_Click(object? sender, EventArgs e) => ApplySearchFilter();
        private void txtSearch_TextChanged(object? sender, EventArgs e) => ApplySearchFilter();

        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadPurchaseOrders();
        }
    }
}