#nullable disable
using System;
using System.Drawing;
using System.Windows.Forms;

namespace SandriasDeliciousConcept.Delivery
{
    partial class DeliveryScheduleForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlPageHeader;
        private Panel pnlBrandBadge;
        private Label lblBrandInitials;
        private Label lblPageTitle;
        private Label lblPageSubtitle;

        private Panel pnlMainCanvas;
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

        private Panel pnlFooter;
        private Button btnSave;
        private Button btnCancel;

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
            pnlPageHeader = new Panel();
            pnlBrandBadge = new Panel();
            lblBrandInitials = new Label();
            lblPageTitle = new Label();
            lblPageSubtitle = new Label();

            pnlMainCanvas = new Panel();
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

            pnlFooter = new Panel();
            btnSave = new Button();
            btnCancel = new Button();

            pnlPageHeader.SuspendLayout();
            pnlBrandBadge.SuspendLayout();
            pnlMainCanvas.SuspendLayout();
            grpScheduleDetails.SuspendLayout();
            pnlFooter.SuspendLayout();
            SuspendLayout();

            // 
            // pnlPageHeader
            // 
            pnlPageHeader.BackColor = Color.White;
            pnlPageHeader.Controls.Add(pnlBrandBadge);
            pnlPageHeader.Controls.Add(lblPageTitle);
            pnlPageHeader.Controls.Add(lblPageSubtitle);
            pnlPageHeader.Dock = DockStyle.Top;
            pnlPageHeader.Location = new Point(0, 0);
            pnlPageHeader.Name = "pnlPageHeader";
            pnlPageHeader.Size = new Size(820, 72);
            pnlPageHeader.TabIndex = 0;

            // 
            // pnlBrandBadge
            // 
            pnlBrandBadge.BackColor = Color.FromArgb(17, 24, 39);
            pnlBrandBadge.Controls.Add(lblBrandInitials);
            pnlBrandBadge.Location = new Point(24, 16);
            pnlBrandBadge.Name = "pnlBrandBadge";
            pnlBrandBadge.Size = new Size(40, 40);
            pnlBrandBadge.TabIndex = 0;

            // 
            // lblBrandInitials
            // 
            lblBrandInitials.Dock = DockStyle.Fill;
            lblBrandInitials.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblBrandInitials.ForeColor = Color.White;
            lblBrandInitials.Location = new Point(0, 0);
            lblBrandInitials.Name = "lblBrandInitials";
            lblBrandInitials.Size = new Size(40, 40);
            lblBrandInitials.Text = "SC";
            lblBrandInitials.TextAlign = ContentAlignment.MiddleCenter;

            // 
            // lblPageTitle
            // 
            lblPageTitle.AutoSize = true;
            lblPageTitle.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            lblPageTitle.ForeColor = Color.FromArgb(17, 24, 39);
            lblPageTitle.Location = new Point(76, 13);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(173, 28);
            lblPageTitle.TabIndex = 1;
            lblPageTitle.Text = "Schedule Delivery";

            // 
            // lblPageSubtitle
            // 
            lblPageSubtitle.AutoSize = true;
            lblPageSubtitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblPageSubtitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblPageSubtitle.Location = new Point(77, 41);
            lblPageSubtitle.Name = "lblPageSubtitle";
            lblPageSubtitle.Size = new Size(310, 15);
            lblPageSubtitle.TabIndex = 2;
            lblPageSubtitle.Text = "Assign personnel, vehicle, and schedule for an approved order.";

            // 
            // pnlFooter
            // 
            pnlFooter.BackColor = Color.White;
            pnlFooter.Controls.Add(btnSave);
            pnlFooter.Controls.Add(btnCancel);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 496);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(820, 64);
            pnlFooter.TabIndex = 2;

            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSave.BackColor = Color.FromArgb(17, 24, 39);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 65, 81);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(552, 13);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(146, 38);
            btnSave.TabIndex = 0;
            btnSave.Text = "Schedule Delivery";
            btnSave.UseVisualStyleBackColor = false;

            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCancel.BackColor = Color.White;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnCancel.FlatAppearance.BorderSize = 1;
            btnCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(55, 65, 81);
            btnCancel.Location = new Point(708, 13);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(88, 38);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Clear";
            btnCancel.UseVisualStyleBackColor = false;

            // 
            // pnlMainCanvas
            // 
            pnlMainCanvas.BackColor = Color.FromArgb(243, 244, 246);
            pnlMainCanvas.Controls.Add(grpScheduleDetails);
            pnlMainCanvas.Dock = DockStyle.Fill;
            pnlMainCanvas.Location = new Point(0, 72);
            pnlMainCanvas.Name = "pnlMainCanvas";
            pnlMainCanvas.Padding = new Padding(24, 18, 24, 18);
            pnlMainCanvas.Size = new Size(820, 424);
            pnlMainCanvas.TabIndex = 1;

            // 
            // grpScheduleDetails
            // 
            grpScheduleDetails.BackColor = Color.White;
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
            grpScheduleDetails.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpScheduleDetails.ForeColor = Color.FromArgb(17, 24, 39);
            grpScheduleDetails.Location = new Point(24, 18);
            grpScheduleDetails.Name = "grpScheduleDetails";
            grpScheduleDetails.Padding = new Padding(20);
            grpScheduleDetails.Size = new Size(772, 388);
            grpScheduleDetails.TabIndex = 1;
            grpScheduleDetails.TabStop = false;
            grpScheduleDetails.Text = "SCHEDULE DELIVERY DETAILS";

            // 
            // lblRequest
            // 
            lblRequest.AutoSize = true;
            lblRequest.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblRequest.ForeColor = Color.FromArgb(55, 65, 81);
            lblRequest.Location = new Point(20, 28);
            lblRequest.Name = "lblRequest";
            lblRequest.Size = new Size(109, 15);
            lblRequest.TabIndex = 0;
            lblRequest.Text = "Approved Request:";

            // 
            // cmbApprovedRequest
            // 
            cmbApprovedRequest.BackColor = Color.FromArgb(249, 250, 251);
            cmbApprovedRequest.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbApprovedRequest.FlatStyle = FlatStyle.Flat;
            cmbApprovedRequest.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            cmbApprovedRequest.ForeColor = Color.FromArgb(17, 24, 39);
            cmbApprovedRequest.FormattingEnabled = true;
            cmbApprovedRequest.Location = new Point(20, 47);
            cmbApprovedRequest.Name = "cmbApprovedRequest";
            cmbApprovedRequest.Size = new Size(356, 24);
            cmbApprovedRequest.TabIndex = 0;

            // 
            // lblRequestInfo
            // 
            lblRequestInfo.AutoSize = true;
            lblRequestInfo.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblRequestInfo.ForeColor = Color.FromArgb(107, 114, 128);
            lblRequestInfo.Location = new Point(20, 74);
            lblRequestInfo.Name = "lblRequestInfo";
            lblRequestInfo.Size = new Size(161, 15);
            lblRequestInfo.TabIndex = 1;
            lblRequestInfo.Text = "Loading approved requests...";

            // 
            // lblPersonnel
            // 
            lblPersonnel.AutoSize = true;
            lblPersonnel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblPersonnel.ForeColor = Color.FromArgb(55, 65, 81);
            lblPersonnel.Location = new Point(396, 28);
            lblPersonnel.Name = "lblPersonnel";
            lblPersonnel.Size = new Size(116, 15);
            lblPersonnel.TabIndex = 2;
            lblPersonnel.Text = "Assigned Personnel:";

            // 
            // cmbPersonnel
            // 
            cmbPersonnel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cmbPersonnel.BackColor = Color.FromArgb(249, 250, 251);
            cmbPersonnel.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPersonnel.FlatStyle = FlatStyle.Flat;
            cmbPersonnel.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            cmbPersonnel.ForeColor = Color.FromArgb(17, 24, 39);
            cmbPersonnel.FormattingEnabled = true;
            cmbPersonnel.Location = new Point(396, 47);
            cmbPersonnel.Name = "cmbPersonnel";
            cmbPersonnel.Size = new Size(356, 24);
            cmbPersonnel.TabIndex = 1;

            // 
            // lblPersonnelInfo
            // 
            lblPersonnelInfo.AutoSize = true;
            lblPersonnelInfo.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblPersonnelInfo.ForeColor = Color.FromArgb(107, 114, 128);
            lblPersonnelInfo.Location = new Point(396, 74);
            lblPersonnelInfo.Name = "lblPersonnelInfo";
            lblPersonnelInfo.Size = new Size(116, 15);
            lblPersonnelInfo.TabIndex = 3;
            lblPersonnelInfo.Text = "Loading personnel...";

            // 
            // lblScheduledDate
            // 
            lblScheduledDate.AutoSize = true;
            lblScheduledDate.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblScheduledDate.ForeColor = Color.FromArgb(55, 65, 81);
            lblScheduledDate.Location = new Point(20, 102);
            lblScheduledDate.Name = "lblScheduledDate";
            lblScheduledDate.Size = new Size(93, 15);
            lblScheduledDate.TabIndex = 4;
            lblScheduledDate.Text = "Scheduled Date:";

            // 
            // dtpScheduledDate
            // 
            dtpScheduledDate.CustomFormat = "MMM dd, yyyy  hh:mm tt";
            dtpScheduledDate.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            dtpScheduledDate.Format = DateTimePickerFormat.Custom;
            dtpScheduledDate.Location = new Point(20, 121);
            dtpScheduledDate.MinDate = DateTime.Now;
            dtpScheduledDate.Name = "dtpScheduledDate";
            dtpScheduledDate.Size = new Size(356, 24);
            dtpScheduledDate.TabIndex = 2;
            dtpScheduledDate.Value = DateTime.Now.AddHours(1);

            // 
            // lblVehicle
            // 
            lblVehicle.AutoSize = true;
            lblVehicle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblVehicle.ForeColor = Color.FromArgb(55, 65, 81);
            lblVehicle.Location = new Point(396, 102);
            lblVehicle.Name = "lblVehicle";
            lblVehicle.Size = new Size(48, 15);
            lblVehicle.TabIndex = 5;
            lblVehicle.Text = "Vehicle:";

            // 
            // txtVehicle
            // 
            txtVehicle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtVehicle.BackColor = Color.FromArgb(249, 250, 251);
            txtVehicle.BorderStyle = BorderStyle.FixedSingle;
            txtVehicle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            txtVehicle.ForeColor = Color.FromArgb(17, 24, 39);
            txtVehicle.Location = new Point(396, 121);
            txtVehicle.Name = "txtVehicle";
            txtVehicle.PlaceholderText = "Enter vehicle details...";
            txtVehicle.Size = new Size(356, 24);
            txtVehicle.TabIndex = 3;

            // 
            // lblDeliveryAddress
            // 
            lblDeliveryAddress.AutoSize = true;
            lblDeliveryAddress.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblDeliveryAddress.ForeColor = Color.FromArgb(55, 65, 81);
            lblDeliveryAddress.Location = new Point(20, 160);
            lblDeliveryAddress.Name = "lblDeliveryAddress";
            lblDeliveryAddress.Size = new Size(99, 15);
            lblDeliveryAddress.TabIndex = 6;
            lblDeliveryAddress.Text = "Delivery Address:";

            // 
            // txtDeliveryAddress
            // 
            txtDeliveryAddress.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtDeliveryAddress.BackColor = Color.FromArgb(249, 250, 251);
            txtDeliveryAddress.BorderStyle = BorderStyle.FixedSingle;
            txtDeliveryAddress.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            txtDeliveryAddress.ForeColor = Color.FromArgb(17, 24, 39);
            txtDeliveryAddress.Location = new Point(20, 179);
            txtDeliveryAddress.Multiline = true;
            txtDeliveryAddress.Name = "txtDeliveryAddress";
            txtDeliveryAddress.ScrollBars = ScrollBars.Vertical;
            txtDeliveryAddress.Size = new Size(732, 68);
            txtDeliveryAddress.TabIndex = 4;

            // 
            // lblRemarks
            // 
            lblRemarks.AutoSize = true;
            lblRemarks.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblRemarks.ForeColor = Color.FromArgb(55, 65, 81);
            lblRemarks.Location = new Point(20, 260);
            lblRemarks.Name = "lblRemarks";
            lblRemarks.Size = new Size(55, 15);
            lblRemarks.TabIndex = 7;
            lblRemarks.Text = "Remarks:";

            // 
            // txtRemarks
            // 
            txtRemarks.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtRemarks.BackColor = Color.FromArgb(249, 250, 251);
            txtRemarks.BorderStyle = BorderStyle.FixedSingle;
            txtRemarks.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            txtRemarks.ForeColor = Color.FromArgb(17, 24, 39);
            txtRemarks.Location = new Point(20, 279);
            txtRemarks.Multiline = true;
            txtRemarks.Name = "txtRemarks";
            txtRemarks.ScrollBars = ScrollBars.Vertical;
            txtRemarks.Size = new Size(732, 88);
            txtRemarks.TabIndex = 5;

            // 
            // DeliveryScheduleForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            ClientSize = new Size(820, 560);
            Controls.Add(pnlMainCanvas);
            Controls.Add(pnlPageHeader);
            Controls.Add(pnlFooter);
            MinimumSize = new Size(740, 480);
            Name = "DeliveryScheduleForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sandria's Commissary — Schedule Delivery";

            pnlPageHeader.ResumeLayout(false);
            pnlPageHeader.PerformLayout();
            pnlBrandBadge.ResumeLayout(false);
            pnlMainCanvas.ResumeLayout(false);
            grpScheduleDetails.ResumeLayout(false);
            grpScheduleDetails.PerformLayout();
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}