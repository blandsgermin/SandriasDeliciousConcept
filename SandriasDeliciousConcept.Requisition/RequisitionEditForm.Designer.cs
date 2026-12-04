#nullable disable
namespace SandriasDeliciousConcept.Requisition
{
    partial class RequisitionEditForm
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
            lblOrderType = new Label();
            cboOrderType = new ComboBox();
            lblCustomer = new Label();
            txtCustomer = new TextBox();
            lblEventDate = new Label();
            dtpEventDate = new DateTimePicker();
            lblVenue = new Label();
            txtVenue = new TextBox();
            lblPax = new Label();
            nudPax = new NumericUpDown();
            lblPaxNote = new Label();
            lblPurpose = new Label();
            txtPurpose = new TextBox();
            lblRequired = new Label();
            dtpRequired = new DateTimePicker();
            lblDishes = new Label();
            lblPackageNote = new Label();
            cboDish = new ComboBox();
            btnAddDish = new Button();
            txtCustomDish = new TextBox();
            btnAddCustom = new Button();
            dgvDishes = new DataGridView();
            colDish = new DataGridViewTextBoxColumn();
            colCategory = new DataGridViewTextBoxColumn();
            colPacks = new DataGridViewTextBoxColumn();
            btnRemoveDish = new Button();
            lblItems = new Label();
            btnNewItem = new Button();
            dgvItems = new DataGridView();
            colItem = new DataGridViewComboBoxColumn();
            colUnit = new DataGridViewTextBoxColumn();
            colQuantity = new DataGridViewTextBoxColumn();
            colNotes = new DataGridViewTextBoxColumn();
            btnSave = new Button();
            btnCancel = new Button();
            btnRemoveItem = new Button();
            ((System.ComponentModel.ISupportInitialize)nudPax).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDishes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
            SuspendLayout();
            // 
            // lblOrderType
            // 
            lblOrderType.AutoSize = true;
            lblOrderType.Location = new Point(23, 31);
            lblOrderType.Name = "lblOrderType";
            lblOrderType.Size = new Size(80, 20);
            lblOrderType.TabIndex = 0;
            lblOrderType.Text = "Order type";
            // 
            // cboOrderType
            // 
            cboOrderType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboOrderType.Location = new Point(206, 27);
            cboOrderType.Margin = new Padding(3, 4, 3, 4);
            cboOrderType.Name = "cboOrderType";
            cboOrderType.Size = new Size(228, 28);
            cboOrderType.TabIndex = 1;
            cboOrderType.SelectedIndexChanged += cboOrderType_SelectedIndexChanged;
            // 
            // lblCustomer
            // 
            lblCustomer.AutoSize = true;
            lblCustomer.Location = new Point(23, 77);
            lblCustomer.Name = "lblCustomer";
            lblCustomer.Size = new Size(113, 20);
            lblCustomer.TabIndex = 2;
            lblCustomer.Text = "Customer name";
            // 
            // txtCustomer
            // 
            txtCustomer.Location = new Point(206, 73);
            txtCustomer.Margin = new Padding(3, 4, 3, 4);
            txtCustomer.Name = "txtCustomer";
            txtCustomer.Size = new Size(548, 27);
            txtCustomer.TabIndex = 3;
            // 
            // lblEventDate
            // 
            lblEventDate.AutoSize = true;
            lblEventDate.Location = new Point(23, 124);
            lblEventDate.Name = "lblEventDate";
            lblEventDate.Size = new Size(79, 20);
            lblEventDate.TabIndex = 4;
            lblEventDate.Text = "Event date";
            // 
            // dtpEventDate
            // 
            dtpEventDate.Format = DateTimePickerFormat.Short;
            dtpEventDate.Location = new Point(206, 120);
            dtpEventDate.Margin = new Padding(3, 4, 3, 4);
            dtpEventDate.Name = "dtpEventDate";
            dtpEventDate.Size = new Size(228, 27);
            dtpEventDate.TabIndex = 5;
            // 
            // lblVenue
            // 
            lblVenue.AutoSize = true;
            lblVenue.Location = new Point(23, 171);
            lblVenue.Name = "lblVenue";
            lblVenue.Size = new Size(49, 20);
            lblVenue.TabIndex = 6;
            lblVenue.Text = "Venue";
            // 
            // txtVenue
            // 
            txtVenue.Location = new Point(206, 167);
            txtVenue.Margin = new Padding(3, 4, 3, 4);
            txtVenue.Name = "txtVenue";
            txtVenue.Size = new Size(548, 27);
            txtVenue.TabIndex = 7;
            // 
            // lblPax
            // 
            lblPax.AutoSize = true;
            lblPax.Location = new Point(23, 217);
            lblPax.Name = "lblPax";
            lblPax.Size = new Size(109, 20);
            lblPax.TabIndex = 8;
            lblPax.Text = "Number of pax";
            // 
            // nudPax
            // 
            nudPax.Location = new Point(206, 213);
            nudPax.Margin = new Padding(3, 4, 3, 4);
            nudPax.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudPax.Name = "nudPax";
            nudPax.Size = new Size(137, 27);
            nudPax.TabIndex = 9;
            // 
            // lblPaxNote
            // 
            lblPaxNote.AutoSize = true;
            lblPaxNote.ForeColor = SystemColors.GrayText;
            lblPaxNote.Location = new Point(354, 217);
            lblPaxNote.Name = "lblPaxNote";
            lblPaxNote.Size = new Size(127, 20);
            lblPaxNote.TabIndex = 10;
            lblPaxNote.Text = "Number of guests";
            // 
            // lblPurpose
            // 
            lblPurpose.AutoSize = true;
            lblPurpose.Location = new Point(23, 264);
            lblPurpose.Name = "lblPurpose";
            lblPurpose.Size = new Size(62, 20);
            lblPurpose.TabIndex = 11;
            lblPurpose.Text = "Purpose";
            // 
            // txtPurpose
            // 
            txtPurpose.Location = new Point(206, 260);
            txtPurpose.Margin = new Padding(3, 4, 3, 4);
            txtPurpose.Name = "txtPurpose";
            txtPurpose.Size = new Size(548, 27);
            txtPurpose.TabIndex = 12;
            // 
            // lblRequired
            // 
            lblRequired.AutoSize = true;
            lblRequired.Location = new Point(23, 311);
            lblRequired.Name = "lblRequired";
            lblRequired.Size = new Size(103, 20);
            lblRequired.TabIndex = 13;
            lblRequired.Text = "Required date";
            // 
            // dtpRequired
            // 
            dtpRequired.Format = DateTimePickerFormat.Short;
            dtpRequired.Location = new Point(206, 307);
            dtpRequired.Margin = new Padding(3, 4, 3, 4);
            dtpRequired.Name = "dtpRequired";
            dtpRequired.Size = new Size(228, 27);
            dtpRequired.TabIndex = 14;
            // 
            // lblDishes
            // 
            lblDishes.AutoSize = true;
            lblDishes.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDishes.Location = new Point(23, 360);
            lblDishes.Name = "lblDishes";
            lblDishes.Size = new Size(92, 20);
            lblDishes.TabIndex = 15;
            lblDishes.Text = "Main dishes";
            // 
            // lblPackageNote
            // 
            lblPackageNote.ForeColor = SystemColors.GrayText;
            lblPackageNote.Location = new Point(23, 389);
            lblPackageNote.Name = "lblPackageNote";
            lblPackageNote.Size = new Size(754, 45);
            lblPackageNote.TabIndex = 16;
            // 
            // cboDish
            // 
            cboDish.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDish.Location = new Point(23, 444);
            cboDish.Margin = new Padding(3, 4, 3, 4);
            cboDish.Name = "cboDish";
            cboDish.Size = new Size(285, 28);
            cboDish.TabIndex = 17;
            // 
            // btnAddDish
            // 
            btnAddDish.Location = new Point(314, 441);
            btnAddDish.Margin = new Padding(3, 4, 3, 4);
            btnAddDish.Name = "btnAddDish";
            btnAddDish.Size = new Size(91, 36);
            btnAddDish.TabIndex = 18;
            btnAddDish.Text = "Add dish";
            btnAddDish.UseVisualStyleBackColor = true;
            btnAddDish.Click += btnAddDish_Click;
            // 
            // txtCustomDish
            // 
            txtCustomDish.Location = new Point(417, 444);
            txtCustomDish.Margin = new Padding(3, 4, 3, 4);
            txtCustomDish.Name = "txtCustomDish";
            txtCustomDish.PlaceholderText = "Custom dish name";
            txtCustomDish.Size = new Size(234, 27);
            txtCustomDish.TabIndex = 19;
            // 
            // btnAddCustom
            // 
            btnAddCustom.Location = new Point(657, 441);
            btnAddCustom.Margin = new Padding(3, 4, 3, 4);
            btnAddCustom.Name = "btnAddCustom";
            btnAddCustom.Size = new Size(120, 36);
            btnAddCustom.TabIndex = 20;
            btnAddCustom.Text = "Add custom";
            btnAddCustom.UseVisualStyleBackColor = true;
            btnAddCustom.Click += btnAddCustom_Click;
            // 
            // dgvDishes
            // 
            dgvDishes.AllowUserToAddRows = false;
            dgvDishes.AllowUserToDeleteRows = false;
            dgvDishes.ColumnHeadersHeight = 29;
            dgvDishes.Columns.AddRange(new DataGridViewColumn[] { colDish, colCategory, colPacks });
            dgvDishes.Location = new Point(23, 491);
            dgvDishes.Margin = new Padding(3, 4, 3, 4);
            dgvDishes.MultiSelect = false;
            dgvDishes.Name = "dgvDishes";
            dgvDishes.RowHeadersVisible = false;
            dgvDishes.RowHeadersWidth = 51;
            dgvDishes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDishes.Size = new Size(754, 160);
            dgvDishes.TabIndex = 21;
            dgvDishes.CellValueChanged += dgvDishes_CellValueChanged;
            // 
            // colDish
            // 
            colDish.HeaderText = "Dish";
            colDish.MinimumWidth = 6;
            colDish.Name = "colDish";
            colDish.ReadOnly = true;
            colDish.Width = 300;
            // 
            // colCategory
            // 
            colCategory.HeaderText = "Category";
            colCategory.MinimumWidth = 6;
            colCategory.Name = "colCategory";
            colCategory.ReadOnly = true;
            colCategory.Width = 180;
            // 
            // colPacks
            // 
            colPacks.HeaderText = "Boxes";
            colPacks.MinimumWidth = 6;
            colPacks.Name = "colPacks";
            colPacks.Width = 120;
            // 
            // btnRemoveDish
            // 
            btnRemoveDish.Location = new Point(23, 657);
            btnRemoveDish.Margin = new Padding(3, 4, 3, 4);
            btnRemoveDish.Name = "btnRemoveDish";
            btnRemoveDish.Size = new Size(183, 36);
            btnRemoveDish.TabIndex = 22;
            btnRemoveDish.Text = "Remove selected dish";
            btnRemoveDish.UseVisualStyleBackColor = true;
            btnRemoveDish.Click += btnRemoveDish_Click;
            // 
            // lblItems
            // 
            lblItems.AutoSize = true;
            lblItems.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblItems.Location = new Point(23, 713);
            lblItems.Name = "lblItems";
            lblItems.Size = new Size(235, 20);
            lblItems.TabIndex = 23;
            lblItems.Text = "Ingredients and supplies needed";
            // 
            // btnNewItem
            // 
            btnNewItem.Location = new Point(617, 705);
            btnNewItem.Margin = new Padding(3, 4, 3, 4);
            btnNewItem.Name = "btnNewItem";
            btnNewItem.Size = new Size(160, 36);
            btnNewItem.TabIndex = 24;
            btnNewItem.Text = "+ New item";
            btnNewItem.UseVisualStyleBackColor = true;
            btnNewItem.Click += btnNewItem_Click;
            // 
            // dgvItems
            // 
            dgvItems.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvItems.ColumnHeadersHeight = 29;
            dgvItems.Columns.AddRange(new DataGridViewColumn[] { colItem, colUnit, colQuantity, colNotes });
            dgvItems.Location = new Point(23, 747);
            dgvItems.Margin = new Padding(3, 4, 3, 4);
            dgvItems.Name = "dgvItems";
            dgvItems.RowHeadersWidth = 51;
            dgvItems.Size = new Size(754, 253);
            dgvItems.TabIndex = 25;
            dgvItems.CellValueChanged += dgvItems_CellValueChanged;
            dgvItems.CurrentCellDirtyStateChanged += dgvItems_CurrentCellDirtyStateChanged;
            // 
            // colItem
            // 
            colItem.HeaderText = "Item";
            colItem.MinimumWidth = 6;
            colItem.Name = "colItem";
            colItem.Width = 220;
            // 
            // colUnit
            // 
            colUnit.HeaderText = "Unit";
            colUnit.MinimumWidth = 6;
            colUnit.Name = "colUnit";
            colUnit.ReadOnly = true;
            colUnit.Width = 70;
            // 
            // colQuantity
            // 
            colQuantity.HeaderText = "Quantity";
            colQuantity.MinimumWidth = 6;
            colQuantity.Name = "colQuantity";
            // 
            // colNotes
            // 
            colNotes.HeaderText = "For dish / notes";
            colNotes.MinimumWidth = 6;
            colNotes.Name = "colNotes";
            colNotes.Width = 230;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSave.Location = new Point(571, 988);
            btnSave.Margin = new Padding(3, 4, 3, 4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(97, 40);
            btnSave.TabIndex = 26;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(680, 988);
            btnCancel.Margin = new Padding(3, 4, 3, 4);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(97, 40);
            btnCancel.TabIndex = 27;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnRemoveItem
            // 
            btnRemoveItem.Location = new Point(434, 705);
            btnRemoveItem.Name = "btnRemoveItem";
            btnRemoveItem.Size = new Size(177, 36);
            btnRemoveItem.TabIndex = 28;
            btnRemoveItem.Text = "Remove selected item";
            btnRemoveItem.UseVisualStyleBackColor = true;
            btnRemoveItem.Click += btnRemoveItem_Click;
            // 
            // RequisitionEditForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(800, 1055);
            Controls.Add(btnRemoveItem);
            Controls.Add(lblOrderType);
            Controls.Add(cboOrderType);
            Controls.Add(lblCustomer);
            Controls.Add(txtCustomer);
            Controls.Add(lblEventDate);
            Controls.Add(dtpEventDate);
            Controls.Add(lblVenue);
            Controls.Add(txtVenue);
            Controls.Add(lblPax);
            Controls.Add(nudPax);
            Controls.Add(lblPaxNote);
            Controls.Add(lblPurpose);
            Controls.Add(txtPurpose);
            Controls.Add(lblRequired);
            Controls.Add(dtpRequired);
            Controls.Add(lblDishes);
            Controls.Add(lblPackageNote);
            Controls.Add(cboDish);
            Controls.Add(btnAddDish);
            Controls.Add(txtCustomDish);
            Controls.Add(btnAddCustom);
            Controls.Add(dgvDishes);
            Controls.Add(btnRemoveDish);
            Controls.Add(lblItems);
            Controls.Add(btnNewItem);
            Controls.Add(dgvItems);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Margin = new Padding(3, 4, 3, 4);
            Name = "RequisitionEditForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Requisition";
            ((System.ComponentModel.ISupportInitialize)nudPax).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDishes).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblOrderType;
        private ComboBox cboOrderType;
        private Label lblCustomer;
        private TextBox txtCustomer;
        private Label lblEventDate;
        private DateTimePicker dtpEventDate;
        private Label lblVenue;
        private TextBox txtVenue;
        private Label lblPax;
        private NumericUpDown nudPax;
        private Label lblPaxNote;
        private Label lblPurpose;
        private TextBox txtPurpose;
        private Label lblRequired;
        private DateTimePicker dtpRequired;
        private Label lblDishes;
        private Label lblPackageNote;
        private ComboBox cboDish;
        private Button btnAddDish;
        private TextBox txtCustomDish;
        private Button btnAddCustom;
        private DataGridView dgvDishes;
        private DataGridViewTextBoxColumn colDish;
        private DataGridViewTextBoxColumn colCategory;
        private DataGridViewTextBoxColumn colPacks;
        private Button btnRemoveDish;
        private Label lblItems;
        private Button btnNewItem;
        private DataGridView dgvItems;
        private DataGridViewComboBoxColumn colItem;
        private DataGridViewTextBoxColumn colUnit;
        private DataGridViewTextBoxColumn colQuantity;
        private DataGridViewTextBoxColumn colNotes;
        private Button btnSave;
        private Button btnCancel;
        private Button btnRemoveItem;
    }
}