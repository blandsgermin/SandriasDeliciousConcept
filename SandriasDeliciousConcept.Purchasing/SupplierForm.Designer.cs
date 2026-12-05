using System.Drawing;
using System.Windows.Forms;

namespace SandriasDeliciousConcept.Purchasing
{
    partial class SupplierForm
    {
        private System.ComponentModel.IContainer components = null;

        private FlowLayoutPanel pnlTop;
        private Label label1;
        private TextBox txtSearch;
        private ComboBox cmbSearchFilter;
        private Button btnSearch;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnView;
        private Button btnSave;
        private Button btnStatus;
        private Button btnRefresh;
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
            pnlTop = new FlowLayoutPanel();
            label1 = new Label();
            txtSearch = new TextBox();
            cmbSearchFilter = new ComboBox();
            btnSearch = new Button();
            btnAdd = new Button();
            btnEdit = new Button();
            btnView = new Button();
            btnSave = new Button();
            btnStatus = new Button();
            btnRefresh = new Button();
            pnlDetailsContainer = new Panel();
            grpSupplierDetails = new GroupBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            txtAddress = new TextBox();
            txtEmail = new TextBox();
            txtContactNumber = new TextBox();
            txtContactPerson = new TextBox();
            txtSupplierName = new TextBox();
            dgvSuppliers = new DataGridView();

            pnlTop.SuspendLayout();
            pnlDetailsContainer.SuspendLayout();
            grpSupplierDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSuppliers).BeginInit();
            SuspendLayout();

            // 
            // pnlTop
            // 
            pnlTop.AutoSize = true;
            pnlTop.Controls.Add(label1);
            pnlTop.Controls.Add(txtSearch);
            pnlTop.Controls.Add(cmbSearchFilter);
            pnlTop.Controls.Add(btnSearch);
            pnlTop.Controls.Add(btnAdd);
            pnlTop.Controls.Add(btnEdit);
            pnlTop.Controls.Add(btnView);
            pnlTop.Controls.Add(btnSave);
            pnlTop.Controls.Add(btnStatus);
            pnlTop.Controls.Add(btnRefresh);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Padding = new Padding(8);
            pnlTop.Size = new Size(1050, 46);
            pnlTop.TabIndex = 0;

            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Margin = new Padding(0, 7, 4, 0);
            label1.Name = "label1";
            label1.TabIndex = 0;
            label1.Text = "Search:";

            // 
            // txtSearch
            // 
            txtSearch.Margin = new Padding(3, 4, 4, 3);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search suppliers...";
            txtSearch.Size = new Size(190, 23);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;

            // 
            // cmbSearchFilter
            // 
            cmbSearchFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSearchFilter.FormattingEnabled = true;
            cmbSearchFilter.Margin = new Padding(3, 4, 6, 3);
            cmbSearchFilter.Name = "cmbSearchFilter";
            cmbSearchFilter.Size = new Size(135, 23);
            cmbSearchFilter.TabIndex = 2;
            cmbSearchFilter.SelectedIndexChanged += cmbSearchFilter_SelectedIndexChanged;

            // 
            // btnSearch
            // 
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 27);
            btnSearch.TabIndex = 3;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;

            // 
            // btnAdd
            // 
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(70, 27);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "New";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;

            // 
            // btnEdit
            // 
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(70, 27);
            btnEdit.TabIndex = 5;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;

            // 
            // btnView
            // 
            btnView.Name = "btnView";
            btnView.Size = new Size(70, 27);
            btnView.TabIndex = 6;
            btnView.Text = "View";
            btnView.UseVisualStyleBackColor = true;
            btnView.Click += btnView_Click;

            // 
            // btnSave
            // 
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(70, 27);
            btnSave.TabIndex = 7;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;

            // 
            // btnStatus
            // 
            btnStatus.Name = "btnStatus";
            btnStatus.Size = new Size(85, 27);
            btnStatus.TabIndex = 8;
            btnStatus.Text = "Set Status";
            btnStatus.UseVisualStyleBackColor = true;
            btnStatus.Click += btnStatus_Click;

            // 
            // btnRefresh
            // 
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(75, 27);
            btnRefresh.TabIndex = 9;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;

            // 
            // pnlDetailsContainer
            // 
            pnlDetailsContainer.Controls.Add(grpSupplierDetails);
            pnlDetailsContainer.Dock = DockStyle.Top;
            pnlDetailsContainer.Location = new Point(0, 46);
            pnlDetailsContainer.Name = "pnlDetailsContainer";
            pnlDetailsContainer.Padding = new Padding(8, 2, 8, 8);
            pnlDetailsContainer.Size = new Size(1050, 128);
            pnlDetailsContainer.TabIndex = 1;

            // 
            // grpSupplierDetails
            // 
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
            grpSupplierDetails.Location = new Point(8, 2);
            grpSupplierDetails.Name = "grpSupplierDetails";
            grpSupplierDetails.Size = new Size(1034, 118);
            grpSupplierDetails.TabIndex = 0;
            grpSupplierDetails.TabStop = false;
            grpSupplierDetails.Text = "Supplier Information";

            // Row 1: Supplier Name, Contact Person, Contact Number
            label2.AutoSize = true;
            label2.Location = new Point(12, 28);
            label2.Name = "label2";
            label2.Text = "Supplier Name:";

            txtSupplierName.Location = new Point(112, 24);
            txtSupplierName.Name = "txtSupplierName";
            txtSupplierName.Size = new Size(210, 23);
            txtSupplierName.TabIndex = 0;

            label3.AutoSize = true;
            label3.Location = new Point(340, 28);
            label3.Name = "label3";
            label3.Text = "Contact Person:";

            txtContactPerson.Location = new Point(445, 24);
            txtContactPerson.Name = "txtContactPerson";
            txtContactPerson.Size = new Size(210, 23);
            txtContactPerson.TabIndex = 1;

            label4.AutoSize = true;
            label4.Location = new Point(675, 28);
            label4.Name = "label4";
            label4.Text = "Contact No.:";

            txtContactNumber.Location = new Point(760, 24);
            txtContactNumber.Name = "txtContactNumber";
            txtContactNumber.Size = new Size(210, 23);
            txtContactNumber.TabIndex = 2;

            // Row 2: Email & Address
            label5.AutoSize = true;
            label5.Location = new Point(12, 68);
            label5.Name = "label5";
            label5.Text = "Email:";

            txtEmail.Location = new Point(112, 64);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(210, 23);
            txtEmail.TabIndex = 3;

            label6.AutoSize = true;
            label6.Location = new Point(340, 68);
            label6.Name = "label6";
            label6.Text = "Address:";

            txtAddress.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtAddress.Location = new Point(445, 64);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(525, 23);
            txtAddress.TabIndex = 4;

            // 
            // dgvSuppliers
            // 
            dgvSuppliers.AllowUserToAddRows = false;
            dgvSuppliers.AllowUserToDeleteRows = false;
            dgvSuppliers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSuppliers.Dock = DockStyle.Fill;
            dgvSuppliers.Location = new Point(0, 174);
            dgvSuppliers.MultiSelect = false;
            dgvSuppliers.Name = "dgvSuppliers";
            dgvSuppliers.ReadOnly = true;
            dgvSuppliers.RowHeadersVisible = false;
            dgvSuppliers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSuppliers.Size = new Size(1050, 426);
            dgvSuppliers.TabIndex = 2;
            dgvSuppliers.CellContentClick += dgvSuppliers_CellContentClick;

            // 
            // SupplierForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1050, 600);
            Controls.Add(dgvSuppliers);
            Controls.Add(pnlDetailsContainer);
            Controls.Add(pnlTop);
            MinimumSize = new Size(920, 480);
            Name = "SupplierForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Suppliers";

            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlDetailsContainer.ResumeLayout(false);
            grpSupplierDetails.ResumeLayout(false);
            grpSupplierDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSuppliers).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}