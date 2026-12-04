#nullable disable
namespace SandriasDeliciousConcept.Requisition
{
    partial class RequisitionDetailsForm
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
            lblHeader = new Label();
            txtSummary = new TextBox();
            tlp = new TableLayoutPanel();
            lblDishes = new Label();
            dgvDishes = new DataGridView();
            colDish = new DataGridViewTextBoxColumn();
            colCategory = new DataGridViewTextBoxColumn();
            colPacks = new DataGridViewTextBoxColumn();
            lblItems = new Label();
            dgvItems = new DataGridView();
            colItem = new DataGridViewTextBoxColumn();
            colUnit = new DataGridViewTextBoxColumn();
            colQuantity = new DataGridViewTextBoxColumn();
            colNotes = new DataGridViewTextBoxColumn();
            pnlButtons = new Panel();
            lblBudget = new Label();
            nudBudget = new NumericUpDown();
            btnApprove = new Button();
            btnReturn = new Button();
            btnClose = new Button();
            tlp.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDishes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
            pnlButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudBudget).BeginInit();
            SuspendLayout();
            // 
            // lblHeader
            // 
            lblHeader.Dock = DockStyle.Top;
            lblHeader.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblHeader.Name = "lblHeader";
            lblHeader.Padding = new Padding(12, 0, 0, 0);
            lblHeader.Size = new Size(720, 40);
            lblHeader.TabIndex = 0;
            lblHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtSummary
            // 
            txtSummary.BackColor = SystemColors.Control;
            txtSummary.BorderStyle = BorderStyle.None;
            txtSummary.Dock = DockStyle.Top;
            txtSummary.Multiline = true;
            txtSummary.Name = "txtSummary";
            txtSummary.ReadOnly = true;
            txtSummary.ScrollBars = ScrollBars.Vertical;
            txtSummary.Size = new Size(720, 125);
            txtSummary.TabIndex = 1;
            // 
            // tlp
            // 
            tlp.ColumnCount = 1;
            tlp.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlp.Controls.Add(lblDishes, 0, 0);
            tlp.Controls.Add(dgvDishes, 0, 1);
            tlp.Controls.Add(lblItems, 0, 2);
            tlp.Controls.Add(dgvItems, 0, 3);
            tlp.Dock = DockStyle.Fill;
            tlp.Name = "tlp";
            tlp.Padding = new Padding(12, 4, 12, 4);
            tlp.RowCount = 4;
            tlp.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 35F));
            tlp.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 65F));
            tlp.TabIndex = 2;
            // 
            // lblDishes
            // 
            lblDishes.AutoSize = true;
            lblDishes.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDishes.Name = "lblDishes";
            lblDishes.Padding = new Padding(0, 6, 0, 4);
            lblDishes.TabIndex = 0;
            lblDishes.Text = "Main dishes";
            // 
            // dgvDishes
            // 
            dgvDishes.AllowUserToAddRows = false;
            dgvDishes.AllowUserToDeleteRows = false;
            dgvDishes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDishes.Columns.AddRange(new DataGridViewColumn[] { colDish, colCategory, colPacks });
            dgvDishes.Dock = DockStyle.Fill;
            dgvDishes.Name = "dgvDishes";
            dgvDishes.ReadOnly = true;
            dgvDishes.RowHeadersVisible = false;
            dgvDishes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDishes.TabIndex = 1;
            // 
            // colDish
            // 
            colDish.FillWeight = 50F;
            colDish.HeaderText = "Dish";
            colDish.Name = "colDish";
            // 
            // colCategory
            // 
            colCategory.FillWeight = 30F;
            colCategory.HeaderText = "Category";
            colCategory.Name = "colCategory";
            // 
            // colPacks
            // 
            colPacks.FillWeight = 20F;
            colPacks.HeaderText = "Boxes";
            colPacks.Name = "colPacks";
            // 
            // lblItems
            // 
            lblItems.AutoSize = true;
            lblItems.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblItems.Name = "lblItems";
            lblItems.Padding = new Padding(0, 6, 0, 4);
            lblItems.TabIndex = 2;
            lblItems.Text = "Ingredients and supplies needed";
            // 
            // dgvItems
            // 
            dgvItems.AllowUserToAddRows = false;
            dgvItems.AllowUserToDeleteRows = false;
            dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvItems.Columns.AddRange(new DataGridViewColumn[] { colItem, colUnit, colQuantity, colNotes });
            dgvItems.Dock = DockStyle.Fill;
            dgvItems.Name = "dgvItems";
            dgvItems.ReadOnly = true;
            dgvItems.RowHeadersVisible = false;
            dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvItems.TabIndex = 3;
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
            // pnlButtons
            // 
            pnlButtons.Controls.Add(lblBudget);
            pnlButtons.Controls.Add(nudBudget);
            pnlButtons.Controls.Add(btnApprove);
            pnlButtons.Controls.Add(btnReturn);
            pnlButtons.Controls.Add(btnClose);
            pnlButtons.Dock = DockStyle.Bottom;
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(720, 56);
            pnlButtons.TabIndex = 3;
            // 
            // lblBudget
            // 
            lblBudget.AutoSize = true;
            lblBudget.Location = new Point(12, 20);
            lblBudget.Name = "lblBudget";
            lblBudget.TabIndex = 0;
            lblBudget.Text = "Approved budget (\u20b1):";
            // 
            // nudBudget
            // 
            nudBudget.DecimalPlaces = 2;
            nudBudget.Location = new Point(150, 16);
            nudBudget.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            nudBudget.Name = "nudBudget";
            nudBudget.Size = new Size(130, 23);
            nudBudget.TabIndex = 1;
            nudBudget.ThousandsSeparator = true;
            // 
            // btnApprove
            // 
            btnApprove.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnApprove.Location = new Point(450, 12);
            btnApprove.Name = "btnApprove";
            btnApprove.Size = new Size(90, 32);
            btnApprove.TabIndex = 2;
            btnApprove.Text = "Approve";
            btnApprove.UseVisualStyleBackColor = true;
            btnApprove.Click += btnApprove_Click;
            // 
            // btnReturn
            // 
            btnReturn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnReturn.Location = new Point(550, 12);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(80, 32);
            btnReturn.TabIndex = 3;
            btnReturn.Text = "Return";
            btnReturn.UseVisualStyleBackColor = true;
            btnReturn.Click += btnReturn_Click;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.Location = new Point(640, 12);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(70, 32);
            btnClose.TabIndex = 4;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            // 
            // RequisitionDetailsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnClose;
            ClientSize = new Size(720, 640);
            Controls.Add(tlp);
            Controls.Add(txtSummary);
            Controls.Add(lblHeader);
            Controls.Add(pnlButtons);
            MinimumSize = new Size(600, 480);
            Name = "RequisitionDetailsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Requisition details";
            tlp.ResumeLayout(false);
            tlp.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDishes).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
            pnlButtons.ResumeLayout(false);
            pnlButtons.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudBudget).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblHeader;
        private TextBox txtSummary;
        private TableLayoutPanel tlp;
        private Label lblDishes;
        private DataGridView dgvDishes;
        private DataGridViewTextBoxColumn colDish;
        private DataGridViewTextBoxColumn colCategory;
        private DataGridViewTextBoxColumn colPacks;
        private Label lblItems;
        private DataGridView dgvItems;
        private DataGridViewTextBoxColumn colItem;
        private DataGridViewTextBoxColumn colUnit;
        private DataGridViewTextBoxColumn colQuantity;
        private DataGridViewTextBoxColumn colNotes;
        private Panel pnlButtons;
        private Label lblBudget;
        private NumericUpDown nudBudget;
        private Button btnApprove;
        private Button btnReturn;
        private Button btnClose;
    }
}