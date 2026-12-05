using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace SandriasDeliciousConcept.Purchasing
{
    public partial class PurchaseRequest : Form
    {
        private readonly PurchaseRequestService _service =
            new PurchaseRequestService();

        private readonly PrintDocument _printDocument = new PrintDocument();

        private string _printContent = string.Empty;

        public PurchaseRequest()
        {
            InitializeComponent();

            Load += PurchaseRequest_Load;
            dgvPurchaseRequests.SelectionChanged +=
                DgvPurchaseRequests_SelectionChanged;

            _printDocument.PrintPage += PrintDocument_PrintPage;
        }

        public void PrepareForDashboard()
        {
            // Kept for backward compatibility.
        }

        private void PurchaseRequest_Load(object? sender, EventArgs e)
        {
            LoadPurchaseRequests();
            UpdateRowActionButtons();
        }

        private void DgvPurchaseRequests_SelectionChanged(
            object? sender,
            EventArgs e)
        {
            UpdateRowActionButtons();
        }

        private void UpdateRowActionButtons()
        {
            bool hasSelection =
                dgvPurchaseRequests.CurrentRow != null &&
                dgvPurchaseRequests.SelectedRows.Count > 0;

            btnViewDetails.Enabled = hasSelection;
            btnEditRequest.Enabled = hasSelection;
            btnPrintRequest.Enabled = hasSelection;
        }

        private void LoadPurchaseRequests()
        {
            try
            {
                DataTable dt = _service.GetAllPurchaseRequests();

                dgvPurchaseRequests.DataSource = dt;

                FormatGrid();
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
            if (dgvPurchaseRequests.Columns.Contains("PurchaseRequestID"))
                dgvPurchaseRequests.Columns["PurchaseRequestID"]!.Visible = false;

            if (dgvPurchaseRequests.Columns.Contains("PRNumber"))
                dgvPurchaseRequests.Columns["PRNumber"]!.HeaderText = "PR Number";

            if (dgvPurchaseRequests.Columns.Contains("RequestedBy"))
                dgvPurchaseRequests.Columns["RequestedBy"]!.HeaderText = "Requested By";

            if (dgvPurchaseRequests.Columns.Contains("RequestDate"))
            {
                dgvPurchaseRequests.Columns["RequestDate"]!.HeaderText = "Request Date";
                dgvPurchaseRequests.Columns["RequestDate"]!.DefaultCellStyle.Format =
                    "MMM dd, yyyy";
            }

            if (dgvPurchaseRequests.Columns.Contains("RequiredDate"))
            {
                dgvPurchaseRequests.Columns["RequiredDate"]!.HeaderText = "Required Date";
                dgvPurchaseRequests.Columns["RequiredDate"]!.DefaultCellStyle.Format =
                    "MMM dd, yyyy";
            }

            if (dgvPurchaseRequests.Columns.Contains("RequestStatus"))
                dgvPurchaseRequests.Columns["RequestStatus"]!.HeaderText = "Status";

            if (dgvPurchaseRequests.Columns.Contains("TotalEstimatedAmount"))
            {
                dgvPurchaseRequests.Columns["TotalEstimatedAmount"]!.HeaderText =
                    "Estimated Amount";

                dgvPurchaseRequests.Columns["TotalEstimatedAmount"]!.DefaultCellStyle.Format =
                    "N2";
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

            object? value =
                dgvPurchaseRequests.CurrentRow.Cells["PurchaseRequestID"].Value;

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

        private void btnSearch_Click(object? sender, EventArgs e)
        {
            SearchPurchaseRequests();
        }

        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            SearchPurchaseRequests();
        }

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
            try
            {
                string requestedBy = Interaction.InputBox(
                    "Enter the name of the requester:",
                    "New Purchase Request",
                    "");

                if (string.IsNullOrWhiteSpace(requestedBy))
                    return;

                string purpose = Interaction.InputBox(
                    "Enter the purpose of this purchase request:",
                    "New Purchase Request",
                    "");

                string requiredDateText = Interaction.InputBox(
                    "Enter the required date (MM/dd/yyyy), or leave blank:",
                    "New Purchase Request",
                    "");

                DateTime? requiredDate = null;

                if (!string.IsNullOrWhiteSpace(requiredDateText))
                {
                    if (!DateTime.TryParse(
                        requiredDateText,
                        CultureInfo.CurrentCulture,
                        DateTimeStyles.None,
                        out DateTime parsedDate))
                    {
                        MessageBox.Show(
                            "Invalid required date. Please use MM/dd/yyyy.",
                            "Invalid Date",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }

                    requiredDate = parsedDate;
                }

                string budgetText = Interaction.InputBox(
                    "Enter the estimated budget, or leave blank:",
                    "New Purchase Request",
                    "");

                decimal? estimatedBudget = null;

                if (!string.IsNullOrWhiteSpace(budgetText))
                {
                    if (!decimal.TryParse(
                        budgetText,
                        NumberStyles.Number,
                        CultureInfo.CurrentCulture,
                        out decimal budget) || budget < 0)
                    {
                        MessageBox.Show(
                            "Please enter a valid estimated budget.",
                            "Invalid Budget",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }

                    estimatedBudget = budget;
                }

                string prNumber =
                    "PR-" + DateTime.Now.ToString("yyyyMMddHHmmss");

                int newRequestID = _service.AddPurchaseRequest(
                    prNumber,
                    null,
                    requestedBy.Trim(),
                    DateTime.Now,
                    requiredDate,
                    string.IsNullOrWhiteSpace(purpose) ? null : purpose.Trim(),
                    estimatedBudget);

                if (newRequestID > 0)
                {
                    MessageBox.Show(
                        "Purchase request created successfully.\n\nPR Number: " +
                        prNumber,
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    LoadPurchaseRequests();
                }
                else
                {
                    MessageBox.Show(
                        "The purchase request was not created.",
                        "Save Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to create purchase request.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnEditRequest_Click(object? sender, EventArgs e)
        {
            int requestID = GetSelectedRequestID();

            if (requestID == 0)
                return;

            try
            {
                DataSet ds = _service.GetPurchaseRequestById(requestID);

                if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                {
                    MessageBox.Show("Purchase request not found.");
                    return;
                }

                DataRow row = ds.Tables[0].Rows[0];

                string requestedBy = GetString(row, "RequestedBy");
                string purpose = GetString(row, "Purpose");
                string requiredDateText = GetDateString(row, "RequiredDate");
                string budgetText = GetDecimalString(row, "EstimatedBudget");

                requestedBy = Interaction.InputBox(
                    "Enter the requester:",
                    "Edit Purchase Request",
                    requestedBy);

                if (string.IsNullOrWhiteSpace(requestedBy))
                    return;

                purpose = Interaction.InputBox(
                    "Enter the purpose:",
                    "Edit Purchase Request",
                    purpose);

                requiredDateText = Interaction.InputBox(
                    "Enter the required date (MM/dd/yyyy), or leave blank:",
                    "Edit Purchase Request",
                    requiredDateText);

                DateTime? requiredDate = null;

                if (!string.IsNullOrWhiteSpace(requiredDateText))
                {
                    if (!DateTime.TryParse(
                        requiredDateText,
                        out DateTime parsedDate))
                    {
                        MessageBox.Show("Invalid required date.");
                        return;
                    }

                    requiredDate = parsedDate;
                }

                budgetText = Interaction.InputBox(
                    "Enter the estimated budget, or leave blank:",
                    "Edit Purchase Request",
                    budgetText);

                decimal? budget = null;

                if (!string.IsNullOrWhiteSpace(budgetText))
                {
                    if (!decimal.TryParse(
                        budgetText,
                        NumberStyles.Number,
                        CultureInfo.CurrentCulture,
                        out decimal parsedBudget) || parsedBudget < 0)
                    {
                        MessageBox.Show(
                            "Please enter a valid estimated budget.");

                        return;
                    }

                    budget = parsedBudget;
                }

                _service.UpdatePurchaseRequest(
                    requestID,
                    GetNullableString(row, "RequisitionReference"),
                    requestedBy.Trim(),
                    requiredDate,
                    string.IsNullOrWhiteSpace(purpose) ? null : purpose.Trim(),
                    budget);

                MessageBox.Show(
                    "Purchase request updated successfully.",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadPurchaseRequests();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to update purchase request.\n\n" + ex.Message,
                    "Update Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnViewDetails_Click(object? sender, EventArgs e)
        {
            int requestID = GetSelectedRequestID();

            if (requestID == 0)
                return;

            try
            {
                DataSet ds = _service.GetPurchaseRequestById(requestID);

                if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                {
                    MessageBox.Show("Purchase request not found.");
                    return;
                }

                DataRow row = ds.Tables[0].Rows[0];

                string details =
                    "PURCHASE REQUEST DETAILS\n\n" +
                    "PR Number: " + GetString(row, "PRNumber") + "\n" +
                    "Requester: " + GetString(row, "RequestedBy") + "\n" +
                    "Request Date: " + GetDateString(row, "RequestDate") + "\n" +
                    "Required Date: " + GetDateString(row, "RequiredDate") + "\n" +
                    "Purpose: " + GetString(row, "Purpose") + "\n" +
                    "Estimated Budget: " + GetDecimalString(row, "EstimatedBudget") + "\n" +
                    "Total Estimated Amount: " + GetDecimalString(row, "TotalEstimatedAmount") + "\n" +
                    "Status: " + GetString(row, "RequestStatus") + "\n\n" +
                    "REQUEST ITEMS\n";

                if (ds.Tables.Count > 1)
                {
                    DataTable items = ds.Tables[1];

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
                                "\nQuantity: " + GetDecimalString(item, "Quantity") +
                                "\nUnit: " + GetString(item, "Unit") +
                                "\nEstimated Unit Price: " + GetDecimalString(item, "EstimatedUnitPrice") +
                                "\nEstimated Subtotal: " + GetDecimalString(item, "EstimatedSubtotal") +
                                "\nRemarks: " + GetString(item, "Remarks") +
                                "\n------------------------------\n";
                        }
                    }
                }
                else
                {
                    details += "\nItem information was not returned.";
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

        private void btnLoadRequisition_Click(object? sender, EventArgs e)
        {
            try
            {
                DataTable requisitions = _service.GetApprovedRequisitions();

                if (requisitions.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "There are currently no approved requisitions available for Purchasing.",
                        "No Approved Requisitions",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }

                string availableNumbers = string.Join(
                    Environment.NewLine,
                    System.Linq.Enumerable.Select(
                        requisitions.AsEnumerable(),
                        row => Convert.ToString(row["RfNumber"]) ?? string.Empty));

                string selectedRfNumber = Interaction.InputBox(
                    "Enter the RF Number you want to load:\n\n" +
                    availableNumbers,
                    "Load Approved Requisition",
                    "");

                if (string.IsNullOrWhiteSpace(selectedRfNumber))
                    return;

                DataRow[] matches = requisitions.Select(
                    "RfNumber = '" + selectedRfNumber.Trim().Replace("'", "''") + "'");

                if (matches.Length == 0)
                {
                    MessageBox.Show(
                        "The RF Number was not found in the approved requisitions list.",
                        "Requisition Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                DataRow requisition = matches[0];

                int rfId = Convert.ToInt32(requisition["RfId"]);

                DataTable requisitionItems =
                    _service.GetRequisitionItems(rfId);

                if (requisitionItems.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "The selected requisition has no items. No Purchase Request was created.",
                        "No Requisition Items",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                string rfNumber = Convert.ToString(requisition["RfNumber"]) ?? "";

                string requestedBy =
                    Convert.ToString(requisition["Requester"]) ?? "";

                string purpose =
                    Convert.ToString(requisition["Purpose"]) ?? "";

                DateTime? requiredDate = null;

                if (requisition["RequiredDate"] != DBNull.Value)
                {
                    requiredDate = Convert.ToDateTime(
                        requisition["RequiredDate"]);
                }

                DialogResult confirmation = MessageBox.Show(
                    "Load this approved requisition into Purchasing?\n\n" +
                    "RF Number: " + rfNumber + "\n" +
                    "Requester: " + requestedBy + "\n" +
                    "Items: " + requisitionItems.Rows.Count + "\n\n" +
                    "A new Purchase Request will be created with the requisition items.",
                    "Confirm Requisition",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirmation != DialogResult.Yes)
                    return;

                string prNumber =
                    "PR-" + DateTime.Now.ToString("yyyyMMddHHmmss");

                int newRequestID = _service.AddPurchaseRequest(
                    prNumber,
                    rfNumber,
                    string.IsNullOrWhiteSpace(requestedBy)
                        ? "Requisition"
                        : requestedBy,
                    DateTime.Now,
                    requiredDate,
                    string.IsNullOrWhiteSpace(purpose) ? null : purpose,
                    null,
                    rfId);

                if (newRequestID <= 0)
                {
                    MessageBox.Show(
                        "The Purchase Request could not be created.",
                        "Creation Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                foreach (DataRow item in requisitionItems.Rows)
                {
                    int rfItemId = Convert.ToInt32(item["RfItemId"]);

                    string itemName =
                        Convert.ToString(item["ItemName"]) ?? "";

                    string unit =
                        Convert.ToString(item["Unit"]) ?? "";

                    decimal quantity =
                        Convert.ToDecimal(item["Quantity"]);

                    string? notes = item["Notes"] == DBNull.Value
                        ? null
                        : Convert.ToString(item["Notes"]);

                    _service.AddPurchaseRequestItem(
                        newRequestID,
                        null,
                        itemName,
                        quantity,
                        unit,
                        null,
                        notes,
                        rfItemId);
                }

                MessageBox.Show(
                    "The approved requisition was successfully loaded into Purchasing.\n\n" +
                    "RF Number: " + rfNumber + "\n" +
                    "PR Number: " + prNumber + "\n" +
                    "Items copied: " + requisitionItems.Rows.Count,
                    "Requisition Loaded",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadPurchaseRequests();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load the requisition.\n\n" + ex.Message,
                    "Requisition Integration Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnPrintRequest_Click(object? sender, EventArgs e)
        {
            int requestID = GetSelectedRequestID();

            if (requestID == 0)
                return;

            try
            {
                DataSet ds = _service.GetPurchaseRequestById(requestID);

                if (ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                {
                    MessageBox.Show("Purchase request not found.");
                    return;
                }

                DataRow row = ds.Tables[0].Rows[0];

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
                    "Status: " + GetString(row, "RequestStatus") + "\n\n" +
                    "REQUEST ITEMS\n" +
                    "------------------------------------------\n";

                if (ds.Tables.Count > 1)
                {
                    foreach (DataRow item in ds.Tables[1].Rows)
                    {
                        _printContent +=
                            "Item: " + GetString(item, "ItemName") + "\n" +
                            "Code: " + GetString(item, "ItemCode") + "\n" +
                            "Quantity: " + GetDecimalString(item, "Quantity") + " " +
                            GetString(item, "Unit") + "\n" +
                            "Unit Price: " + GetDecimalString(item, "EstimatedUnitPrice") + "\n" +
                            "Subtotal: " + GetDecimalString(item, "EstimatedSubtotal") + "\n" +
                            "Remarks: " + GetString(item, "Remarks") + "\n" +
                            "------------------------------------------\n";
                    }
                }

                using PrintPreviewDialog preview = new PrintPreviewDialog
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
                    "Unable to prepare the purchase request for printing.\n\n" +
                    ex.Message,
                    "Print Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void PrintDocument_PrintPage(
            object? sender,
            PrintPageEventArgs e)
        {
            if (e.Graphics == null)
                return;

            using Font font = new Font("Arial", 10);

            e.Graphics.DrawString(
                _printContent,
                font,
                Brushes.Black,
                e.MarginBounds);
        }

        private string GetString(DataRow row, string column)
        {
            if (!row.Table.Columns.Contains(column) ||
                row[column] == DBNull.Value)
            {
                return string.Empty;
            }

            return Convert.ToString(row[column]) ?? string.Empty;
        }

        private string? GetNullableString(DataRow row, string column)
        {
            if (!row.Table.Columns.Contains(column) ||
                row[column] == DBNull.Value)
            {
                return null;
            }

            return Convert.ToString(row[column]);
        }

        private string GetDateString(DataRow row, string column)
        {
            if (!row.Table.Columns.Contains(column) ||
                row[column] == DBNull.Value)
            {
                return string.Empty;
            }

            if (DateTime.TryParse(
                row[column].ToString(),
                out DateTime date))
            {
                return date.ToString("MM/dd/yyyy");
            }

            return string.Empty;
        }

        private string GetDecimalString(DataRow row, string column)
        {
            if (!row.Table.Columns.Contains(column) ||
                row[column] == DBNull.Value)
            {
                return string.Empty;
            }

            if (decimal.TryParse(
                row[column].ToString(),
                out decimal value))
            {
                return value.ToString("N2");
            }

            return string.Empty;
        }
    }
}