using System;
using System.Drawing;
using System.Windows.Forms;

namespace SandriasDeliciousConcept.Delivery
{
    partial class DeliveryScheduleForm
    {
        private System.ComponentModel.IContainer? components = null;

        private FlowLayoutPanel pnlTop;
        private Button btnSave;
        private Button btnCancel;
        private GroupBox grpScheduleDetails;
        private Label lblRequest;
        private ComboBox cmbApprovedRequest;
        private Label lblRequestInfo;
        private Label lblPersonnel;
        private ComboBox cmbPersonnel;
        private Label lblPersonnelInfo;
        private Label lblScheduledDate;
        private DateTimePicker dtpScheduledDate;
        private Label lblVehicle;
        private TextBox txtVehicle;
        private Label lblDeliveryAddress;
        private TextBox txtDeliveryAddress;
        private Label lblRemarks;
        private TextBox txtRemarks;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlTop = new FlowLayoutPanel();
            btnSave = new Button();
            btnCancel = new Button();
            grpScheduleDetails = new GroupBox();
            lblRequest = new Label();
            cmbApprovedRequest = new ComboBox();
            lblRequestInfo = new Label();
            lblPersonnel = new Label();
            cmbPersonnel = new ComboBox();
            lblPersonnelInfo = new Label();
            lblScheduledDate = new Label();
            dtpScheduledDate = new DateTimePicker();
            lblVehicle = new Label();
            txtVehicle = new TextBox();
            lblDeliveryAddress = new Label();
            txtDeliveryAddress = new TextBox();
            lblRemarks = new Label();
            txtRemarks = new TextBox();

            pnlTop.SuspendLayout();
            grpScheduleDetails.SuspendLayout();
            SuspendLayout();

            // 
            // pnlTop
            // 
            pnlTop.AutoSize = true;
            pnlTop.Controls.Add(btnSave);
            pnlTop.Controls.Add(btnCancel);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Padding = new Padding(8);
            pnlTop.Size = new Size(760, 46);
            pnlTop.TabIndex = 0;

            // 
            // btnSave
            // 
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(125, 27);
            btnSave.TabIndex = 0;
            btnSave.Text = "Schedule Delivery";
            btnSave.UseVisualStyleBackColor = true;

            // 
            // btnCancel
            // 
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(80, 27);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Clear";
            btnCancel.UseVisualStyleBackColor = true;

            // 
            // grpScheduleDetails
            // 
            grpScheduleDetails.Controls.Add(lblRequest);
            grpScheduleDetails.Controls.Add(cmbApprovedRequest);
            grpScheduleDetails.Controls.Add(lblRequestInfo);
            grpScheduleDetails.Controls.Add(lblPersonnel);
            grpScheduleDetails.Controls.Add(cmbPersonnel);
            grpScheduleDetails.Controls.Add(lblPersonnelInfo);
            grpScheduleDetails.Controls.Add(lblScheduledDate);
            grpScheduleDetails.Controls.Add(dtpScheduledDate);
            grpScheduleDetails.Controls.Add(lblVehicle);
            grpScheduleDetails.Controls.Add(txtVehicle);
            grpScheduleDetails.Controls.Add(lblDeliveryAddress);
            grpScheduleDetails.Controls.Add(txtDeliveryAddress);
            grpScheduleDetails.Controls.Add(lblRemarks);
            grpScheduleDetails.Controls.Add(txtRemarks);
            grpScheduleDetails.Dock = DockStyle.Fill;
            grpScheduleDetails.Location = new Point(0, 46);
            grpScheduleDetails.Name = "grpScheduleDetails";
            grpScheduleDetails.Padding = new Padding(10);
            grpScheduleDetails.Size = new Size(760, 394);
            grpScheduleDetails.TabIndex = 1;
            grpScheduleDetails.TabStop = false;
            grpScheduleDetails.Text = "Schedule Delivery Details";

            // Approved Request
            lblRequest.AutoSize = true;
            lblRequest.Location = new Point(15, 28);
            lblRequest.Name = "lblRequest";
            lblRequest.Text = "Approved Request:";

            cmbApprovedRequest.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbApprovedRequest.FormattingEnabled = true;
            cmbApprovedRequest.Location = new Point(140, 24);
            cmbApprovedRequest.Name = "cmbApprovedRequest";
            cmbApprovedRequest.Size = new Size(220, 23);
            cmbApprovedRequest.TabIndex = 0;

            lblRequestInfo.AutoSize = true;
            lblRequestInfo.ForeColor = SystemColors.GrayText;
            lblRequestInfo.Location = new Point(140, 50);
            lblRequestInfo.Name = "lblRequestInfo";
            lblRequestInfo.Text = "Loading approved requests...";

            // Assigned Personnel
            lblPersonnel.AutoSize = true;
            lblPersonnel.Location = new Point(385, 28);
            lblPersonnel.Name = "lblPersonnel";
            lblPersonnel.Text = "Assigned Personnel:";

            cmbPersonnel.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPersonnel.FormattingEnabled = true;
            cmbPersonnel.Location = new Point(505, 24);
            cmbPersonnel.Name = "cmbPersonnel";
            cmbPersonnel.Size = new Size(230, 23);
            cmbPersonnel.TabIndex = 1;

            lblPersonnelInfo.AutoSize = true;
            lblPersonnelInfo.ForeColor = SystemColors.GrayText;
            lblPersonnelInfo.Location = new Point(505, 50);
            lblPersonnelInfo.Name = "lblPersonnelInfo";
            lblPersonnelInfo.Text = "Loading personnel...";

            // Scheduled Date & Time
            lblScheduledDate.AutoSize = true;
            lblScheduledDate.Location = new Point(15, 82);
            lblScheduledDate.Name = "lblScheduledDate";
            lblScheduledDate.Text = "Scheduled Date:";

            dtpScheduledDate.CustomFormat = "MMM dd, yyyy  hh:mm tt";
            dtpScheduledDate.Format = DateTimePickerFormat.Custom;
            dtpScheduledDate.Location = new Point(140, 78);
            dtpScheduledDate.MinDate = DateTime.Now;
            dtpScheduledDate.Name = "dtpScheduledDate";
            dtpScheduledDate.Size = new Size(220, 23);
            dtpScheduledDate.TabIndex = 2;
            dtpScheduledDate.Value = DateTime.Now.AddHours(1);

            // Vehicle
            lblVehicle.AutoSize = true;
            lblVehicle.Location = new Point(385, 82);
            lblVehicle.Name = "lblVehicle";
            lblVehicle.Text = "Vehicle:";

            txtVehicle.Location = new Point(505, 78);
            txtVehicle.Name = "txtVehicle";
            txtVehicle.PlaceholderText = "Enter vehicle details...";
            txtVehicle.Size = new Size(230, 23);
            txtVehicle.TabIndex = 3;

            // Delivery Address
            lblDeliveryAddress.AutoSize = true;
            lblDeliveryAddress.Location = new Point(15, 122);
            lblDeliveryAddress.Name = "lblDeliveryAddress";
            lblDeliveryAddress.Text = "Delivery Address:";

            txtDeliveryAddress.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDeliveryAddress.Location = new Point(140, 118);
            txtDeliveryAddress.Multiline = true;
            txtDeliveryAddress.Name = "txtDeliveryAddress";
            txtDeliveryAddress.ScrollBars = ScrollBars.Vertical;
            txtDeliveryAddress.Size = new Size(595, 75);
            txtDeliveryAddress.TabIndex = 4;

            // Remarks
            lblRemarks.AutoSize = true;
            lblRemarks.Location = new Point(15, 208);
            lblRemarks.Name = "lblRemarks";
            lblRemarks.Text = "Remarks:";

            txtRemarks.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtRemarks.Location = new Point(140, 204);
            txtRemarks.Multiline = true;
            txtRemarks.Name = "txtRemarks";
            txtRemarks.ScrollBars = ScrollBars.Vertical;
            txtRemarks.Size = new Size(595, 165);
            txtRemarks.TabIndex = 5;

            // 
            // DeliveryScheduleForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(760, 440);
            Controls.Add(grpScheduleDetails);
            Controls.Add(pnlTop);
            MinimumSize = new Size(700, 400);
            Name = "DeliveryScheduleForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Schedule Delivery";

            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            grpScheduleDetails.ResumeLayout(false);
            grpScheduleDetails.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}