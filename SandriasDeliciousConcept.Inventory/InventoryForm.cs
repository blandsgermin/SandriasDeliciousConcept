using System.Data;
using SandriasDeliciousConcept.Contracts;

namespace SandriasDeliciousConcept.Inventory;

public partial class InventoryForm : Form
{
    private readonly InventoryService _inventory;
    private readonly IRequisitionService _requisitions;
    private readonly CurrentUser _user;

    public InventoryForm(InventoryService inventory, IRequisitionService requisitions, CurrentUser user)
    {
        InitializeComponent();
        _inventory = inventory; _requisitions = requisitions; _user = user;
        Text = $"Inventory - {user.FullName} ({user.Role})";
    }

    // ---------- Events ----------

    private void InventoryForm_Load(object? sender, EventArgs e) => Try(LoadAll);
    private void txtSearch_TextChanged(object? sender, EventArgs e) => ApplyFilter();
    private void chkLowOnly_CheckedChanged(object? sender, EventArgs e) => ApplyFilter();

    private void dgvStock_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
    {
        Headers(dgvStock, ("ItemName", "Item"), ("OnHand", "On hand"), ("ReorderLevel", "Reorder level"));
        HighlightLowStock();
    }

    private void dgvRequests_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
    {
        if (dgvRequests.Columns.Contains("RfId")) dgvRequests.Columns["RfId"]!.Visible = false;
        Headers(dgvRequests, ("Stock", "Stock status"));
    }

    private void dgvShortages_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
    {
        foreach (var hidden in new[] { "RfId", "ItemId" })
            if (dgvShortages.Columns.Contains(hidden)) dgvShortages.Columns[hidden]!.Visible = false;
        Headers(dgvShortages, ("RfNumber", "RF"), ("CustomerName", "Customer"), ("ItemName", "Item"),
            ("ShortQuantity", "Short by"), ("CreatedDate", "Since"));
    }

    private void dgvHistory_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e) =>
        Headers(dgvHistory, ("MovementDate", "Date"), ("ItemName", "Item"), ("MovementType", "Type"),
            ("RfNumber", "RF"), ("PerformedBy", "Done by"));

    private void btnAddItem_Click(object? sender, EventArgs e) => Try(AddNewItem);
    private void btnReceive_Click(object? sender, EventArgs e) => Try(Receive);
    private void btnAdjust_Click(object? sender, EventArgs e) => Try(Adjust);
    private void btnReorder_Click(object? sender, EventArgs e) => Try(SetReorderLevel);
    private void btnReserve_Click(object? sender, EventArgs e) => Try(ReserveSelected);
    private void btnIssue_Click(object? sender, EventArgs e) => Try(IssueSelected);
    private void btnRefresh_Click(object? sender, EventArgs e) => Try(LoadAll);

    // ---------- Helpers ----------

    private static void Headers(DataGridView grid, params (string Column, string Text)[] names)
    {
        foreach (var (column, text) in names)
            if (grid.Columns.Contains(column)) grid.Columns[column]!.HeaderText = text;
    }

    private static string StockLabel(string? status) => status switch
    {
        "Short" => "Partly reserved - waiting for stock",
        "Reserved" => "Fully reserved",
        "Issued" => "Issued",
        _ => "Not reserved"
    };

    // ---------- Data ----------

    private void LoadAll()
    {
        int? selected = dgvStock.CurrentRow?.Cells["ItemId"].Value as int?;

        dgvStock.DataSource = _inventory.GetStock();
        dgvStock.Columns["ItemId"]!.Visible = false;
        ApplyFilter();
        foreach (DataGridViewRow row in dgvStock.Rows)
            if (row.Cells["ItemId"].Value as int? == selected) { dgvStock.CurrentCell = row.Cells["ItemName"]; break; }

        var status = _inventory.GetRfStockStatus();
        dgvRequests.DataSource = _requisitions.GetAll()
            .Where(r => r.Status is RequisitionStatus.Approved or RequisitionStatus.PendingFulfillment)
            .Select(r => new
            {
                r.RfId,
                RF = r.RfNumber,
                Customer = r.CustomerName,
                Required = r.RequiredDate?.ToString("yyyy-MM-dd"),
                Status = r.Status.ToString(),
                Stock = StockLabel(status.GetValueOrDefault(r.RfId))
            }).ToList();

        dgvShortages.DataSource = _inventory.GetShortages();
        dgvHistory.DataSource = _inventory.GetMovements();
    }

    private void ApplyFilter()
    {
        if (dgvStock.DataSource is not DataTable table) return;
        // Escape the characters that have a special meaning in a RowFilter LIKE pattern.
        var text = string.Concat(txtSearch.Text.Select(c => c switch
        {
            '\'' => "''",
            '[' or ']' or '*' or '%' => $"[{c}]",
            _ => c.ToString()
        }));
        var filter = $"ItemName LIKE '%{text}%'";
        if (chkLowOnly.Checked) filter += " AND ReorderLevel > 0 AND Available <= ReorderLevel";
        table.DefaultView.RowFilter = filter;
    }

    private void HighlightLowStock()
    {
        foreach (DataGridViewRow row in dgvStock.Rows)
        {
            bool low = row.Cells["ReorderLevel"].Value is decimal level && level > 0
                       && row.Cells["Available"].Value is decimal available && available <= level;
            row.DefaultCellStyle.BackColor = low ? Color.MistyRose : Color.Empty;
        }
    }

    // ---------- Stock actions ----------

    private void AddNewItem()
    {
        using var dlg = new Form
        {
            Text = "Add New Inventory Item",
            Size = new Size(380, 275),
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            BackColor = Color.White,
            Font = new Font("Segoe UI", 9.5F)
        };

        var lblName = new Label { Text = "Item Name:", Location = new Point(20, 22), AutoSize = true };
        var txtName = new TextBox { Location = new Point(140, 19), Size = new Size(205, 27), PlaceholderText = "e.g., Cooking Oil" };

        var lblUnit = new Label { Text = "Unit:", Location = new Point(20, 62), AutoSize = true };
        var txtUnit = new TextBox { Location = new Point(140, 59), Size = new Size(205, 27), PlaceholderText = "e.g., kg, pcs, liters, packs" };

        var lblInit = new Label { Text = "Initial Stock:", Location = new Point(20, 102), AutoSize = true };
        var nudInit = new NumericUpDown { Location = new Point(140, 99), Size = new Size(120, 27), DecimalPlaces = 2, Maximum = 100000 };

        var lblReorder = new Label { Text = "Reorder Level:", Location = new Point(20, 142), AutoSize = true };
        var nudReorder = new NumericUpDown { Location = new Point(140, 139), Size = new Size(120, 27), DecimalPlaces = 2, Maximum = 100000 };

        var btnSave = new Button
        {
            Text = "Save Item",
            Location = new Point(165, 188),
            Size = new Size(90, 34),
            BackColor = Color.FromArgb(17, 24, 39),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand
        };
        btnSave.FlatAppearance.BorderSize = 0;

        var btnCancel = new Button
        {
            Text = "Cancel",
            Location = new Point(263, 188),
            Size = new Size(82, 34),
            FlatStyle = FlatStyle.Flat,
            DialogResult = DialogResult.Cancel,
            Cursor = Cursors.Hand
        };

        btnSave.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                Warn("Please enter an item name.");
                txtName.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtUnit.Text))
            {
                Warn("Please enter a unit of measurement.");
                txtUnit.Focus();
                return;
            }
            dlg.DialogResult = DialogResult.OK;
            dlg.Close();
        };

        dlg.Controls.AddRange(new Control[]
        {
            lblName, txtName, lblUnit, txtUnit,
            lblInit, nudInit, lblReorder, nudReorder,
            btnSave, btnCancel
        });
        dlg.AcceptButton = btnSave;
        dlg.CancelButton = btnCancel;

        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        int newId = _inventory.AddItem(
            txtName.Text,
            txtUnit.Text,
            nudInit.Value,
            nudReorder.Value,
            _user.FullName);

        LoadAll();

        foreach (DataGridViewRow row in dgvStock.Rows)
        {
            if (row.Cells["ItemId"].Value is int id && id == newId)
            {
                dgvStock.CurrentCell = row.Cells["ItemName"];
                break;
            }
        }

        MessageBox.Show($"'{txtName.Text.Trim()}' has been added to inventory.", "Inventory",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private (int Id, string Name)? SelectedItem()
    {
        if (dgvStock.CurrentRow?.Cells["ItemId"].Value is int id)
            return (id, (string)dgvStock.CurrentRow.Cells["ItemName"].Value);
        Warn("Select an item first.");
        return null;
    }

    private void Receive()
    {
        if (SelectedItem() is not { } item) return;
        if (nudQuantity.Value <= 0) { Warn("Enter the quantity received."); return; }
        if (!Confirm($"Receive {nudQuantity.Value} of {item.Name}?")) return;
        _inventory.Receive(item.Id, nudQuantity.Value, _user.FullName, txtRemarks.Text.Trim());
        Done();
        if (_inventory.GetShortages().Rows.Count > 0)
            MessageBox.Show("Some requisitions are waiting for stock.\nGo to the Requisitions tab and click Reserve stock again.",
                "Inventory", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void Adjust()
    {
        if (SelectedItem() is not { } item) return;
        if (txtRemarks.Text.Trim().Length == 0) { Warn("Enter the reason for the adjustment."); return; }
        if (!Confirm($"Set the stock of {item.Name} to {nudQuantity.Value}?")) return;
        _inventory.Adjust(item.Id, nudQuantity.Value, _user.FullName, txtRemarks.Text.Trim());
        Done();
    }

    private void SetReorderLevel()
    {
        if (SelectedItem() is not { } item) return;
        if (!Confirm($"Set the reorder level of {item.Name} to {nudQuantity.Value}?\n(Type the level in the Quantity box first.)")) return;
        _inventory.SetReorderLevel(item.Id, nudQuantity.Value);
        Done();
    }

    private void Done()
    {
        nudQuantity.Value = 0;
        txtRemarks.Clear();
        LoadAll();
    }

    // ---------- Requisition actions ----------

    private int? SelectedRfId()
    {
        if (dgvRequests.CurrentRow?.Cells["RfId"].Value is int id) return id;
        Warn("Select a requisition first.");
        return null;
    }

    private void ReserveSelected()
    {
        if (SelectedRfId() is not int id) return;
        var rf = _requisitions.GetById(id);
        if (rf is null) return;

        // Reserves what is on hand, saves the shortage, and publishes ShortageFound.
        var shortages = _inventory.ReserveAvailable(id, rf.Items);
        if (shortages.Count > 0)
        {
            _requisitions.SetStatus(id, RequisitionStatus.PendingFulfillment);
            var names = rf.Items.DistinctBy(i => i.ItemId).ToDictionary(i => i.ItemId);
            LoadAll();
            Warn("Reserved what is available. Still short (sent to Purchasing):\n" + string.Join("\n", shortages.Select(s =>
                $"- {names[s.ItemId].ItemName}: short by {s.Shortage} {names[s.ItemId].Unit}")));
        }
        else
        {
            _requisitions.SetStatus(id, RequisitionStatus.Approved);
            LoadAll();
            MessageBox.Show("All items are reserved. You can now issue the stock.", "Inventory",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void IssueSelected()
    {
        if (SelectedRfId() is not int id) return;
        if (_inventory.GetRfStockStatus().GetValueOrDefault(id) != "Reserved")
        {
            Warn("Reserve the stock first. A requisition that is short can only be issued after the missing items are received and reserved.");
            return;
        }
        if (!Confirm("Issue the reserved stock for this requisition?")) return;
        _inventory.Deduct(id, _user.FullName);
        _requisitions.SetStatus(id, RequisitionStatus.Fulfilled);
        LoadAll();
    }

    private void Try(Action action)
    {
        try { action(); }
        catch (Exception ex) { Warn(ex.Message); }
    }

    private static bool Confirm(string message) =>
        MessageBox.Show(message, "Inventory", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    private static void Warn(string message) =>
        MessageBox.Show(message, "Inventory", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}