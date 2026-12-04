using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SandriasDeliciousConcept.Contracts;

namespace SandriasDeliciousConcept.Requisition;

public partial class RequisitionDetailsForm : Form
{
    private readonly IRequisitionService _svc;
    private readonly RequisitionDto _rf;
    private readonly CurrentUser _user;

    public RequisitionDetailsForm(IRequisitionService svc, RequisitionDto rf, CurrentUser user)
    {
        InitializeComponent();
        _svc = svc; _rf = rf; _user = user;

        bool packed = rf.OrderType == OrderType.PackedMeal;
        Text = $"Requisition {rf.RfNumber}";
        lblHeader.Text = $"{rf.RfNumber}   |   {(packed ? "Packed meal" : "Catering")}   |   Status: {rf.Status}";

        var lines = new List<string>
        {
            $"Customer: {rf.CustomerName}",
            $"Event date: {rf.EventDate:yyyy-MM-dd}      Venue: {rf.Venue}",
            $"{(packed ? "Total boxes" : "Guests (pax)")}: {rf.Pax}",
            $"Purpose: {rf.Purpose}",
            $"Required date: {rf.RequiredDate:yyyy-MM-dd}",
            $"Requested by: {rf.Requester} on {rf.RequestDate:yyyy-MM-dd}"
        };
        if (!string.IsNullOrWhiteSpace(rf.Remarks)) lines.Add($"Remarks: {rf.Remarks}");
        txtSummary.Text = string.Join(Environment.NewLine, lines);

        colPacks.Visible = packed;
        foreach (var d in rf.Dishes) dgvDishes.Rows.Add(d.DishName, d.Category, d.Packs);
        foreach (var i in rf.Items) dgvItems.Rows.Add(i.ItemName, i.Unit, i.Quantity, i.Notes);

        bool canDecide = user.Role == "Owner" && rf.Status == RequisitionStatus.Pending;
        btnApprove.Visible = btnReturn.Visible = canDecide;
        if (canDecide)
        {
            nudBudget.Value = 0;
        }
        else if (rf.ApprovedBudget.HasValue)
        {
            nudBudget.Value = rf.ApprovedBudget.Value;
            nudBudget.Enabled = false;
        }
        else
        {
            lblBudget.Visible = nudBudget.Visible = false;
        }
    }

    private void btnApprove_Click(object? sender, EventArgs e)
    {
        if (nudBudget.Value <= 0) { Warn("Enter the approved budget before approving."); return; }
        if (MessageBox.Show($"Approve {_rf.RfNumber} with a budget of \u20b1{nudBudget.Value:N2}?",
                "Approve", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        try
        {
            _svc.Approve(_rf.RfId, _user.FullName, nudBudget.Value);
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex) { Warn(ex.Message); }
    }

    private void btnReturn_Click(object? sender, EventArgs e)
    {
        var reason = ReasonPromptForm.Ask(this, "Return requisition", "Reason for returning:");
        if (reason is null) return;
        try
        {
            _svc.Return(_rf.RfId, reason);
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex) { Warn(ex.Message); }
    }

    private static void Warn(string message) =>
        MessageBox.Show(message, "Requisition", MessageBoxButtons.OK, MessageBoxIcon.Warning);
}
