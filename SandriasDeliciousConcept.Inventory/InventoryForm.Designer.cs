#nullable disable
namespace SandriasDeliciousConcept.Inventory
{
    partial class InventoryForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle11 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle12 = new DataGridViewCellStyle();
            pnlPageHeader = new Panel();
            pnlBrandBadge = new Panel();
            lblBrandInitials = new Label();
            lblPageTitle = new Label();
            lblPageSubtitle = new Label();
            pnlMainCanvas = new Panel();
            pnlTabsCard = new Panel();
            tabMain = new TabControl();
            tabStock = new TabPage();
            pnlStockGridWrap = new Panel();
            dgvStock = new DataGridView();
            pnlStockDivider = new Panel();
            pnlStockTop = new Panel();
            txtSearch = new TextBox();
            chkLowOnly = new CheckBox();
            pnlStockActionGroup = new FlowLayoutPanel();
            lblQuantity = new Label();
            nudQuantity = new NumericUpDown();
            txtRemarks = new TextBox();
            btnAddItem = new Button();
            btnReceive = new Button();
            btnAdjust = new Button();
            btnReorder = new Button();
            tabRequests = new TabPage();
            pnlRequestsGridWrap = new Panel();
            dgvRequests = new DataGridView();
            pnlRequestsDivider = new Panel();
            pnlRequestsTop = new Panel();
            lblRequestsHint = new Label();
            pnlRequestsActions = new FlowLayoutPanel();
            btnReserve = new Button();
            btnIssue = new Button();
            btnRefreshRequests = new Button();
            tabShortages = new TabPage();
            pnlShortagesGridWrap = new Panel();
            dgvShortages = new DataGridView();
            pnlShortagesDivider = new Panel();
            pnlShortagesTop = new Panel();
            lblShortagesHint = new Label();
            btnRefreshShortages = new Button();
            tabHistory = new TabPage();
            pnlHistoryGridWrap = new Panel();
            dgvHistory = new DataGridView();
            pnlPageHeader.SuspendLayout();
            pnlBrandBadge.SuspendLayout();
            pnlMainCanvas.SuspendLayout();
            pnlTabsCard.SuspendLayout();
            tabMain.SuspendLayout();
            tabStock.SuspendLayout();
            pnlStockGridWrap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStock).BeginInit();
            pnlStockTop.SuspendLayout();
            pnlStockActionGroup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            tabRequests.SuspendLayout();
            pnlRequestsGridWrap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRequests).BeginInit();
            pnlRequestsTop.SuspendLayout();
            pnlRequestsActions.SuspendLayout();
            tabShortages.SuspendLayout();
            pnlShortagesGridWrap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvShortages).BeginInit();
            pnlShortagesTop.SuspendLayout();
            tabHistory.SuspendLayout();
            pnlHistoryGridWrap.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).BeginInit();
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
            pnlPageHeader.Margin = new Padding(3, 4, 3, 4);
            pnlPageHeader.Name = "pnlPageHeader";
            pnlPageHeader.Size = new Size(1326, 101);
            pnlPageHeader.TabIndex = 0;
            // 
            // pnlBrandBadge
            // 
            pnlBrandBadge.BackColor = Color.FromArgb(17, 24, 39);
            pnlBrandBadge.Controls.Add(lblBrandInitials);
            pnlBrandBadge.Location = new Point(27, 24);
            pnlBrandBadge.Margin = new Padding(3, 4, 3, 4);
            pnlBrandBadge.Name = "pnlBrandBadge";
            pnlBrandBadge.Size = new Size(46, 53);
            pnlBrandBadge.TabIndex = 0;
            // 
            // lblBrandInitials
            // 
            lblBrandInitials.Dock = DockStyle.Fill;
            lblBrandInitials.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblBrandInitials.ForeColor = Color.White;
            lblBrandInitials.Location = new Point(0, 0);
            lblBrandInitials.Name = "lblBrandInitials";
            lblBrandInitials.Size = new Size(46, 53);
            lblBrandInitials.TabIndex = 0;
            lblBrandInitials.Text = "SC";
            lblBrandInitials.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblPageTitle
            // 
            lblPageTitle.AutoSize = true;
            lblPageTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblPageTitle.ForeColor = Color.FromArgb(17, 24, 39);
            lblPageTitle.Location = new Point(87, 19);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(130, 35);
            lblPageTitle.TabIndex = 1;
            lblPageTitle.Text = "Inventory";
            // 
            // lblPageSubtitle
            // 
            lblPageSubtitle.AutoSize = true;
            lblPageSubtitle.Font = new Font("Segoe UI", 9F);
            lblPageSubtitle.ForeColor = Color.FromArgb(107, 114, 128);
            lblPageSubtitle.Location = new Point(88, 57);
            lblPageSubtitle.Name = "lblPageSubtitle";
            lblPageSubtitle.Size = new Size(440, 20);
            lblPageSubtitle.TabIndex = 2;
            lblPageSubtitle.Text = "Track stock levels, reserve or issue requisitions, and review history.";
            // 
            // pnlMainCanvas
            // 
            pnlMainCanvas.BackColor = Color.FromArgb(243, 244, 246);
            pnlMainCanvas.Controls.Add(pnlTabsCard);
            pnlMainCanvas.Dock = DockStyle.Fill;
            pnlMainCanvas.Location = new Point(0, 101);
            pnlMainCanvas.Margin = new Padding(3, 4, 3, 4);
            pnlMainCanvas.Name = "pnlMainCanvas";
            pnlMainCanvas.Padding = new Padding(27, 27, 27, 32);
            pnlMainCanvas.Size = new Size(1326, 752);
            pnlMainCanvas.TabIndex = 1;
            // 
            // pnlTabsCard
            // 
            pnlTabsCard.BackColor = Color.White;
            pnlTabsCard.BorderStyle = BorderStyle.FixedSingle;
            pnlTabsCard.Controls.Add(tabMain);
            pnlTabsCard.Dock = DockStyle.Fill;
            pnlTabsCard.Location = new Point(27, 27);
            pnlTabsCard.Margin = new Padding(3, 4, 3, 4);
            pnlTabsCard.Name = "pnlTabsCard";
            pnlTabsCard.Padding = new Padding(9, 11, 9, 11);
            pnlTabsCard.Size = new Size(1272, 693);
            pnlTabsCard.TabIndex = 0;
            // 
            // tabMain
            // 
            tabMain.Controls.Add(tabStock);
            tabMain.Controls.Add(tabRequests);
            tabMain.Controls.Add(tabShortages);
            tabMain.Controls.Add(tabHistory);
            tabMain.Dock = DockStyle.Fill;
            tabMain.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            tabMain.ItemSize = new Size(120, 32);
            tabMain.Location = new Point(9, 11);
            tabMain.Margin = new Padding(3, 4, 3, 4);
            tabMain.Name = "tabMain";
            tabMain.Padding = new Point(16, 6);
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(1252, 669);
            tabMain.TabIndex = 0;
            // 
            // tabStock
            // 
            tabStock.BackColor = Color.White;
            tabStock.Controls.Add(pnlStockGridWrap);
            tabStock.Controls.Add(pnlStockDivider);
            tabStock.Controls.Add(pnlStockTop);
            tabStock.Location = new Point(4, 36);
            tabStock.Margin = new Padding(3, 4, 3, 4);
            tabStock.Name = "tabStock";
            tabStock.Size = new Size(1244, 629);
            tabStock.TabIndex = 0;
            tabStock.Text = "Stock";
            // 
            // pnlStockGridWrap
            // 
            pnlStockGridWrap.BackColor = Color.White;
            pnlStockGridWrap.Controls.Add(dgvStock);
            pnlStockGridWrap.Dock = DockStyle.Fill;
            pnlStockGridWrap.Location = new Point(0, 76);
            pnlStockGridWrap.Margin = new Padding(3, 4, 3, 4);
            pnlStockGridWrap.Name = "pnlStockGridWrap";
            pnlStockGridWrap.Padding = new Padding(14, 13, 14, 16);
            pnlStockGridWrap.Size = new Size(1244, 553);
            pnlStockGridWrap.TabIndex = 3;
            // 
            // dgvStock
            // 
            dgvStock.AllowUserToAddRows = false;
            dgvStock.AllowUserToDeleteRows = false;
            dgvStock.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(252, 252, 253);
            dgvStock.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvStock.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStock.BackgroundColor = Color.White;
            dgvStock.BorderStyle = BorderStyle.None;
            dgvStock.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvStock.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(107, 114, 128);
            dataGridViewCellStyle2.Padding = new Padding(10, 0, 10, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(107, 114, 128);
            dgvStock.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvStock.ColumnHeadersHeight = 38;
            dgvStock.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle3.Padding = new Padding(10, 0, 10, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvStock.DefaultCellStyle = dataGridViewCellStyle3;
            dgvStock.Dock = DockStyle.Fill;
            dgvStock.EnableHeadersVisualStyles = false;
            dgvStock.GridColor = Color.FromArgb(243, 244, 246);
            dgvStock.Location = new Point(14, 13);
            dgvStock.Margin = new Padding(3, 4, 3, 4);
            dgvStock.MultiSelect = false;
            dgvStock.Name = "dgvStock";
            dgvStock.ReadOnly = true;
            dgvStock.RowHeadersVisible = false;
            dgvStock.RowHeadersWidth = 51;
            dgvStock.RowTemplate.Height = 36;
            dgvStock.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStock.Size = new Size(1216, 524);
            dgvStock.TabIndex = 0;
            dgvStock.DataBindingComplete += dgvStock_DataBindingComplete;
            // 
            // pnlStockDivider
            // 
            pnlStockDivider.BackColor = Color.FromArgb(229, 231, 235);
            pnlStockDivider.Dock = DockStyle.Top;
            pnlStockDivider.Location = new Point(0, 75);
            pnlStockDivider.Margin = new Padding(3, 4, 3, 4);
            pnlStockDivider.Name = "pnlStockDivider";
            pnlStockDivider.Size = new Size(1244, 1);
            pnlStockDivider.TabIndex = 2;
            // 
            // pnlStockTop
            // 
            pnlStockTop.BackColor = Color.White;
            pnlStockTop.Controls.Add(txtSearch);
            pnlStockTop.Controls.Add(chkLowOnly);
            pnlStockTop.Controls.Add(pnlStockActionGroup);
            pnlStockTop.Dock = DockStyle.Top;
            pnlStockTop.Location = new Point(0, 0);
            pnlStockTop.Margin = new Padding(3, 4, 3, 4);
            pnlStockTop.Name = "pnlStockTop";
            pnlStockTop.Size = new Size(1244, 75);
            pnlStockTop.TabIndex = 1;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.FromArgb(249, 250, 251);
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Segoe UI", 9.5F);
            txtSearch.ForeColor = Color.FromArgb(17, 24, 39);
            txtSearch.Location = new Point(14, 21);
            txtSearch.Margin = new Padding(3, 4, 3, 4);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search item...";
            txtSearch.Size = new Size(175, 29);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // chkLowOnly
            // 
            chkLowOnly.AutoSize = true;
            chkLowOnly.Cursor = Cursors.Hand;
            chkLowOnly.Font = new Font("Segoe UI", 9F);
            chkLowOnly.ForeColor = Color.FromArgb(55, 65, 81);
            chkLowOnly.Location = new Point(198, 25);
            chkLowOnly.Margin = new Padding(3, 4, 3, 4);
            chkLowOnly.Name = "chkLowOnly";
            chkLowOnly.Size = new Size(128, 24);
            chkLowOnly.TabIndex = 1;
            chkLowOnly.Text = "Low stock only";
            chkLowOnly.UseVisualStyleBackColor = true;
            chkLowOnly.CheckedChanged += chkLowOnly_CheckedChanged;
            // 
            // pnlStockActionGroup
            // 
            pnlStockActionGroup.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlStockActionGroup.AutoSize = true;
            pnlStockActionGroup.Controls.Add(lblQuantity);
            pnlStockActionGroup.Controls.Add(nudQuantity);
            pnlStockActionGroup.Controls.Add(txtRemarks);
            pnlStockActionGroup.Controls.Add(btnAddItem);
            pnlStockActionGroup.Controls.Add(btnReceive);
            pnlStockActionGroup.Controls.Add(btnAdjust);
            pnlStockActionGroup.Controls.Add(btnReorder);
            pnlStockActionGroup.Location = new Point(322, 16);
            pnlStockActionGroup.Margin = new Padding(3, 4, 3, 4);
            pnlStockActionGroup.Name = "pnlStockActionGroup";
            pnlStockActionGroup.Size = new Size(908, 45);
            pnlStockActionGroup.TabIndex = 2;
            pnlStockActionGroup.WrapContents = false;
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblQuantity.ForeColor = Color.FromArgb(55, 65, 81);
            lblQuantity.Location = new Point(0, 11);
            lblQuantity.Margin = new Padding(0, 11, 6, 0);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(74, 20);
            lblQuantity.TabIndex = 2;
            lblQuantity.Text = "Quantity:";
            // 
            // nudQuantity
            // 
            nudQuantity.BackColor = Color.FromArgb(249, 250, 251);
            nudQuantity.BorderStyle = BorderStyle.FixedSingle;
            nudQuantity.DecimalPlaces = 2;
            nudQuantity.Font = new Font("Segoe UI", 9.5F);
            nudQuantity.ForeColor = Color.FromArgb(17, 24, 39);
            nudQuantity.Location = new Point(80, 5);
            nudQuantity.Margin = new Padding(0, 5, 8, 0);
            nudQuantity.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudQuantity.Name = "nudQuantity";
            nudQuantity.Size = new Size(92, 29);
            nudQuantity.TabIndex = 3;
            // 
            // txtRemarks
            // 
            txtRemarks.BackColor = Color.FromArgb(249, 250, 251);
            txtRemarks.BorderStyle = BorderStyle.FixedSingle;
            txtRemarks.Font = new Font("Segoe UI", 9.5F);
            txtRemarks.ForeColor = Color.FromArgb(17, 24, 39);
            txtRemarks.Location = new Point(180, 5);
            txtRemarks.Margin = new Padding(0, 5, 9, 0);
            txtRemarks.Name = "txtRemarks";
            txtRemarks.PlaceholderText = "Remarks / reason";
            txtRemarks.Size = new Size(175, 29);
            txtRemarks.TabIndex = 4;
            // 
            // btnAddItem
            // 
            btnAddItem.BackColor = Color.Black;
            btnAddItem.Cursor = Cursors.Hand;
            btnAddItem.FlatAppearance.BorderSize = 0;
            btnAddItem.FlatAppearance.MouseOverBackColor = Color.DarkCyan;
            btnAddItem.FlatStyle = FlatStyle.Flat;
            btnAddItem.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnAddItem.ForeColor = Color.White;
            btnAddItem.Location = new Point(364, 0);
            btnAddItem.Margin = new Padding(0, 0, 7, 0);
            btnAddItem.Name = "btnAddItem";
            btnAddItem.Size = new Size(102, 43);
            btnAddItem.TabIndex = 5;
            btnAddItem.Text = "+ New item";
            btnAddItem.UseVisualStyleBackColor = false;
            btnAddItem.Click += btnAddItem_Click;
            // 
            // btnReceive
            // 
            btnReceive.BackColor = Color.FromArgb(17, 24, 39);
            btnReceive.Cursor = Cursors.Hand;
            btnReceive.FlatAppearance.BorderSize = 0;
            btnReceive.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 65, 81);
            btnReceive.FlatStyle = FlatStyle.Flat;
            btnReceive.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnReceive.ForeColor = Color.White;
            btnReceive.Location = new Point(473, 0);
            btnReceive.Margin = new Padding(0, 0, 7, 0);
            btnReceive.Name = "btnReceive";
            btnReceive.Size = new Size(85, 43);
            btnReceive.TabIndex = 6;
            btnReceive.Text = "Receive";
            btnReceive.UseVisualStyleBackColor = false;
            btnReceive.Click += btnReceive_Click;
            // 
            // btnAdjust
            // 
            btnAdjust.BackColor = Color.White;
            btnAdjust.Cursor = Cursors.Hand;
            btnAdjust.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnAdjust.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnAdjust.FlatStyle = FlatStyle.Flat;
            btnAdjust.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnAdjust.ForeColor = Color.FromArgb(17, 24, 39);
            btnAdjust.Location = new Point(565, 0);
            btnAdjust.Margin = new Padding(0, 0, 7, 0);
            btnAdjust.Name = "btnAdjust";
            btnAdjust.Size = new Size(146, 43);
            btnAdjust.TabIndex = 7;
            btnAdjust.Text = "Set counted stock";
            btnAdjust.UseVisualStyleBackColor = false;
            btnAdjust.Click += btnAdjust_Click;
            // 
            // btnReorder
            // 
            btnReorder.BackColor = Color.White;
            btnReorder.Cursor = Cursors.Hand;
            btnReorder.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnReorder.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnReorder.FlatStyle = FlatStyle.Flat;
            btnReorder.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnReorder.ForeColor = Color.FromArgb(17, 24, 39);
            btnReorder.Location = new Point(718, 0);
            btnReorder.Margin = new Padding(0);
            btnReorder.Name = "btnReorder";
            btnReorder.Size = new Size(144, 43);
            btnReorder.TabIndex = 8;
            btnReorder.Text = "Set reorder level";
            btnReorder.UseVisualStyleBackColor = false;
            btnReorder.Click += btnReorder_Click;
            // 
            // tabRequests
            // 
            tabRequests.BackColor = Color.White;
            tabRequests.Controls.Add(pnlRequestsGridWrap);
            tabRequests.Controls.Add(pnlRequestsDivider);
            tabRequests.Controls.Add(pnlRequestsTop);
            tabRequests.Location = new Point(4, 36);
            tabRequests.Margin = new Padding(3, 4, 3, 4);
            tabRequests.Name = "tabRequests";
            tabRequests.Size = new Size(1244, 629);
            tabRequests.TabIndex = 1;
            tabRequests.Text = "Requisitions";
            // 
            // pnlRequestsGridWrap
            // 
            pnlRequestsGridWrap.BackColor = Color.White;
            pnlRequestsGridWrap.Controls.Add(dgvRequests);
            pnlRequestsGridWrap.Dock = DockStyle.Fill;
            pnlRequestsGridWrap.Location = new Point(0, 76);
            pnlRequestsGridWrap.Margin = new Padding(3, 4, 3, 4);
            pnlRequestsGridWrap.Name = "pnlRequestsGridWrap";
            pnlRequestsGridWrap.Padding = new Padding(14, 13, 14, 16);
            pnlRequestsGridWrap.Size = new Size(1244, 553);
            pnlRequestsGridWrap.TabIndex = 3;
            // 
            // dgvRequests
            // 
            dgvRequests.AllowUserToAddRows = false;
            dgvRequests.AllowUserToDeleteRows = false;
            dgvRequests.AllowUserToResizeRows = false;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(252, 252, 253);
            dgvRequests.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dgvRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRequests.BackgroundColor = Color.White;
            dgvRequests.BorderStyle = BorderStyle.None;
            dgvRequests.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvRequests.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = Color.FromArgb(107, 114, 128);
            dataGridViewCellStyle5.Padding = new Padding(10, 0, 10, 0);
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle5.SelectionForeColor = Color.FromArgb(107, 114, 128);
            dgvRequests.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgvRequests.ColumnHeadersHeight = 38;
            dgvRequests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.White;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle6.Padding = new Padding(10, 0, 10, 0);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle6.SelectionForeColor = Color.White;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dgvRequests.DefaultCellStyle = dataGridViewCellStyle6;
            dgvRequests.Dock = DockStyle.Fill;
            dgvRequests.EnableHeadersVisualStyles = false;
            dgvRequests.GridColor = Color.FromArgb(243, 244, 246);
            dgvRequests.Location = new Point(14, 13);
            dgvRequests.Margin = new Padding(3, 4, 3, 4);
            dgvRequests.MultiSelect = false;
            dgvRequests.Name = "dgvRequests";
            dgvRequests.ReadOnly = true;
            dgvRequests.RowHeadersVisible = false;
            dgvRequests.RowHeadersWidth = 51;
            dgvRequests.RowTemplate.Height = 36;
            dgvRequests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRequests.Size = new Size(1216, 524);
            dgvRequests.TabIndex = 0;
            dgvRequests.DataBindingComplete += dgvRequests_DataBindingComplete;
            // 
            // pnlRequestsDivider
            // 
            pnlRequestsDivider.BackColor = Color.FromArgb(229, 231, 235);
            pnlRequestsDivider.Dock = DockStyle.Top;
            pnlRequestsDivider.Location = new Point(0, 75);
            pnlRequestsDivider.Margin = new Padding(3, 4, 3, 4);
            pnlRequestsDivider.Name = "pnlRequestsDivider";
            pnlRequestsDivider.Size = new Size(1244, 1);
            pnlRequestsDivider.TabIndex = 2;
            // 
            // pnlRequestsTop
            // 
            pnlRequestsTop.BackColor = Color.White;
            pnlRequestsTop.Controls.Add(lblRequestsHint);
            pnlRequestsTop.Controls.Add(pnlRequestsActions);
            pnlRequestsTop.Dock = DockStyle.Top;
            pnlRequestsTop.Location = new Point(0, 0);
            pnlRequestsTop.Margin = new Padding(3, 4, 3, 4);
            pnlRequestsTop.Name = "pnlRequestsTop";
            pnlRequestsTop.Size = new Size(1244, 75);
            pnlRequestsTop.TabIndex = 1;
            // 
            // lblRequestsHint
            // 
            lblRequestsHint.AutoSize = true;
            lblRequestsHint.Font = new Font("Segoe UI", 9F);
            lblRequestsHint.ForeColor = Color.FromArgb(107, 114, 128);
            lblRequestsHint.Location = new Point(16, 27);
            lblRequestsHint.Name = "lblRequestsHint";
            lblRequestsHint.Size = new Size(415, 20);
            lblRequestsHint.TabIndex = 0;
            lblRequestsHint.Text = "Select an approved requisition to reserve or issue stock items.";
            // 
            // pnlRequestsActions
            // 
            pnlRequestsActions.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pnlRequestsActions.AutoSize = true;
            pnlRequestsActions.Controls.Add(btnReserve);
            pnlRequestsActions.Controls.Add(btnIssue);
            pnlRequestsActions.Controls.Add(btnRefreshRequests);
            pnlRequestsActions.Location = new Point(842, 15);
            pnlRequestsActions.Margin = new Padding(3, 4, 3, 4);
            pnlRequestsActions.Name = "pnlRequestsActions";
            pnlRequestsActions.Size = new Size(389, 45);
            pnlRequestsActions.TabIndex = 1;
            pnlRequestsActions.WrapContents = false;
            // 
            // btnReserve
            // 
            btnReserve.BackColor = Color.White;
            btnReserve.Cursor = Cursors.Hand;
            btnReserve.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnReserve.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnReserve.FlatStyle = FlatStyle.Flat;
            btnReserve.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnReserve.ForeColor = Color.FromArgb(17, 24, 39);
            btnReserve.Location = new Point(0, 0);
            btnReserve.Margin = new Padding(0, 0, 9, 0);
            btnReserve.Name = "btnReserve";
            btnReserve.Size = new Size(135, 45);
            btnReserve.TabIndex = 0;
            btnReserve.Text = "Reserve stock";
            btnReserve.UseVisualStyleBackColor = false;
            btnReserve.Click += btnReserve_Click;
            // 
            // btnIssue
            // 
            btnIssue.BackColor = Color.FromArgb(17, 24, 39);
            btnIssue.Cursor = Cursors.Hand;
            btnIssue.FlatAppearance.BorderSize = 0;
            btnIssue.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 65, 81);
            btnIssue.FlatStyle = FlatStyle.Flat;
            btnIssue.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnIssue.ForeColor = Color.White;
            btnIssue.Location = new Point(144, 0);
            btnIssue.Margin = new Padding(0, 0, 9, 0);
            btnIssue.Name = "btnIssue";
            btnIssue.Size = new Size(121, 45);
            btnIssue.TabIndex = 1;
            btnIssue.Text = "Issue stock";
            btnIssue.UseVisualStyleBackColor = false;
            btnIssue.Click += btnIssue_Click;
            // 
            // btnRefreshRequests
            // 
            btnRefreshRequests.BackColor = Color.White;
            btnRefreshRequests.Cursor = Cursors.Hand;
            btnRefreshRequests.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnRefreshRequests.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnRefreshRequests.FlatStyle = FlatStyle.Flat;
            btnRefreshRequests.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRefreshRequests.ForeColor = Color.FromArgb(17, 24, 39);
            btnRefreshRequests.Location = new Point(274, 0);
            btnRefreshRequests.Margin = new Padding(0);
            btnRefreshRequests.Name = "btnRefreshRequests";
            btnRefreshRequests.Size = new Size(101, 45);
            btnRefreshRequests.TabIndex = 2;
            btnRefreshRequests.Text = "Refresh";
            btnRefreshRequests.UseVisualStyleBackColor = false;
            btnRefreshRequests.Click += btnRefresh_Click;
            // 
            // tabShortages
            // 
            tabShortages.BackColor = Color.White;
            tabShortages.Controls.Add(pnlShortagesGridWrap);
            tabShortages.Controls.Add(pnlShortagesDivider);
            tabShortages.Controls.Add(pnlShortagesTop);
            tabShortages.Location = new Point(4, 36);
            tabShortages.Margin = new Padding(3, 4, 3, 4);
            tabShortages.Name = "tabShortages";
            tabShortages.Size = new Size(1244, 629);
            tabShortages.TabIndex = 2;
            tabShortages.Text = "Shortages";
            // 
            // pnlShortagesGridWrap
            // 
            pnlShortagesGridWrap.BackColor = Color.White;
            pnlShortagesGridWrap.Controls.Add(dgvShortages);
            pnlShortagesGridWrap.Dock = DockStyle.Fill;
            pnlShortagesGridWrap.Location = new Point(0, 76);
            pnlShortagesGridWrap.Margin = new Padding(3, 4, 3, 4);
            pnlShortagesGridWrap.Name = "pnlShortagesGridWrap";
            pnlShortagesGridWrap.Padding = new Padding(14, 13, 14, 16);
            pnlShortagesGridWrap.Size = new Size(1244, 553);
            pnlShortagesGridWrap.TabIndex = 3;
            // 
            // dgvShortages
            // 
            dgvShortages.AllowUserToAddRows = false;
            dgvShortages.AllowUserToDeleteRows = false;
            dgvShortages.AllowUserToResizeRows = false;
            dataGridViewCellStyle7.BackColor = Color.FromArgb(252, 252, 253);
            dgvShortages.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            dgvShortages.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvShortages.BackgroundColor = Color.White;
            dgvShortages.BorderStyle = BorderStyle.None;
            dgvShortages.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvShortages.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle8.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            dataGridViewCellStyle8.ForeColor = Color.FromArgb(107, 114, 128);
            dataGridViewCellStyle8.Padding = new Padding(10, 0, 10, 0);
            dataGridViewCellStyle8.SelectionBackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle8.SelectionForeColor = Color.FromArgb(107, 114, 128);
            dgvShortages.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            dgvShortages.ColumnHeadersHeight = 38;
            dgvShortages.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = Color.White;
            dataGridViewCellStyle9.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle9.ForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle9.Padding = new Padding(10, 0, 10, 0);
            dataGridViewCellStyle9.SelectionBackColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle9.SelectionForeColor = Color.White;
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.False;
            dgvShortages.DefaultCellStyle = dataGridViewCellStyle9;
            dgvShortages.Dock = DockStyle.Fill;
            dgvShortages.EnableHeadersVisualStyles = false;
            dgvShortages.GridColor = Color.FromArgb(243, 244, 246);
            dgvShortages.Location = new Point(14, 13);
            dgvShortages.Margin = new Padding(3, 4, 3, 4);
            dgvShortages.MultiSelect = false;
            dgvShortages.Name = "dgvShortages";
            dgvShortages.ReadOnly = true;
            dgvShortages.RowHeadersVisible = false;
            dgvShortages.RowHeadersWidth = 51;
            dgvShortages.RowTemplate.Height = 36;
            dgvShortages.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvShortages.Size = new Size(1216, 524);
            dgvShortages.TabIndex = 0;
            dgvShortages.DataBindingComplete += dgvShortages_DataBindingComplete;
            // 
            // pnlShortagesDivider
            // 
            pnlShortagesDivider.BackColor = Color.FromArgb(229, 231, 235);
            pnlShortagesDivider.Dock = DockStyle.Top;
            pnlShortagesDivider.Location = new Point(0, 75);
            pnlShortagesDivider.Margin = new Padding(3, 4, 3, 4);
            pnlShortagesDivider.Name = "pnlShortagesDivider";
            pnlShortagesDivider.Size = new Size(1244, 1);
            pnlShortagesDivider.TabIndex = 2;
            // 
            // pnlShortagesTop
            // 
            pnlShortagesTop.BackColor = Color.White;
            pnlShortagesTop.Controls.Add(lblShortagesHint);
            pnlShortagesTop.Controls.Add(btnRefreshShortages);
            pnlShortagesTop.Dock = DockStyle.Top;
            pnlShortagesTop.Location = new Point(0, 0);
            pnlShortagesTop.Margin = new Padding(3, 4, 3, 4);
            pnlShortagesTop.Name = "pnlShortagesTop";
            pnlShortagesTop.Size = new Size(1244, 75);
            pnlShortagesTop.TabIndex = 1;
            // 
            // lblShortagesHint
            // 
            lblShortagesHint.AutoSize = true;
            lblShortagesHint.Font = new Font("Segoe UI", 9F);
            lblShortagesHint.ForeColor = Color.FromArgb(107, 114, 128);
            lblShortagesHint.Location = new Point(16, 27);
            lblShortagesHint.Name = "lblShortagesHint";
            lblShortagesHint.Size = new Size(439, 20);
            lblShortagesHint.TabIndex = 0;
            lblShortagesHint.Text = "Items below reorder thresholds or required by active requisitions.";
            // 
            // btnRefreshShortages
            // 
            btnRefreshShortages.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRefreshShortages.BackColor = Color.White;
            btnRefreshShortages.Cursor = Cursors.Hand;
            btnRefreshShortages.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnRefreshShortages.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnRefreshShortages.FlatStyle = FlatStyle.Flat;
            btnRefreshShortages.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRefreshShortages.ForeColor = Color.FromArgb(17, 24, 39);
            btnRefreshShortages.Location = new Point(1130, 15);
            btnRefreshShortages.Margin = new Padding(3, 4, 3, 4);
            btnRefreshShortages.Name = "btnRefreshShortages";
            btnRefreshShortages.Size = new Size(101, 45);
            btnRefreshShortages.TabIndex = 0;
            btnRefreshShortages.Text = "Refresh";
            btnRefreshShortages.UseVisualStyleBackColor = false;
            btnRefreshShortages.Click += btnRefresh_Click;
            // 
            // tabHistory
            // 
            tabHistory.BackColor = Color.White;
            tabHistory.Controls.Add(pnlHistoryGridWrap);
            tabHistory.Location = new Point(4, 36);
            tabHistory.Margin = new Padding(3, 4, 3, 4);
            tabHistory.Name = "tabHistory";
            tabHistory.Size = new Size(1244, 629);
            tabHistory.TabIndex = 3;
            tabHistory.Text = "History";
            // 
            // pnlHistoryGridWrap
            // 
            pnlHistoryGridWrap.BackColor = Color.White;
            pnlHistoryGridWrap.Controls.Add(dgvHistory);
            pnlHistoryGridWrap.Dock = DockStyle.Fill;
            pnlHistoryGridWrap.Location = new Point(0, 0);
            pnlHistoryGridWrap.Margin = new Padding(3, 4, 3, 4);
            pnlHistoryGridWrap.Name = "pnlHistoryGridWrap";
            pnlHistoryGridWrap.Padding = new Padding(14, 16, 14, 16);
            pnlHistoryGridWrap.Size = new Size(1244, 629);
            pnlHistoryGridWrap.TabIndex = 1;
            // 
            // dgvHistory
            // 
            dgvHistory.AllowUserToAddRows = false;
            dgvHistory.AllowUserToDeleteRows = false;
            dgvHistory.AllowUserToResizeRows = false;
            dataGridViewCellStyle10.BackColor = Color.FromArgb(252, 252, 253);
            dgvHistory.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle10;
            dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistory.BackgroundColor = Color.White;
            dgvHistory.BorderStyle = BorderStyle.None;
            dgvHistory.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvHistory.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle11.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle11.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            dataGridViewCellStyle11.ForeColor = Color.FromArgb(107, 114, 128);
            dataGridViewCellStyle11.Padding = new Padding(10, 0, 10, 0);
            dataGridViewCellStyle11.SelectionBackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle11.SelectionForeColor = Color.FromArgb(107, 114, 128);
            dgvHistory.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle11;
            dgvHistory.ColumnHeadersHeight = 38;
            dgvHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle12.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = Color.White;
            dataGridViewCellStyle12.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle12.ForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle12.Padding = new Padding(10, 0, 10, 0);
            dataGridViewCellStyle12.SelectionBackColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle12.SelectionForeColor = Color.White;
            dataGridViewCellStyle12.WrapMode = DataGridViewTriState.False;
            dgvHistory.DefaultCellStyle = dataGridViewCellStyle12;
            dgvHistory.Dock = DockStyle.Fill;
            dgvHistory.EnableHeadersVisualStyles = false;
            dgvHistory.GridColor = Color.FromArgb(243, 244, 246);
            dgvHistory.Location = new Point(14, 16);
            dgvHistory.Margin = new Padding(3, 4, 3, 4);
            dgvHistory.MultiSelect = false;
            dgvHistory.Name = "dgvHistory";
            dgvHistory.ReadOnly = true;
            dgvHistory.RowHeadersVisible = false;
            dgvHistory.RowHeadersWidth = 51;
            dgvHistory.RowTemplate.Height = 36;
            dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHistory.Size = new Size(1216, 597);
            dgvHistory.TabIndex = 0;
            dgvHistory.DataBindingComplete += dgvHistory_DataBindingComplete;
            // 
            // InventoryForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            ClientSize = new Size(1326, 853);
            Controls.Add(pnlMainCanvas);
            Controls.Add(pnlPageHeader);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(1186, 678);
            Name = "InventoryForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Sandria's Commissary — Inventory";
            Load += InventoryForm_Load;
            pnlPageHeader.ResumeLayout(false);
            pnlPageHeader.PerformLayout();
            pnlBrandBadge.ResumeLayout(false);
            pnlMainCanvas.ResumeLayout(false);
            pnlTabsCard.ResumeLayout(false);
            tabMain.ResumeLayout(false);
            tabStock.ResumeLayout(false);
            pnlStockGridWrap.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvStock).EndInit();
            pnlStockTop.ResumeLayout(false);
            pnlStockTop.PerformLayout();
            pnlStockActionGroup.ResumeLayout(false);
            pnlStockActionGroup.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            tabRequests.ResumeLayout(false);
            pnlRequestsGridWrap.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRequests).EndInit();
            pnlRequestsTop.ResumeLayout(false);
            pnlRequestsTop.PerformLayout();
            pnlRequestsActions.ResumeLayout(false);
            tabShortages.ResumeLayout(false);
            pnlShortagesGridWrap.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvShortages).EndInit();
            pnlShortagesTop.ResumeLayout(false);
            pnlShortagesTop.PerformLayout();
            tabHistory.ResumeLayout(false);
            pnlHistoryGridWrap.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHistory).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlPageHeader;
        private Panel pnlBrandBadge;
        private Label lblBrandInitials;
        private Label lblPageTitle;
        private Label lblPageSubtitle;
        private Panel pnlMainCanvas;
        private Panel pnlTabsCard;

        private TabControl tabMain;
        private TabPage tabStock;
        private Panel pnlStockTop;
        private TextBox txtSearch;
        private CheckBox chkLowOnly;
        private FlowLayoutPanel pnlStockActionGroup;
        private Label lblQuantity;
        private NumericUpDown nudQuantity;
        private TextBox txtRemarks;
        private Button btnAddItem;
        private Button btnReceive;
        private Button btnAdjust;
        private Button btnReorder;
        private Panel pnlStockDivider;
        private Panel pnlStockGridWrap;
        private DataGridView dgvStock;

        private TabPage tabRequests;
        private Panel pnlRequestsTop;
        private Label lblRequestsHint;
        private FlowLayoutPanel pnlRequestsActions;
        private Button btnReserve;
        private Button btnIssue;
        private Button btnRefreshRequests;
        private Panel pnlRequestsDivider;
        private Panel pnlRequestsGridWrap;
        private DataGridView dgvRequests;

        private TabPage tabShortages;
        private Panel pnlShortagesTop;
        private Label lblShortagesHint;
        private Button btnRefreshShortages;
        private Panel pnlShortagesDivider;
        private Panel pnlShortagesGridWrap;
        private DataGridView dgvShortages;

        private TabPage tabHistory;
        private Panel pnlHistoryGridWrap;
        private DataGridView dgvHistory;
    }
}