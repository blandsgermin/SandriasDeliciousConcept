#nullable disable
namespace SandriasDeliciousConcept.Requisition
{
    partial class RequisitionListForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle defaultCellStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle alternatingCellStyle = new DataGridViewCellStyle();

            pnlPageHeader = new Panel();
            pnlBrandBadge = new Panel();
            lblBrandInitials = new Label();
            lblPageTitle = new Label();
            lblPageSubtitle = new Label();
            lblUser = new Label();
            btnNew = new Button();

            pnlMainContainer = new Panel();
            pnlCard = new Panel();
            pnlToolbar = new Panel();
            lblStatus = new Label();
            cboStatus = new ComboBox();
            pnlActionButtons = new FlowLayoutPanel();
            btnEdit = new Button();
            btnApprove = new Button();
            btnReturn = new Button();
            btnCancel = new Button();
            btnRefresh = new Button();
            pnlToolbarDivider = new Panel();
            pnlGridWrapper = new Panel();
            dgvRequisitions = new DataGridView();

            pnlPageHeader.SuspendLayout();
            pnlBrandBadge.SuspendLayout();
            pnlMainContainer.SuspendLayout();
            pnlCard.SuspendLayout();
            pnlToolbar.SuspendLayout();
            pnlActionButtons.SuspendLayout();
            pnlGridWrapper.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRequisitions).BeginInit();
            SuspendLayout();

            // 
            // pnlPageHeader
            // 
            pnlPageHeader.BackColor = Color.White;
            pnlPageHeader.Controls.Add(pnlBrandBadge);
            pnlPageHeader.Controls.Add(lblPageTitle);
            pnlPageHeader.Controls.Add(lblPageSubtitle);
            pnlPageHeader.Controls.Add(lblUser);
            pnlPageHeader.Controls.Add(btnNew);
            pnlPageHeader.Dock = DockStyle.Top;
            pnlPageHeader.Location = new Point(0, 0);
            pnlPageHeader.Name = "pnlPageHeader";
            pnlPageHeader.Size = new Size(1120, 76);
            pnlPageHeader.TabIndex = 0;

            // 
            // pnlBrandBadge
            // 
            pnlBrandBadge.BackColor = Color.FromArgb(17, 24, 39);
            pnlBrandBadge.Controls.Add(lblBrandInitials);
            pnlBrandBadge.Location = new Point(24, 18);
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
            lblPageTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblPageTitle.ForeColor = Color.FromArgb(17, 24, 39);
            lblPageTitle.Location = new Point(76, 14);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(127, 28);
            lblPageTitle.TabIndex = 1;
            lblPageTitle.Text = "Requisitions";

            // 
            // lblPageSubtitle
            // 
            lblPageSubtitle.AutoSize = true;
            lblPageSubtitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblPageSubtitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblPageSubtitle.Location = new Point(77, 43);
            lblPageSubtitle.Name = "lblPageSubtitle";
            lblPageSubtitle.Size = new Size(292, 15);
            lblPageSubtitle.TabIndex = 2;
            lblPageSubtitle.Text = "Create, review, approve, and manage stock requisitions.";

            // 
            // lblUser
            // 
            lblUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUser.AutoSize = true;
            lblUser.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblUser.ForeColor = Color.FromArgb(75, 85, 99);
            lblUser.Location = new Point(760, 29);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(76, 15);
            lblUser.TabIndex = 3;
            lblUser.Text = "Logged in as:";
            lblUser.TextAlign = ContentAlignment.MiddleRight;

            // 
            // btnNew
            // 
            btnNew.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnNew.BackColor = Color.White;
            btnNew.Cursor = Cursors.Hand;
            btnNew.FlatAppearance.BorderColor = Color.FromArgb(17, 24, 39);
            btnNew.FlatAppearance.BorderSize = 2;
            btnNew.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnNew.FlatStyle = FlatStyle.Flat;
            btnNew.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNew.ForeColor = Color.FromArgb(17, 24, 39);
            btnNew.Location = new Point(984, 19);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(112, 38);
            btnNew.TabIndex = 4;
            btnNew.Text = "+ New";
            btnNew.UseVisualStyleBackColor = false;
            btnNew.Click += btnNew_Click;

            // 
            // pnlMainContainer
            // 
            pnlMainContainer.BackColor = Color.FromArgb(243, 244, 246);
            pnlMainContainer.Controls.Add(pnlCard);
            pnlMainContainer.Dock = DockStyle.Fill;
            pnlMainContainer.Location = new Point(0, 76);
            pnlMainContainer.Name = "pnlMainContainer";
            pnlMainContainer.Padding = new Padding(24, 20, 24, 24);
            pnlMainContainer.Size = new Size(1120, 544);
            pnlMainContainer.TabIndex = 1;

            // 
            // pnlCard
            // 
            pnlCard.BackColor = Color.White;
            pnlCard.BorderStyle = BorderStyle.FixedSingle;
            pnlCard.Controls.Add(pnlGridWrapper);
            pnlCard.Controls.Add(pnlToolbarDivider);
            pnlCard.Controls.Add(pnlToolbar);
            pnlCard.Dock = DockStyle.Fill;
            pnlCard.Location = new Point(24, 20);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(1072, 500);
            pnlCard.TabIndex = 0;

            // 
            // pnlToolbar
            // 
            pnlToolbar.BackColor = Color.White;
            pnlToolbar.Controls.Add(lblStatus);
            pnlToolbar.Controls.Add(cboStatus);
            pnlToolbar.Controls.Add(pnlActionButtons);
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Location = new Point(0, 0);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Size = new Size(1070, 58);
            pnlToolbar.TabIndex = 0;

            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStatus.ForeColor = Color.FromArgb(55, 65, 81);
            lblStatus.Location = new Point(20, 21);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(44, 15);
            lblStatus.TabIndex = 0;
            lblStatus.Text = "Status:";

            // 
            // cboStatus
            // 
            cboStatus.BackColor = Color.FromArgb(249, 250, 251);
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.FlatStyle = FlatStyle.Flat;
            cboStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            cboStatus.ForeColor = Color.FromArgb(17, 24, 39);
            cboStatus.Location = new Point(72, 17);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(170, 24);
            cboStatus.TabIndex = 1;
            cboStatus.SelectedIndexChanged += cboStatus_SelectedIndexChanged;

            // 
            // pnlActionButtons
            // 
            pnlActionButtons.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlActionButtons.AutoSize = true;
            pnlActionButtons.Controls.Add(btnEdit);
            pnlActionButtons.Controls.Add(btnApprove);
            pnlActionButtons.Controls.Add(btnReturn);
            pnlActionButtons.Controls.Add(btnCancel);
            pnlActionButtons.Controls.Add(btnRefresh);
            pnlActionButtons.Location = new Point(556, 12);
            pnlActionButtons.Name = "pnlActionButtons";
            pnlActionButtons.Size = new Size(498, 34);
            pnlActionButtons.TabIndex = 2;
            pnlActionButtons.WrapContents = false;

            // 
            // btnEdit
            // 
            btnEdit.BackColor = Color.White;
            btnEdit.Cursor = Cursors.Hand;
            btnEdit.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnEdit.FlatAppearance.BorderSize = 1;
            btnEdit.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnEdit.ForeColor = Color.FromArgb(17, 24, 39);
            btnEdit.Margin = new Padding(0, 0, 8, 0);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(78, 34);
            btnEdit.TabIndex = 0;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;

            // 
            // btnApprove
            // 
            btnApprove.BackColor = Color.White;
            btnApprove.Cursor = Cursors.Hand;
            btnApprove.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnApprove.FlatAppearance.BorderSize = 1;
            btnApprove.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnApprove.FlatStyle = FlatStyle.Flat;
            btnApprove.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnApprove.ForeColor = Color.FromArgb(17, 24, 39);
            btnApprove.Margin = new Padding(0, 0, 8, 0);
            btnApprove.Name = "btnApprove";
            btnApprove.Size = new Size(88, 34);
            btnApprove.TabIndex = 1;
            btnApprove.Text = "Approve";
            btnApprove.UseVisualStyleBackColor = false;
            btnApprove.Click += btnApprove_Click;

            // 
            // btnReturn
            // 
            btnReturn.BackColor = Color.White;
            btnReturn.Cursor = Cursors.Hand;
            btnReturn.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnReturn.FlatAppearance.BorderSize = 1;
            btnReturn.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnReturn.FlatStyle = FlatStyle.Flat;
            btnReturn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnReturn.ForeColor = Color.FromArgb(17, 24, 39);
            btnReturn.Margin = new Padding(0, 0, 8, 0);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(82, 34);
            btnReturn.TabIndex = 2;
            btnReturn.Text = "Return";
            btnReturn.UseVisualStyleBackColor = false;
            btnReturn.Click += btnReturn_Click;

            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.White;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnCancel.FlatAppearance.BorderSize = 1;
            btnCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(17, 24, 39);
            btnCancel.Margin = new Padding(0, 0, 8, 0);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(124, 34);
            btnCancel.TabIndex = 3;
            btnCancel.Text = "Cancel request";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;

            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.White;
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnRefresh.FlatAppearance.BorderSize = 1;
            btnRefresh.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.FromArgb(17, 24, 39);
            btnRefresh.Margin = new Padding(0);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(86, 34);
            btnRefresh.TabIndex = 4;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;

            // 
            // pnlToolbarDivider
            // 
            pnlToolbarDivider.BackColor = Color.FromArgb(229, 231, 235);
            pnlToolbarDivider.Dock = DockStyle.Top;
            pnlToolbarDivider.Location = new Point(0, 58);
            pnlToolbarDivider.Name = "pnlToolbarDivider";
            pnlToolbarDivider.Size = new Size(1070, 1);
            pnlToolbarDivider.TabIndex = 1;

            // 
            // pnlGridWrapper
            // 
            pnlGridWrapper.BackColor = Color.White;
            pnlGridWrapper.Controls.Add(dgvRequisitions);
            pnlGridWrapper.Dock = DockStyle.Fill;
            pnlGridWrapper.Location = new Point(0, 59);
            pnlGridWrapper.Name = "pnlGridWrapper";
            pnlGridWrapper.Padding = new Padding(16, 12, 16, 16);
            pnlGridWrapper.Size = new Size(1070, 439);
            pnlGridWrapper.TabIndex = 2;

            // 
            // dgvRequisitions
            // 
            dgvRequisitions.AllowUserToAddRows = false;
            dgvRequisitions.AllowUserToDeleteRows = false;
            dgvRequisitions.AllowUserToResizeRows = false;
            dgvRequisitions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRequisitions.BackgroundColor = Color.White;
            dgvRequisitions.BorderStyle = BorderStyle.None;
            dgvRequisitions.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvRequisitions.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = Color.FromArgb(249, 250, 251);
            headerStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            headerStyle.ForeColor = Color.FromArgb(107, 114, 128);
            headerStyle.Padding = new Padding(10, 0, 10, 0);
            headerStyle.SelectionBackColor = Color.FromArgb(249, 250, 251);
            headerStyle.SelectionForeColor = Color.FromArgb(107, 114, 128);
            headerStyle.WrapMode = DataGridViewTriState.True;
            dgvRequisitions.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvRequisitions.ColumnHeadersHeight = 40;
            dgvRequisitions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            defaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            defaultCellStyle.BackColor = Color.White;
            defaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            defaultCellStyle.ForeColor = Color.FromArgb(17, 24, 39);
            defaultCellStyle.Padding = new Padding(10, 0, 10, 0);
            defaultCellStyle.SelectionBackColor = Color.FromArgb(17, 24, 39);
            defaultCellStyle.SelectionForeColor = Color.White;
            defaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvRequisitions.DefaultCellStyle = defaultCellStyle;
            alternatingCellStyle.BackColor = Color.FromArgb(252, 252, 253);
            dgvRequisitions.AlternatingRowsDefaultCellStyle = alternatingCellStyle;
            dgvRequisitions.Dock = DockStyle.Fill;
            dgvRequisitions.EnableHeadersVisualStyles = false;
            dgvRequisitions.GridColor = Color.FromArgb(243, 244, 246);
            dgvRequisitions.Location = new Point(16, 12);
            dgvRequisitions.MultiSelect = false;
            dgvRequisitions.Name = "dgvRequisitions";
            dgvRequisitions.ReadOnly = true;
            dgvRequisitions.RowHeadersVisible = false;
            dgvRequisitions.RowTemplate.Height = 38;
            dgvRequisitions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRequisitions.Size = new Size(1038, 411);
            dgvRequisitions.TabIndex = 0;

            // 
            // RequisitionListForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            ClientSize = new Size(1120, 620);
            Controls.Add(pnlMainContainer);
            Controls.Add(pnlPageHeader);
            MinimumSize = new Size(960, 500);
            Name = "RequisitionListForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sandria's Commissary — Requisitions";
            pnlPageHeader.ResumeLayout(false);
            pnlPageHeader.PerformLayout();
            pnlBrandBadge.ResumeLayout(false);
            pnlMainContainer.ResumeLayout(false);
            pnlCard.ResumeLayout(false);
            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            pnlActionButtons.ResumeLayout(false);
            pnlGridWrapper.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRequisitions).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlPageHeader;
        private Panel pnlBrandBadge;
        private Label lblBrandInitials;
        private Label lblPageTitle;
        private Label lblPageSubtitle;
        private Label lblUser;
        private Button btnNew;

        private Panel pnlMainContainer;
        private Panel pnlCard;
        private Panel pnlToolbar;
        private Label lblStatus;
        private ComboBox cboStatus;
        private FlowLayoutPanel pnlActionButtons;
        private Button btnEdit;
        private Button btnApprove;
        private Button btnReturn;
        private Button btnCancel;
        private Button btnRefresh;
        private Panel pnlToolbarDivider;
        private Panel pnlGridWrapper;
        private DataGridView dgvRequisitions;
    }
}