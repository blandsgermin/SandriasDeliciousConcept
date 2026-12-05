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
            tabMain = new TabControl();
            tabStock = new TabPage();
            dgvStock = new DataGridView();
            pnlStockTop = new FlowLayoutPanel();
            txtSearch = new TextBox();
            chkLowOnly = new CheckBox();
            lblQuantity = new Label();
            nudQuantity = new NumericUpDown();
            txtRemarks = new TextBox();
            btnReceive = new Button();
            btnAdjust = new Button();
            btnReorder = new Button();
            tabRequests = new TabPage();
            dgvRequests = new DataGridView();
            pnlRequestsTop = new FlowLayoutPanel();
            btnReserve = new Button();
            btnIssue = new Button();
            btnRefreshRequests = new Button();
            tabShortages = new TabPage();
            dgvShortages = new DataGridView();
            pnlShortagesTop = new FlowLayoutPanel();
            btnRefreshShortages = new Button();
            tabHistory = new TabPage();
            dgvHistory = new DataGridView();
            tabMain.SuspendLayout();
            tabStock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStock).BeginInit();
            pnlStockTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            tabRequests.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRequests).BeginInit();
            pnlRequestsTop.SuspendLayout();
            tabShortages.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvShortages).BeginInit();
            pnlShortagesTop.SuspendLayout();
            tabHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).BeginInit();
            SuspendLayout();
            // 
            // tabMain
            // 
            tabMain.Controls.Add(tabStock);
            tabMain.Controls.Add(tabRequests);
            tabMain.Controls.Add(tabShortages);
            tabMain.Controls.Add(tabHistory);
            tabMain.Dock = DockStyle.Fill;
            tabMain.Location = new Point(0, 0);
            tabMain.Name = "tabMain";
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(1000, 600);
            tabMain.TabIndex = 0;
            // 
            // tabStock
            // 
            tabStock.Controls.Add(dgvStock);
            tabStock.Controls.Add(pnlStockTop);
            tabStock.Name = "tabStock";
            tabStock.TabIndex = 0;
            tabStock.Text = "Stock";
            tabStock.UseVisualStyleBackColor = true;
            // 
            // dgvStock
            // 
            dgvStock.AllowUserToAddRows = false;
            dgvStock.AllowUserToDeleteRows = false;
            dgvStock.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStock.Dock = DockStyle.Fill;
            dgvStock.MultiSelect = false;
            dgvStock.Name = "dgvStock";
            dgvStock.ReadOnly = true;
            dgvStock.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStock.TabIndex = 0;
            dgvStock.DataBindingComplete += dgvStock_DataBindingComplete;
            // 
            // pnlStockTop
            // 
            pnlStockTop.AutoSize = true;
            pnlStockTop.Controls.Add(txtSearch);
            pnlStockTop.Controls.Add(chkLowOnly);
            pnlStockTop.Controls.Add(lblQuantity);
            pnlStockTop.Controls.Add(nudQuantity);
            pnlStockTop.Controls.Add(txtRemarks);
            pnlStockTop.Controls.Add(btnReceive);
            pnlStockTop.Controls.Add(btnAdjust);
            pnlStockTop.Controls.Add(btnReorder);
            pnlStockTop.Dock = DockStyle.Top;
            pnlStockTop.Name = "pnlStockTop";
            pnlStockTop.Padding = new Padding(8);
            pnlStockTop.TabIndex = 1;
            // 
            // txtSearch
            // 
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search item";
            txtSearch.Size = new Size(160, 23);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // chkLowOnly
            // 
            chkLowOnly.AutoSize = true;
            chkLowOnly.Name = "chkLowOnly";
            chkLowOnly.TabIndex = 1;
            chkLowOnly.Text = "Low stock only";
            chkLowOnly.UseVisualStyleBackColor = true;
            chkLowOnly.CheckedChanged += chkLowOnly_CheckedChanged;
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Margin = new Padding(16, 8, 4, 0);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.TabIndex = 2;
            lblQuantity.Text = "Quantity:";
            // 
            // nudQuantity
            // 
            nudQuantity.DecimalPlaces = 2;
            nudQuantity.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudQuantity.Name = "nudQuantity";
            nudQuantity.Size = new Size(90, 23);
            nudQuantity.TabIndex = 3;
            // 
            // txtRemarks
            // 
            txtRemarks.Name = "txtRemarks";
            txtRemarks.PlaceholderText = "Remarks / reason";
            txtRemarks.Size = new Size(200, 23);
            txtRemarks.TabIndex = 4;
            // 
            // btnReceive
            // 
            btnReceive.AutoSize = true;
            btnReceive.Name = "btnReceive";
            btnReceive.TabIndex = 5;
            btnReceive.Text = "Receive";
            btnReceive.UseVisualStyleBackColor = true;
            btnReceive.Click += btnReceive_Click;
            // 
            // btnAdjust
            // 
            btnAdjust.AutoSize = true;
            btnAdjust.Name = "btnAdjust";
            btnAdjust.TabIndex = 6;
            btnAdjust.Text = "Set counted stock";
            btnAdjust.UseVisualStyleBackColor = true;
            btnAdjust.Click += btnAdjust_Click;
            // 
            // btnReorder
            // 
            btnReorder.AutoSize = true;
            btnReorder.Name = "btnReorder";
            btnReorder.TabIndex = 7;
            btnReorder.Text = "Set reorder level";
            btnReorder.UseVisualStyleBackColor = true;
            btnReorder.Click += btnReorder_Click;
            // 
            // tabRequests
            // 
            tabRequests.Controls.Add(dgvRequests);
            tabRequests.Controls.Add(pnlRequestsTop);
            tabRequests.Name = "tabRequests";
            tabRequests.TabIndex = 1;
            tabRequests.Text = "Requisitions";
            tabRequests.UseVisualStyleBackColor = true;
            // 
            // dgvRequests
            // 
            dgvRequests.AllowUserToAddRows = false;
            dgvRequests.AllowUserToDeleteRows = false;
            dgvRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRequests.Dock = DockStyle.Fill;
            dgvRequests.MultiSelect = false;
            dgvRequests.Name = "dgvRequests";
            dgvRequests.ReadOnly = true;
            dgvRequests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRequests.TabIndex = 0;
            dgvRequests.DataBindingComplete += dgvRequests_DataBindingComplete;
            // 
            // pnlRequestsTop
            // 
            pnlRequestsTop.AutoSize = true;
            pnlRequestsTop.Controls.Add(btnReserve);
            pnlRequestsTop.Controls.Add(btnIssue);
            pnlRequestsTop.Controls.Add(btnRefreshRequests);
            pnlRequestsTop.Dock = DockStyle.Top;
            pnlRequestsTop.Name = "pnlRequestsTop";
            pnlRequestsTop.Padding = new Padding(8);
            pnlRequestsTop.TabIndex = 1;
            // 
            // btnReserve
            // 
            btnReserve.AutoSize = true;
            btnReserve.Name = "btnReserve";
            btnReserve.TabIndex = 0;
            btnReserve.Text = "Reserve stock";
            btnReserve.UseVisualStyleBackColor = true;
            btnReserve.Click += btnReserve_Click;
            // 
            // btnIssue
            // 
            btnIssue.AutoSize = true;
            btnIssue.Name = "btnIssue";
            btnIssue.TabIndex = 1;
            btnIssue.Text = "Issue stock";
            btnIssue.UseVisualStyleBackColor = true;
            btnIssue.Click += btnIssue_Click;
            // 
            // btnRefreshRequests
            // 
            btnRefreshRequests.AutoSize = true;
            btnRefreshRequests.Name = "btnRefreshRequests";
            btnRefreshRequests.TabIndex = 2;
            btnRefreshRequests.Text = "Refresh";
            btnRefreshRequests.UseVisualStyleBackColor = true;
            btnRefreshRequests.Click += btnRefresh_Click;
            // 
            // tabShortages
            // 
            tabShortages.Controls.Add(dgvShortages);
            tabShortages.Controls.Add(pnlShortagesTop);
            tabShortages.Name = "tabShortages";
            tabShortages.TabIndex = 2;
            tabShortages.Text = "Shortages";
            tabShortages.UseVisualStyleBackColor = true;
            // 
            // dgvShortages
            // 
            dgvShortages.AllowUserToAddRows = false;
            dgvShortages.AllowUserToDeleteRows = false;
            dgvShortages.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvShortages.Dock = DockStyle.Fill;
            dgvShortages.MultiSelect = false;
            dgvShortages.Name = "dgvShortages";
            dgvShortages.ReadOnly = true;
            dgvShortages.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvShortages.TabIndex = 0;
            dgvShortages.DataBindingComplete += dgvShortages_DataBindingComplete;
            // 
            // pnlShortagesTop
            // 
            pnlShortagesTop.AutoSize = true;
            pnlShortagesTop.Controls.Add(btnRefreshShortages);
            pnlShortagesTop.Dock = DockStyle.Top;
            pnlShortagesTop.Name = "pnlShortagesTop";
            pnlShortagesTop.Padding = new Padding(8);
            pnlShortagesTop.TabIndex = 1;
            // 
            // btnRefreshShortages
            // 
            btnRefreshShortages.AutoSize = true;
            btnRefreshShortages.Name = "btnRefreshShortages";
            btnRefreshShortages.TabIndex = 0;
            btnRefreshShortages.Text = "Refresh";
            btnRefreshShortages.UseVisualStyleBackColor = true;
            btnRefreshShortages.Click += btnRefresh_Click;
            // 
            // tabHistory
            // 
            tabHistory.Controls.Add(dgvHistory);
            tabHistory.Name = "tabHistory";
            tabHistory.TabIndex = 3;
            tabHistory.Text = "History";
            tabHistory.UseVisualStyleBackColor = true;
            // 
            // dgvHistory
            // 
            dgvHistory.AllowUserToAddRows = false;
            dgvHistory.AllowUserToDeleteRows = false;
            dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistory.Dock = DockStyle.Fill;
            dgvHistory.MultiSelect = false;
            dgvHistory.Name = "dgvHistory";
            dgvHistory.ReadOnly = true;
            dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHistory.TabIndex = 0;
            dgvHistory.DataBindingComplete += dgvHistory_DataBindingComplete;
            // 
            // InventoryForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1000, 600);
            Controls.Add(tabMain);
            Name = "InventoryForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Inventory";
            Load += InventoryForm_Load;
            tabMain.ResumeLayout(false);
            tabStock.ResumeLayout(false);
            tabStock.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStock).EndInit();
            pnlStockTop.ResumeLayout(false);
            pnlStockTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            tabRequests.ResumeLayout(false);
            tabRequests.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRequests).EndInit();
            pnlRequestsTop.ResumeLayout(false);
            pnlRequestsTop.PerformLayout();
            tabShortages.ResumeLayout(false);
            tabShortages.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvShortages).EndInit();
            pnlShortagesTop.ResumeLayout(false);
            pnlShortagesTop.PerformLayout();
            tabHistory.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHistory).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabMain;
        private TabPage tabStock;
        private DataGridView dgvStock;
        private FlowLayoutPanel pnlStockTop;
        private TextBox txtSearch;
        private CheckBox chkLowOnly;
        private Label lblQuantity;
        private NumericUpDown nudQuantity;
        private TextBox txtRemarks;
        private Button btnReceive;
        private Button btnAdjust;
        private Button btnReorder;
        private TabPage tabRequests;
        private DataGridView dgvRequests;
        private FlowLayoutPanel pnlRequestsTop;
        private Button btnReserve;
        private Button btnIssue;
        private Button btnRefreshRequests;
        private TabPage tabShortages;
        private DataGridView dgvShortages;
        private FlowLayoutPanel pnlShortagesTop;
        private Button btnRefreshShortages;
        private TabPage tabHistory;
        private DataGridView dgvHistory;
    }
}