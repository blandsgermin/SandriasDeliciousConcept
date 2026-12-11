#nullable disable
using System.Drawing;
using System.Windows.Forms;

namespace SandriasDeliciousConcept.Purchasing
{
    partial class SupplierForm
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlPageHeader;
        private Panel pnlBrandBadge;
        private Label lblBrandInitials;
        private Label lblPageTitle;
        private Label lblPageSubtitle;
        private Button btnAdd;
        private Button btnSave;

        private Panel pnlMainCanvas;
        private Panel pnlDetailsContainer;
        private GroupBox grpSupplierDetails;
        private Label label2;
        private TextBox txtSupplierName;
        private Label label3;
        private TextBox txtContactPerson;
        private Label label4;
        private TextBox txtContactNumber;
        private Label label5;
        private TextBox txtEmail;
        private Label label6;
        private TextBox txtAddress;

        private Panel pnlTableCard;
        private Panel pnlToolbar;
        private Label label1;
        private TextBox txtSearch;
        private ComboBox cmbSearchFilter;
        private Button btnSearch;
        private FlowLayoutPanel pnlRowActions;
        private Button btnEdit;
        private Button btnView;
        private Button btnStatus;
        private Button btnRefresh;
        private Panel pnlToolbarDivider;
        private Panel pnlGridWrapper;
        private DataGridView dgvSuppliers;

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
            btnAdd = new Button();
            btnSave = new Button();

            pnlMainCanvas = new Panel();
            pnlDetailsContainer = new Panel();
            grpSupplierDetails = new GroupBox();
            label2 = new Label();
            txtSupplierName = new TextBox();
            label3 = new Label();
            txtContactPerson = new TextBox();
            label4 = new Label();
            txtContactNumber = new TextBox();
            label5 = new Label();
            txtEmail = new TextBox();
            label6 = new Label();
            txtAddress = new TextBox();

            pnlTableCard = new Panel();
            pnlToolbar = new Panel();
            label1 = new Label();
            txtSearch = new TextBox();
            cmbSearchFilter = new ComboBox();
            btnSearch = new Button();
            pnlRowActions = new FlowLayoutPanel();
            btnEdit = new Button();
            btnView = new Button();
            btnStatus = new Button();
            btnRefresh = new Button();
            pnlToolbarDivider = new Panel();
            pnlGridWrapper = new Panel();
            dgvSuppliers = new DataGridView();

            pnlPageHeader.SuspendLayout();
            pnlBrandBadge.SuspendLayout();
            pnlMainCanvas.SuspendLayout();
            pnlDetailsContainer.SuspendLayout();
            grpSupplierDetails.SuspendLayout();
            pnlTableCard.SuspendLayout();
            pnlToolbar.SuspendLayout();
            pnlRowActions.SuspendLayout();
            pnlGridWrapper.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSuppliers).BeginInit();
            SuspendLayout();

            // 
            // pnlPageHeader
            // 
            pnlPageHeader.BackColor = Color.White;
            pnlPageHeader.Controls.Add(pnlBrandBadge);
            pnlPageHeader.Controls.Add(lblPageTitle);
            pnlPageHeader.Controls.Add(lblPageSubtitle);
            pnlPageHeader.Controls.Add(btnSave);
            pnlPageHeader.Controls.Add(btnAdd);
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
            lblPageTitle.Size = new Size(99, 28);
            lblPageTitle.TabIndex = 1;
            lblPageTitle.Text = "Suppliers";

            // 
            // lblPageSubtitle
            // 
            lblPageSubtitle.AutoSize = true;
            lblPageSubtitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblPageSubtitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblPageSubtitle.Location = new Point(77, 43);
            lblPageSubtitle.Name = "lblPageSubtitle";
            lblPageSubtitle.Size = new Size(277, 15);
            lblPageSubtitle.TabIndex = 2;
            lblPageSubtitle.Text = "Manage vendor profiles, contacts, and active status.";

            // 
            // btnAdd (+ New)
            // 
            btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAdd.BackColor = Color.White;
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderColor = Color.FromArgb(17, 24, 39);
            btnAdd.FlatAppearance.BorderSize = 2;
            btnAdd.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnAdd.ForeColor = Color.FromArgb(17, 24, 39);
            btnAdd.Location = new Point(888, 19);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(96, 38);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "+ New";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;

            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSave.BackColor = Color.White;
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnSave.FlatAppearance.BorderSize = 1;
            btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSave.ForeColor = Color.FromArgb(17, 24, 39);
            btnSave.Location = new Point(994, 19);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(102, 38);
            btnSave.TabIndex = 7;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;

            // 
            // pnlMainCanvas
            // 
            pnlMainCanvas.BackColor = Color.FromArgb(243, 244, 246);
            pnlMainCanvas.Controls.Add(pnlTableCard);
            pnlMainCanvas.Controls.Add(pnlDetailsContainer);
            pnlMainCanvas.Dock = DockStyle.Fill;
            pnlMainCanvas.Location = new Point(0, 76);
            pnlMainCanvas.Name = "pnlMainCanvas";
            pnlMainCanvas.Padding = new Padding(24, 18, 24, 24);
            pnlMainCanvas.Size = new Size(1120, 584);
            pnlMainCanvas.TabIndex = 1;

            // 
            // pnlDetailsContainer
            // 
            pnlDetailsContainer.BackColor = Color.FromArgb(243, 244, 246);
            pnlDetailsContainer.Controls.Add(grpSupplierDetails);
            pnlDetailsContainer.Dock = DockStyle.Top;
            pnlDetailsContainer.Location = new Point(24, 18);
            pnlDetailsContainer.Name = "pnlDetailsContainer";
            pnlDetailsContainer.Padding = new Padding(0, 0, 0, 16);
            pnlDetailsContainer.Size = new Size(1072, 164);
            pnlDetailsContainer.TabIndex = 0;

            // 
            // grpSupplierDetails
            // 
            grpSupplierDetails.BackColor = Color.White;
            grpSupplierDetails.Controls.Add(label2);
            grpSupplierDetails.Controls.Add(txtSupplierName);
            grpSupplierDetails.Controls.Add(label3);
            grpSupplierDetails.Controls.Add(txtContactPerson);
            grpSupplierDetails.Controls.Add(label4);
            grpSupplierDetails.Controls.Add(txtContactNumber);
            grpSupplierDetails.Controls.Add(label5);
            grpSupplierDetails.Controls.Add(txtEmail);
            grpSupplierDetails.Controls.Add(label6);
            grpSupplierDetails.Controls.Add(txtAddress);
            grpSupplierDetails.Dock = DockStyle.Fill;
            grpSupplierDetails.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpSupplierDetails.ForeColor = Color.FromArgb(17, 24, 39);
            grpSupplierDetails.Location = new Point(0, 0);
            grpSupplierDetails.Name = "grpSupplierDetails";
            grpSupplierDetails.Size = new Size(1072, 148);
            grpSupplierDetails.TabIndex = 0;
            grpSupplierDetails.TabStop = false;
            grpSupplierDetails.Text = "SUPPLIER INFORMATION";

            // 
            // label2 (Supplier Name)
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(55, 65, 81);
            label2.Location = new Point(20, 28);
            label2.Name = "label2";
            label2.Size = new Size(92, 15);
            label2.TabIndex = 0;
            label2.Text = "Supplier Name:";

            // 
            // txtSupplierName
            // 
            txtSupplierName.BackColor = Color.FromArgb(249, 250, 251);
            txtSupplierName.BorderStyle = BorderStyle.FixedSingle;
            txtSupplierName.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            txtSupplierName.ForeColor = Color.FromArgb(17, 24, 39);
            txtSupplierName.Location = new Point(20, 47);
            txtSupplierName.Name = "txtSupplierName";
            txtSupplierName.Size = new Size(330, 24);
            txtSupplierName.TabIndex = 0;

            // 
            // label3 (Contact Person)
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(55, 65, 81);
            label3.Location = new Point(370, 28);
            label3.Name = "label3";
            label3.Size = new Size(95, 15);
            label3.TabIndex = 1;
            label3.Text = "Contact Person:";

            // 
            // txtContactPerson
            // 
            txtContactPerson.BackColor = Color.FromArgb(249, 250, 251);
            txtContactPerson.BorderStyle = BorderStyle.FixedSingle;
            txtContactPerson.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            txtContactPerson.ForeColor = Color.FromArgb(17, 24, 39);
            txtContactPerson.Location = new Point(370, 47);
            txtContactPerson.Name = "txtContactPerson";
            txtContactPerson.Size = new Size(330, 24);
            txtContactPerson.TabIndex = 1;

            // 
            // label4 (Contact No.)
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(55, 65, 81);
            label4.Location = new Point(720, 28);
            label4.Name = "label4";
            label4.Size = new Size(74, 15);
            label4.TabIndex = 2;
            label4.Text = "Contact No.:";

            // 
            // txtContactNumber
            // 
            txtContactNumber.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtContactNumber.BackColor = Color.FromArgb(249, 250, 251);
            txtContactNumber.BorderStyle = BorderStyle.FixedSingle;
            txtContactNumber.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            txtContactNumber.ForeColor = Color.FromArgb(17, 24, 39);
            txtContactNumber.Location = new Point(720, 47);
            txtContactNumber.Name = "txtContactNumber";
            txtContactNumber.Size = new Size(332, 24);
            txtContactNumber.TabIndex = 2;

            // 
            // label5 (Email)
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(55, 65, 81);
            label5.Location = new Point(20, 84);
            label5.Name = "label5";
            label5.Size = new Size(40, 15);
            label5.TabIndex = 3;
            label5.Text = "Email:";

            // 
            // txtEmail
            // 
            txtEmail.BackColor = Color.FromArgb(249, 250, 251);
            txtEmail.BorderStyle = BorderStyle.FixedSingle;
            txtEmail.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            txtEmail.ForeColor = Color.FromArgb(17, 24, 39);
            txtEmail.Location = new Point(20, 103);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(330, 24);
            txtEmail.TabIndex = 3;

            // 
            // label6 (Address)
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            label6.ForeColor = Color.FromArgb(55, 65, 81);
            label6.Location = new Point(370, 84);
            label6.Name = "label6";
            label6.Size = new Size(54, 15);
            label6.TabIndex = 4;
            label6.Text = "Address:";

            // 
            // txtAddress
            // 
            txtAddress.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtAddress.BackColor = Color.FromArgb(249, 250, 251);
            txtAddress.BorderStyle = BorderStyle.FixedSingle;
            txtAddress.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            txtAddress.ForeColor = Color.FromArgb(17, 24, 39);
            txtAddress.Location = new Point(370, 103);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(682, 24);
            txtAddress.TabIndex = 4;

            // 
            // pnlTableCard
            // 
            pnlTableCard.BackColor = Color.White;
            pnlTableCard.BorderStyle = BorderStyle.FixedSingle;
            pnlTableCard.Controls.Add(pnlGridWrapper);
            pnlTableCard.Controls.Add(pnlToolbarDivider);
            pnlTableCard.Controls.Add(pnlToolbar);
            pnlTableCard.Dock = DockStyle.Fill;
            pnlTableCard.Location = new Point(24, 182);
            pnlTableCard.Name = "pnlTableCard";
            pnlTableCard.Size = new Size(1072, 378);
            pnlTableCard.TabIndex = 1;

            // 
            // pnlToolbar
            // 
            pnlToolbar.BackColor = Color.White;
            pnlToolbar.Controls.Add(label1);
            pnlToolbar.Controls.Add(txtSearch);
            pnlToolbar.Controls.Add(cmbSearchFilter);
            pnlToolbar.Controls.Add(btnSearch);
            pnlToolbar.Controls.Add(pnlRowActions);
            pnlToolbar.Dock = DockStyle.Top;
            pnlToolbar.Location = new Point(0, 0);
            pnlToolbar.Name = "pnlToolbar";
            pnlToolbar.Size = new Size(1070, 58);
            pnlToolbar.TabIndex = 0;

            // 
            // label1 (Search:)
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(55, 65, 81);
            label1.Location = new Point(20, 21);
            label1.Name = "label1";
            label1.Size = new Size(47, 15);
            label1.TabIndex = 0;
            label1.Text = "Search:";

            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.FromArgb(249, 250, 251);
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            txtSearch.ForeColor = Color.FromArgb(17, 24, 39);
            txtSearch.Location = new Point(74, 17);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search suppliers...";
            txtSearch.Size = new Size(210, 24);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;

            // 
            // cmbSearchFilter
            // 
            cmbSearchFilter.BackColor = Color.FromArgb(249, 250, 251);
            cmbSearchFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSearchFilter.FlatStyle = FlatStyle.Flat;
            cmbSearchFilter.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            cmbSearchFilter.FormattingEnabled = true;
            cmbSearchFilter.Location = new Point(292, 17);
            cmbSearchFilter.Name = "cmbSearchFilter";
            cmbSearchFilter.Size = new Size(140, 24);
            cmbSearchFilter.TabIndex = 2;
            cmbSearchFilter.SelectedIndexChanged += cmbSearchFilter_SelectedIndexChanged;

            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.White;
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnSearch.FlatAppearance.BorderSize = 1;
            btnSearch.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnSearch.ForeColor = Color.FromArgb(17, 24, 39);
            btnSearch.Location = new Point(440, 13);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(80, 32);
            btnSearch.TabIndex = 3;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;

            // 
            // pnlRowActions
            // 
            pnlRowActions.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlRowActions.AutoSize = true;
            pnlRowActions.Controls.Add(btnEdit);
            pnlRowActions.Controls.Add(btnView);
            pnlRowActions.Controls.Add(btnStatus);
            pnlRowActions.Controls.Add(btnRefresh);
            pnlRowActions.Location = new Point(682, 12);
            pnlRowActions.Name = "pnlRowActions";
            pnlRowActions.Size = new Size(372, 34);
            pnlRowActions.TabIndex = 4;
            pnlRowActions.WrapContents = false;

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
            btnEdit.Size = new Size(76, 34);
            btnEdit.TabIndex = 5;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;

            // 
            // btnView
            // 
            btnView.BackColor = Color.White;
            btnView.Cursor = Cursors.Hand;
            btnView.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnView.FlatAppearance.BorderSize = 1;
            btnView.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnView.FlatStyle = FlatStyle.Flat;
            btnView.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnView.ForeColor = Color.FromArgb(17, 24, 39);
            btnView.Margin = new Padding(0, 0, 8, 0);
            btnView.Name = "btnView";
            btnView.Size = new Size(76, 34);
            btnView.TabIndex = 6;
            btnView.Text = "View";
            btnView.UseVisualStyleBackColor = false;
            btnView.Click += btnView_Click;

            // 
            // btnStatus
            // 
            btnStatus.BackColor = Color.White;
            btnStatus.Cursor = Cursors.Hand;
            btnStatus.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnStatus.FlatAppearance.BorderSize = 1;
            btnStatus.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnStatus.FlatStyle = FlatStyle.Flat;
            btnStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnStatus.ForeColor = Color.FromArgb(17, 24, 39);
            btnStatus.Margin = new Padding(0, 0, 8, 0);
            btnStatus.Name = "btnStatus";
            btnStatus.Size = new Size(104, 34);
            btnStatus.TabIndex = 8;
            btnStatus.Text = "Set Status";
            btnStatus.UseVisualStyleBackColor = false;
            btnStatus.Click += btnStatus_Click;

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
            btnRefresh.Size = new Size(88, 34);
            btnRefresh.TabIndex = 9;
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
            pnlGridWrapper.Controls.Add(dgvSuppliers);
            pnlGridWrapper.Dock = DockStyle.Fill;
            pnlGridWrapper.Location = new Point(0, 59);
            pnlGridWrapper.Name = "pnlGridWrapper";
            pnlGridWrapper.Padding = new Padding(16, 12, 16, 16);
            pnlGridWrapper.Size = new Size(1070, 317);
            pnlGridWrapper.TabIndex = 2;

            // 
            // dgvSuppliers
            // 
            dgvSuppliers.AllowUserToAddRows = false;
            dgvSuppliers.AllowUserToDeleteRows = false;
            dgvSuppliers.AllowUserToResizeRows = false;
            dgvSuppliers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSuppliers.BackgroundColor = Color.White;
            dgvSuppliers.BorderStyle = BorderStyle.None;
            dgvSuppliers.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvSuppliers.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = Color.FromArgb(249, 250, 251);
            headerStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            headerStyle.ForeColor = Color.FromArgb(107, 114, 128);
            headerStyle.Padding = new Padding(10, 0, 10, 0);
            headerStyle.SelectionBackColor = Color.FromArgb(249, 250, 251);
            headerStyle.SelectionForeColor = Color.FromArgb(107, 114, 128);
            headerStyle.WrapMode = DataGridViewTriState.True;
            dgvSuppliers.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvSuppliers.ColumnHeadersHeight = 40;
            dgvSuppliers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            defaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            defaultCellStyle.BackColor = Color.White;
            defaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            defaultCellStyle.ForeColor = Color.FromArgb(17, 24, 39);
            defaultCellStyle.Padding = new Padding(10, 0, 10, 0);
            defaultCellStyle.SelectionBackColor = Color.FromArgb(17, 24, 39);
            defaultCellStyle.SelectionForeColor = Color.White;
            defaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvSuppliers.DefaultCellStyle = defaultCellStyle;
            alternatingCellStyle.BackColor = Color.FromArgb(252, 252, 253);
            dgvSuppliers.AlternatingRowsDefaultCellStyle = alternatingCellStyle;
            dgvSuppliers.Dock = DockStyle.Fill;
            dgvSuppliers.EnableHeadersVisualStyles = false;
            dgvSuppliers.GridColor = Color.FromArgb(243, 244, 246);
            dgvSuppliers.Location = new Point(16, 12);
            dgvSuppliers.MultiSelect = false;
            dgvSuppliers.Name = "dgvSuppliers";
            dgvSuppliers.ReadOnly = true;
            dgvSuppliers.RowHeadersVisible = false;
            dgvSuppliers.RowTemplate.Height = 38;
            dgvSuppliers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSuppliers.Size = new Size(1038, 289);
            dgvSuppliers.TabIndex = 2;
            dgvSuppliers.CellContentClick += dgvSuppliers_CellContentClick;

            // 
            // SupplierForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            ClientSize = new Size(1120, 660);
            Controls.Add(pnlMainCanvas);
            Controls.Add(pnlPageHeader);
            MinimumSize = new Size(960, 520);
            Name = "SupplierForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sandria's Commissary — Suppliers";

            pnlPageHeader.ResumeLayout(false);
            pnlPageHeader.PerformLayout();
            pnlBrandBadge.ResumeLayout(false);
            pnlMainCanvas.ResumeLayout(false);
            pnlDetailsContainer.ResumeLayout(false);
            grpSupplierDetails.ResumeLayout(false);
            grpSupplierDetails.PerformLayout();
            pnlTableCard.ResumeLayout(false);
            pnlToolbar.ResumeLayout(false);
            pnlToolbar.PerformLayout();
            pnlRowActions.ResumeLayout(false);
            pnlGridWrapper.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvSuppliers).EndInit();
            ResumeLayout(false);
        }

        #endregion
    }
}