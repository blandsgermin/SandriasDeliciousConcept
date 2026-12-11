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
            DataGridViewCellStyle dishHeaderStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle dishCellStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle itemHeaderStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle itemCellStyle = new DataGridViewCellStyle();

            pnlHeader = new Panel();
            pnlBrandBadge = new Panel();
            lblBrandInitials = new Label();
            lblFormTitle = new Label();
            lblFormSubtitle = new Label();

            pnlScrollCanvas = new Panel();
            pnlCardDetails = new Panel();
            lblSectionOrder = new Label();
            lblOrderType = new Label();
            cboOrderType = new ComboBox();
            lblCustomer = new Label();
            txtCustomer = new TextBox();
            lblEventDate = new Label();
            dtpEventDate = new DateTimePicker();
            lblRequired = new Label();
            dtpRequired = new DateTimePicker();
            lblVenue = new Label();
            txtVenue = new TextBox();
            lblPax = new Label();
            nudPax = new NumericUpDown();
            lblPaxNote = new Label();
            lblPurpose = new Label();
            txtPurpose = new TextBox();

            pnlCardDishes = new Panel();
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

            pnlCardItems = new Panel();
            lblItems = new Label();
            btnRemoveItem = new Button();
            btnNewItem = new Button();
            dgvItems = new DataGridView();
            colItem = new DataGridViewComboBoxColumn();
            colUnit = new DataGridViewTextBoxColumn();
            colQuantity = new DataGridViewTextBoxColumn();
            colNotes = new DataGridViewTextBoxColumn();

            pnlFooter = new Panel();
            btnSave = new Button();
            btnCancel = new Button();

            pnlHeader.SuspendLayout();
            pnlBrandBadge.SuspendLayout();
            pnlScrollCanvas.SuspendLayout();
            pnlCardDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudPax).BeginInit();
            pnlCardDishes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDishes).BeginInit();
            pnlCardItems.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
            pnlFooter.SuspendLayout();
            SuspendLayout();

            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(pnlBrandBadge);
            pnlHeader.Controls.Add(lblFormTitle);
            pnlHeader.Controls.Add(lblFormSubtitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(860, 72);
            pnlHeader.TabIndex = 0;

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
            // lblFormTitle
            // 
            lblFormTitle.AutoSize = true;
            lblFormTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblFormTitle.ForeColor = Color.FromArgb(17, 24, 39);
            lblFormTitle.Location = new Point(76, 13);
            lblFormTitle.Name = "lblFormTitle";
            lblFormTitle.Size = new Size(192, 25);
            lblFormTitle.TabIndex = 1;
            lblFormTitle.Text = "Requisition Request";

            // 
            // lblFormSubtitle
            // 
            lblFormSubtitle.AutoSize = true;
            lblFormSubtitle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblFormSubtitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblFormSubtitle.Location = new Point(77, 40);
            lblFormSubtitle.Name = "lblFormSubtitle";
            lblFormSubtitle.Size = new Size(288, 15);
            lblFormSubtitle.TabIndex = 2;
            lblFormSubtitle.Text = "Specify event details, dishes, and required ingredients.";

            // 
            // pnlFooter (Fixed Bottom Bar)
            // 
            pnlFooter.BackColor = Color.White;
            pnlFooter.Controls.Add(btnSave);
            pnlFooter.Controls.Add(btnCancel);
            pnlFooter.Dock = DockStyle.Bottom;
            pnlFooter.Location = new Point(0, 696);
            pnlFooter.Name = "pnlFooter";
            pnlFooter.Size = new Size(860, 64);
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
            btnSave.Location = new Point(618, 13);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(110, 38);
            btnSave.TabIndex = 26;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;

            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCancel.BackColor = Color.White;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnCancel.FlatAppearance.BorderSize = 1;
            btnCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(55, 65, 81);
            btnCancel.Location = new Point(738, 13);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(98, 38);
            btnCancel.TabIndex = 27;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;

            // 
            // pnlScrollCanvas
            // 
            pnlScrollCanvas.AutoScroll = true;
            pnlScrollCanvas.BackColor = Color.FromArgb(243, 244, 246);
            pnlScrollCanvas.Controls.Add(pnlCardItems);
            pnlScrollCanvas.Controls.Add(pnlCardDishes);
            pnlScrollCanvas.Controls.Add(pnlCardDetails);
            pnlScrollCanvas.Dock = DockStyle.Fill;
            pnlScrollCanvas.Location = new Point(0, 72);
            pnlScrollCanvas.Name = "pnlScrollCanvas";
            pnlScrollCanvas.Padding = new Padding(24, 16, 24, 24);
            pnlScrollCanvas.Size = new Size(860, 624);
            pnlScrollCanvas.TabIndex = 1;

            // 
            // pnlCardDetails (Card 1: Order Information)
            // 
            pnlCardDetails.BackColor = Color.White;
            pnlCardDetails.BorderStyle = BorderStyle.FixedSingle;
            pnlCardDetails.Controls.Add(lblSectionOrder);
            pnlCardDetails.Controls.Add(lblOrderType);
            pnlCardDetails.Controls.Add(cboOrderType);
            pnlCardDetails.Controls.Add(lblCustomer);
            pnlCardDetails.Controls.Add(txtCustomer);
            pnlCardDetails.Controls.Add(lblEventDate);
            pnlCardDetails.Controls.Add(dtpEventDate);
            pnlCardDetails.Controls.Add(lblRequired);
            pnlCardDetails.Controls.Add(dtpRequired);
            pnlCardDetails.Controls.Add(lblVenue);
            pnlCardDetails.Controls.Add(txtVenue);
            pnlCardDetails.Controls.Add(lblPax);
            pnlCardDetails.Controls.Add(nudPax);
            pnlCardDetails.Controls.Add(lblPaxNote);
            pnlCardDetails.Controls.Add(lblPurpose);
            pnlCardDetails.Controls.Add(txtPurpose);
            pnlCardDetails.Location = new Point(24, 16);
            pnlCardDetails.Name = "pnlCardDetails";
            pnlCardDetails.Size = new Size(792, 260);
            pnlCardDetails.TabIndex = 0;

            // 
            // lblSectionOrder
            // 
            lblSectionOrder.AutoSize = true;
            lblSectionOrder.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblSectionOrder.ForeColor = Color.FromArgb(107, 114, 128);
            lblSectionOrder.Location = new Point(20, 14);
            lblSectionOrder.Name = "lblSectionOrder";
            lblSectionOrder.Size = new Size(125, 15);
            lblSectionOrder.TabIndex = 0;
            lblSectionOrder.Text = "ORDER INFORMATION";

            // 
            // lblOrderType
            // 
            lblOrderType.AutoSize = true;
            lblOrderType.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblOrderType.ForeColor = Color.FromArgb(31, 41, 55);
            lblOrderType.Location = new Point(20, 42);
            lblOrderType.Name = "lblOrderType";
            lblOrderType.Size = new Size(67, 15);
            lblOrderType.TabIndex = 0;
            lblOrderType.Text = "Order type";

            // 
            // cboOrderType
            // 
            cboOrderType.BackColor = Color.FromArgb(249, 250, 251);
            cboOrderType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboOrderType.FlatStyle = FlatStyle.Flat;
            cboOrderType.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            cboOrderType.Location = new Point(20, 62);
            cboOrderType.Name = "cboOrderType";
            cboOrderType.Size = new Size(235, 24);
            cboOrderType.TabIndex = 1;
            cboOrderType.SelectedIndexChanged += cboOrderType_SelectedIndexChanged;

            // 
            // lblCustomer
            // 
            lblCustomer.AutoSize = true;
            lblCustomer.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblCustomer.ForeColor = Color.FromArgb(31, 41, 55);
            lblCustomer.Location = new Point(275, 42);
            lblCustomer.Name = "lblCustomer";
            lblCustomer.Size = new Size(94, 15);
            lblCustomer.TabIndex = 2;
            lblCustomer.Text = "Customer name";

            // 
            // txtCustomer
            // 
            txtCustomer.BackColor = Color.FromArgb(249, 250, 251);
            txtCustomer.BorderStyle = BorderStyle.FixedSingle;
            txtCustomer.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            txtCustomer.Location = new Point(275, 62);
            txtCustomer.Name = "txtCustomer";
            txtCustomer.Size = new Size(495, 24);
            txtCustomer.TabIndex = 3;

            // 
            // lblEventDate
            // 
            lblEventDate.AutoSize = true;
            lblEventDate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblEventDate.ForeColor = Color.FromArgb(31, 41, 55);
            lblEventDate.Location = new Point(20, 102);
            lblEventDate.Name = "lblEventDate";
            lblEventDate.Size = new Size(65, 15);
            lblEventDate.TabIndex = 4;
            lblEventDate.Text = "Event date";

            // 
            // dtpEventDate
            // 
            dtpEventDate.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            dtpEventDate.Format = DateTimePickerFormat.Short;
            dtpEventDate.Location = new Point(20, 122);
            dtpEventDate.Name = "dtpEventDate";
            dtpEventDate.Size = new Size(235, 24);
            dtpEventDate.TabIndex = 5;

            // 
            // lblVenue
            // 
            lblVenue.AutoSize = true;
            lblVenue.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblVenue.ForeColor = Color.FromArgb(31, 41, 55);
            lblVenue.Location = new Point(275, 102);
            lblVenue.Name = "lblVenue";
            lblVenue.Size = new Size(43, 15);
            lblVenue.TabIndex = 6;
            lblVenue.Text = "Venue";

            // 
            // txtVenue
            // 
            txtVenue.BackColor = Color.FromArgb(249, 250, 251);
            txtVenue.BorderStyle = BorderStyle.FixedSingle;
            txtVenue.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            txtVenue.Location = new Point(275, 122);
            txtVenue.Name = "txtVenue";
            txtVenue.Size = new Size(495, 24);
            txtVenue.TabIndex = 7;

            // 
            // lblRequired
            // 
            lblRequired.AutoSize = true;
            lblRequired.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblRequired.ForeColor = Color.FromArgb(31, 41, 55);
            lblRequired.Location = new Point(20, 162);
            lblRequired.Name = "lblRequired";
            lblRequired.Size = new Size(85, 15);
            lblRequired.TabIndex = 13;
            lblRequired.Text = "Required date";

            // 
            // dtpRequired
            // 
            dtpRequired.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            dtpRequired.Format = DateTimePickerFormat.Short;
            dtpRequired.Location = new Point(20, 182);
            dtpRequired.Name = "dtpRequired";
            dtpRequired.Size = new Size(235, 24);
            dtpRequired.TabIndex = 14;

            // 
            // lblPax
            // 
            lblPax.AutoSize = true;
            lblPax.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPax.ForeColor = Color.FromArgb(31, 41, 55);
            lblPax.Location = new Point(275, 162);
            lblPax.Name = "lblPax";
            lblPax.Size = new Size(89, 15);
            lblPax.TabIndex = 8;
            lblPax.Text = "Number of pax";

            // 
            // nudPax
            // 
            nudPax.BackColor = Color.FromArgb(249, 250, 251);
            nudPax.BorderStyle = BorderStyle.FixedSingle;
            nudPax.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            nudPax.Location = new Point(275, 182);
            nudPax.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudPax.Name = "nudPax";
            nudPax.Size = new Size(120, 24);
            nudPax.TabIndex = 9;

            // 
            // lblPaxNote
            // 
            lblPaxNote.AutoSize = true;
            lblPaxNote.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblPaxNote.ForeColor = Color.FromArgb(107, 114, 128);
            lblPaxNote.Location = new Point(402, 186);
            lblPaxNote.Name = "lblPaxNote";
            lblPaxNote.Size = new Size(99, 15);
            lblPaxNote.TabIndex = 10;
            lblPaxNote.Text = "Number of guests";

            // 
            // lblPurpose
            // 
            lblPurpose.AutoSize = true;
            lblPurpose.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPurpose.ForeColor = Color.FromArgb(31, 41, 55);
            lblPurpose.Location = new Point(525, 162);
            lblPurpose.Name = "lblPurpose";
            lblPurpose.Size = new Size(52, 15);
            lblPurpose.TabIndex = 11;
            lblPurpose.Text = "Purpose";

            // 
            // txtPurpose
            // 
            txtPurpose.BackColor = Color.FromArgb(249, 250, 251);
            txtPurpose.BorderStyle = BorderStyle.FixedSingle;
            txtPurpose.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            txtPurpose.Location = new Point(525, 182);
            txtPurpose.Name = "txtPurpose";
            txtPurpose.Size = new Size(245, 24);
            txtPurpose.TabIndex = 12;

            // 
            // pnlCardDishes (Card 2: Main Dishes)
            // 
            pnlCardDishes.BackColor = Color.White;
            pnlCardDishes.BorderStyle = BorderStyle.FixedSingle;
            pnlCardDishes.Controls.Add(lblDishes);
            pnlCardDishes.Controls.Add(lblPackageNote);
            pnlCardDishes.Controls.Add(cboDish);
            pnlCardDishes.Controls.Add(btnAddDish);
            pnlCardDishes.Controls.Add(txtCustomDish);
            pnlCardDishes.Controls.Add(btnAddCustom);
            pnlCardDishes.Controls.Add(dgvDishes);
            pnlCardDishes.Controls.Add(btnRemoveDish);
            pnlCardDishes.Location = new Point(24, 292);
            pnlCardDishes.Name = "pnlCardDishes";
            pnlCardDishes.Size = new Size(792, 316);
            pnlCardDishes.TabIndex = 1;

            // 
            // lblDishes
            // 
            lblDishes.AutoSize = true;
            lblDishes.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblDishes.ForeColor = Color.FromArgb(17, 24, 39);
            lblDishes.Location = new Point(20, 16);
            lblDishes.Name = "lblDishes";
            lblDishes.Size = new Size(88, 19);
            lblDishes.TabIndex = 15;
            lblDishes.Text = "Main dishes";

            // 
            // lblPackageNote
            // 
            lblPackageNote.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            lblPackageNote.ForeColor = Color.FromArgb(107, 114, 128);
            lblPackageNote.Location = new Point(20, 38);
            lblPackageNote.Name = "lblPackageNote";
            lblPackageNote.Size = new Size(750, 32);
            lblPackageNote.TabIndex = 16;

            // 
            // cboDish
            // 
            cboDish.BackColor = Color.FromArgb(249, 250, 251);
            cboDish.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDish.FlatStyle = FlatStyle.Flat;
            cboDish.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            cboDish.Location = new Point(20, 76);
            cboDish.Name = "cboDish";
            cboDish.Size = new Size(260, 24);
            cboDish.TabIndex = 17;

            // 
            // btnAddDish
            // 
            btnAddDish.BackColor = Color.FromArgb(17, 24, 39);
            btnAddDish.Cursor = Cursors.Hand;
            btnAddDish.FlatAppearance.BorderSize = 0;
            btnAddDish.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 65, 81);
            btnAddDish.FlatStyle = FlatStyle.Flat;
            btnAddDish.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAddDish.ForeColor = Color.White;
            btnAddDish.Location = new Point(288, 74);
            btnAddDish.Name = "btnAddDish";
            btnAddDish.Size = new Size(92, 30);
            btnAddDish.TabIndex = 18;
            btnAddDish.Text = "+ Add dish";
            btnAddDish.UseVisualStyleBackColor = false;
            btnAddDish.Click += btnAddDish_Click;

            // 
            // txtCustomDish
            // 
            txtCustomDish.BackColor = Color.FromArgb(249, 250, 251);
            txtCustomDish.BorderStyle = BorderStyle.FixedSingle;
            txtCustomDish.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            txtCustomDish.Location = new Point(400, 76);
            txtCustomDish.Name = "txtCustomDish";
            txtCustomDish.PlaceholderText = "Custom dish name";
            txtCustomDish.Size = new Size(246, 24);
            txtCustomDish.TabIndex = 19;

            // 
            // btnAddCustom
            // 
            btnAddCustom.BackColor = Color.White;
            btnAddCustom.Cursor = Cursors.Hand;
            btnAddCustom.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnAddCustom.FlatAppearance.BorderSize = 1;
            btnAddCustom.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnAddCustom.FlatStyle = FlatStyle.Flat;
            btnAddCustom.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAddCustom.ForeColor = Color.FromArgb(17, 24, 39);
            btnAddCustom.Location = new Point(654, 74);
            btnAddCustom.Name = "btnAddCustom";
            btnAddCustom.Size = new Size(116, 30);
            btnAddCustom.TabIndex = 20;
            btnAddCustom.Text = "+ Add custom";
            btnAddCustom.UseVisualStyleBackColor = false;
            btnAddCustom.Click += btnAddCustom_Click;

            // 
            // dgvDishes
            // 
            dgvDishes.AllowUserToAddRows = false;
            dgvDishes.AllowUserToDeleteRows = false;
            dgvDishes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDishes.BackgroundColor = Color.White;
            dgvDishes.BorderStyle = BorderStyle.FixedSingle;
            dgvDishes.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvDishes.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dishHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dishHeaderStyle.BackColor = Color.FromArgb(249, 250, 251);
            dishHeaderStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            dishHeaderStyle.ForeColor = Color.FromArgb(107, 114, 128);
            dishHeaderStyle.Padding = new Padding(8, 0, 8, 0);
            dishHeaderStyle.SelectionBackColor = Color.FromArgb(249, 250, 251);
            dishHeaderStyle.SelectionForeColor = Color.FromArgb(107, 114, 128);
            dgvDishes.ColumnHeadersDefaultCellStyle = dishHeaderStyle;
            dgvDishes.ColumnHeadersHeight = 34;
            dgvDishes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dishCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dishCellStyle.BackColor = Color.White;
            dishCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            dishCellStyle.ForeColor = Color.FromArgb(17, 24, 39);
            dishCellStyle.Padding = new Padding(8, 0, 8, 0);
            dishCellStyle.SelectionBackColor = Color.FromArgb(17, 24, 39);
            dishCellStyle.SelectionForeColor = Color.White;
            dgvDishes.DefaultCellStyle = dishCellStyle;
            dgvDishes.Columns.AddRange(new DataGridViewColumn[] { colDish, colCategory, colPacks });
            dgvDishes.EnableHeadersVisualStyles = false;
            dgvDishes.GridColor = Color.FromArgb(243, 244, 246);
            dgvDishes.Location = new Point(20, 114);
            dgvDishes.MultiSelect = false;
            dgvDishes.Name = "dgvDishes";
            dgvDishes.RowHeadersVisible = false;
            dgvDishes.RowTemplate.Height = 34;
            dgvDishes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDishes.Size = new Size(750, 146);
            dgvDishes.TabIndex = 21;
            dgvDishes.CellValueChanged += dgvDishes_CellValueChanged;

            // 
            // colDish
            // 
            colDish.FillWeight = 50F;
            colDish.HeaderText = "Dish";
            colDish.Name = "colDish";
            colDish.ReadOnly = true;

            // 
            // colCategory
            // 
            colCategory.FillWeight = 30F;
            colCategory.HeaderText = "Category";
            colCategory.Name = "colCategory";
            colCategory.ReadOnly = true;

            // 
            // colPacks
            // 
            colPacks.FillWeight = 20F;
            colPacks.HeaderText = "Boxes";
            colPacks.Name = "colPacks";

            // 
            // btnRemoveDish
            // 
            btnRemoveDish.BackColor = Color.White;
            btnRemoveDish.Cursor = Cursors.Hand;
            btnRemoveDish.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnRemoveDish.FlatAppearance.BorderSize = 1;
            btnRemoveDish.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnRemoveDish.FlatStyle = FlatStyle.Flat;
            btnRemoveDish.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnRemoveDish.ForeColor = Color.FromArgb(75, 85, 99);
            btnRemoveDish.Location = new Point(20, 270);
            btnRemoveDish.Name = "btnRemoveDish";
            btnRemoveDish.Size = new Size(168, 30);
            btnRemoveDish.TabIndex = 22;
            btnRemoveDish.Text = "Remove selected dish";
            btnRemoveDish.UseVisualStyleBackColor = false;
            btnRemoveDish.Click += btnRemoveDish_Click;

            // 
            // pnlCardItems (Card 3: Ingredients & Supplies)
            // 
            pnlCardItems.BackColor = Color.White;
            pnlCardItems.BorderStyle = BorderStyle.FixedSingle;
            pnlCardItems.Controls.Add(lblItems);
            pnlCardItems.Controls.Add(btnRemoveItem);
            pnlCardItems.Controls.Add(btnNewItem);
            pnlCardItems.Controls.Add(dgvItems);
            pnlCardItems.Location = new Point(24, 624);
            pnlCardItems.Name = "pnlCardItems";
            pnlCardItems.Size = new Size(792, 330);
            pnlCardItems.TabIndex = 2;

            // 
            // lblItems
            // 
            lblItems.AutoSize = true;
            lblItems.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblItems.ForeColor = Color.FromArgb(17, 24, 39);
            lblItems.Location = new Point(20, 20);
            lblItems.Name = "lblItems";
            lblItems.Size = new Size(228, 19);
            lblItems.TabIndex = 23;
            lblItems.Text = "Ingredients and supplies needed";

            // 
            // btnRemoveItem
            // 
            btnRemoveItem.BackColor = Color.White;
            btnRemoveItem.Cursor = Cursors.Hand;
            btnRemoveItem.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnRemoveItem.FlatAppearance.BorderSize = 1;
            btnRemoveItem.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnRemoveItem.FlatStyle = FlatStyle.Flat;
            btnRemoveItem.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnRemoveItem.ForeColor = Color.FromArgb(75, 85, 99);
            btnRemoveItem.Location = new Point(468, 15);
            btnRemoveItem.Name = "btnRemoveItem";
            btnRemoveItem.Size = new Size(166, 30);
            btnRemoveItem.TabIndex = 28;
            btnRemoveItem.Text = "Remove selected item";
            btnRemoveItem.UseVisualStyleBackColor = false;
            btnRemoveItem.Click += btnRemoveItem_Click;

            // 
            // btnNewItem
            // 
            btnNewItem.BackColor = Color.FromArgb(17, 24, 39);
            btnNewItem.Cursor = Cursors.Hand;
            btnNewItem.FlatAppearance.BorderSize = 0;
            btnNewItem.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 65, 81);
            btnNewItem.FlatStyle = FlatStyle.Flat;
            btnNewItem.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNewItem.ForeColor = Color.White;
            btnNewItem.Location = new Point(644, 15);
            btnNewItem.Name = "btnNewItem";
            btnNewItem.Size = new Size(126, 30);
            btnNewItem.TabIndex = 24;
            btnNewItem.Text = "+ New item";
            btnNewItem.UseVisualStyleBackColor = false;
            btnNewItem.Click += btnNewItem_Click;

            // 
            // dgvItems
            // 
            dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvItems.BackgroundColor = Color.White;
            dgvItems.BorderStyle = BorderStyle.FixedSingle;
            dgvItems.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvItems.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            itemHeaderStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            itemHeaderStyle.BackColor = Color.FromArgb(249, 250, 251);
            itemHeaderStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            itemHeaderStyle.ForeColor = Color.FromArgb(107, 114, 128);
            itemHeaderStyle.Padding = new Padding(8, 0, 8, 0);
            itemHeaderStyle.SelectionBackColor = Color.FromArgb(249, 250, 251);
            itemHeaderStyle.SelectionForeColor = Color.FromArgb(107, 114, 128);
            dgvItems.ColumnHeadersDefaultCellStyle = itemHeaderStyle;
            dgvItems.ColumnHeadersHeight = 34;
            dgvItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            itemCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            itemCellStyle.BackColor = Color.White;
            itemCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            itemCellStyle.ForeColor = Color.FromArgb(17, 24, 39);
            itemCellStyle.Padding = new Padding(8, 0, 8, 0);
            itemCellStyle.SelectionBackColor = Color.FromArgb(17, 24, 39);
            itemCellStyle.SelectionForeColor = Color.White;
            dgvItems.DefaultCellStyle = itemCellStyle;
            dgvItems.Columns.AddRange(new DataGridViewColumn[] { colItem, colUnit, colQuantity, colNotes });
            dgvItems.EnableHeadersVisualStyles = false;
            dgvItems.GridColor = Color.FromArgb(243, 244, 246);
            dgvItems.Location = new Point(20, 56);
            dgvItems.Name = "dgvItems";
            dgvItems.RowHeadersVisible = false;
            dgvItems.RowTemplate.Height = 34;
            dgvItems.Size = new Size(750, 254);
            dgvItems.TabIndex = 25;
            dgvItems.CellValueChanged += dgvItems_CellValueChanged;
            dgvItems.CurrentCellDirtyStateChanged += dgvItems_CurrentCellDirtyStateChanged;

            // 
            // colItem
            // 
            colItem.FillWeight = 40F;
            colItem.HeaderText = "Item";
            colItem.Name = "colItem";

            // 
            // colUnit
            // 
            colUnit.FillWeight = 12F;
            colUnit.HeaderText = "Unit";
            colUnit.Name = "colUnit";
            colUnit.ReadOnly = true;

            // 
            // colQuantity
            // 
            colQuantity.FillWeight = 18F;
            colQuantity.HeaderText = "Quantity";
            colQuantity.Name = "colQuantity";

            // 
            // colNotes
            // 
            colNotes.FillWeight = 30F;
            colNotes.HeaderText = "For dish / notes";
            colNotes.Name = "colNotes";

            // 
            // RequisitionEditForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            CancelButton = btnCancel;
            ClientSize = new Size(860, 760);
            Controls.Add(pnlScrollCanvas);
            Controls.Add(pnlHeader);
            Controls.Add(pnlFooter);
            MinimumSize = new Size(860, 620);
            Name = "RequisitionEditForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Sandria's Commissary — Requisition";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            pnlBrandBadge.ResumeLayout(false);
            pnlScrollCanvas.ResumeLayout(false);
            pnlCardDetails.ResumeLayout(false);
            pnlCardDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudPax).EndInit();
            pnlCardDishes.ResumeLayout(false);
            pnlCardDishes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDishes).EndInit();
            pnlCardItems.ResumeLayout(false);
            pnlCardItems.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
            pnlFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlHeader;
        private Panel pnlBrandBadge;
        private Label lblBrandInitials;
        private Label lblFormTitle;
        private Label lblFormSubtitle;
        private Panel pnlScrollCanvas;

        private Panel pnlCardDetails;
        private Label lblSectionOrder;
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

        private Panel pnlCardDishes;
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

        private Panel pnlCardItems;
        private Label lblItems;
        private Button btnRemoveItem;
        private Button btnNewItem;
        private DataGridView dgvItems;
        private DataGridViewComboBoxColumn colItem;
        private DataGridViewTextBoxColumn colUnit;
        private DataGridViewTextBoxColumn colQuantity;
        private DataGridViewTextBoxColumn colNotes;

        private Panel pnlFooter;
        private Button btnSave;
        private Button btnCancel;
    }
}