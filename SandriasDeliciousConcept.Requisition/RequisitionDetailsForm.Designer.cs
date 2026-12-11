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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            pnlTopHeader = new Panel();
            pnlBrandBadge = new Panel();
            lblBrandInitials = new Label();
            lblHeader = new Label();
            pnlBody = new Panel();
            pnlGridsCard = new Panel();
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
            pnlSummaryCard = new Panel();
            txtSummary = new TextBox();
            pnlButtons = new Panel();
            lblBudget = new Label();
            nudBudget = new NumericUpDown();
            btnApprove = new Button();
            btnReturn = new Button();
            btnClose = new Button();
            pnlTopHeader.SuspendLayout();
            pnlBrandBadge.SuspendLayout();
            pnlBody.SuspendLayout();
            pnlGridsCard.SuspendLayout();
            tlp.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDishes).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
            pnlSummaryCard.SuspendLayout();
            pnlButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudBudget).BeginInit();
            SuspendLayout();
            // 
            // pnlTopHeader
            // 
            pnlTopHeader.BackColor = Color.White;
            pnlTopHeader.Controls.Add(pnlBrandBadge);
            pnlTopHeader.Controls.Add(lblHeader);
            pnlTopHeader.Dock = DockStyle.Top;
            pnlTopHeader.Location = new Point(0, 0);
            pnlTopHeader.Margin = new Padding(3, 4, 3, 4);
            pnlTopHeader.Name = "pnlTopHeader";
            pnlTopHeader.Size = new Size(914, 91);
            pnlTopHeader.TabIndex = 0;
            // 
            // pnlBrandBadge
            // 
            pnlBrandBadge.BackColor = Color.FromArgb(17, 24, 39);
            pnlBrandBadge.Controls.Add(lblBrandInitials);
            pnlBrandBadge.Location = new Point(23, 19);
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
            // lblHeader
            // 
            lblHeader.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblHeader.ForeColor = Color.FromArgb(17, 24, 39);
            lblHeader.Location = new Point(80, 16);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(811, 59);
            lblHeader.TabIndex = 1;
            lblHeader.Text = "Requisition Details";
            lblHeader.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlBody
            // 
            pnlBody.BackColor = Color.FromArgb(243, 244, 246);
            pnlBody.Controls.Add(pnlGridsCard);
            pnlBody.Controls.Add(pnlSummaryCard);
            pnlBody.Dock = DockStyle.Fill;
            pnlBody.Location = new Point(0, 91);
            pnlBody.Margin = new Padding(3, 4, 3, 4);
            pnlBody.Name = "pnlBody";
            pnlBody.Padding = new Padding(23, 21, 23, 21);
            pnlBody.Size = new Size(914, 731);
            pnlBody.TabIndex = 1;
            // 
            // pnlGridsCard
            // 
            pnlGridsCard.BackColor = Color.White;
            pnlGridsCard.BorderStyle = BorderStyle.FixedSingle;
            pnlGridsCard.Controls.Add(tlp);
            pnlGridsCard.Dock = DockStyle.Fill;
            pnlGridsCard.Location = new Point(23, 191);
            pnlGridsCard.Margin = new Padding(3, 4, 3, 4);
            pnlGridsCard.Name = "pnlGridsCard";
            pnlGridsCard.Padding = new Padding(14, 11, 14, 16);
            pnlGridsCard.Size = new Size(868, 519);
            pnlGridsCard.TabIndex = 1;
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
            tlp.Location = new Point(14, 11);
            tlp.Margin = new Padding(3, 4, 3, 4);
            tlp.Name = "tlp";
            tlp.RowCount = 4;
            tlp.RowStyles.Add(new RowStyle());
            tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 38F));
            tlp.RowStyles.Add(new RowStyle());
            tlp.RowStyles.Add(new RowStyle(SizeType.Percent, 62F));
            tlp.Size = new Size(838, 490);
            tlp.TabIndex = 2;
            // 
            // lblDishes
            // 
            lblDishes.AutoSize = true;
            lblDishes.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblDishes.ForeColor = Color.FromArgb(17, 24, 39);
            lblDishes.Location = new Point(3, 0);
            lblDishes.Name = "lblDishes";
            lblDishes.Padding = new Padding(0, 5, 0, 8);
            lblDishes.Size = new Size(101, 34);
            lblDishes.TabIndex = 0;
            lblDishes.Text = "Main dishes";
            // 
            // dgvDishes
            // 
            dgvDishes.AllowUserToAddRows = false;
            dgvDishes.AllowUserToDeleteRows = false;
            dgvDishes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDishes.BackgroundColor = Color.White;
            dgvDishes.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvDishes.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(107, 114, 128);
            dataGridViewCellStyle1.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(107, 114, 128);
            dgvDishes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvDishes.ColumnHeadersHeight = 32;
            dgvDishes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDishes.Columns.AddRange(new DataGridViewColumn[] { colDish, colCategory, colPacks });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle2.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvDishes.DefaultCellStyle = dataGridViewCellStyle2;
            dgvDishes.Dock = DockStyle.Fill;
            dgvDishes.EnableHeadersVisualStyles = false;
            dgvDishes.GridColor = Color.FromArgb(243, 244, 246);
            dgvDishes.Location = new Point(3, 38);
            dgvDishes.Margin = new Padding(3, 4, 3, 4);
            dgvDishes.Name = "dgvDishes";
            dgvDishes.ReadOnly = true;
            dgvDishes.RowHeadersVisible = false;
            dgvDishes.RowHeadersWidth = 51;
            dgvDishes.RowTemplate.Height = 32;
            dgvDishes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDishes.Size = new Size(832, 149);
            dgvDishes.TabIndex = 1;
            // 
            // colDish
            // 
            colDish.FillWeight = 50F;
            colDish.HeaderText = "Dish";
            colDish.MinimumWidth = 6;
            colDish.Name = "colDish";
            colDish.ReadOnly = true;
            // 
            // colCategory
            // 
            colCategory.FillWeight = 30F;
            colCategory.HeaderText = "Category";
            colCategory.MinimumWidth = 6;
            colCategory.Name = "colCategory";
            colCategory.ReadOnly = true;
            // 
            // colPacks
            // 
            colPacks.FillWeight = 20F;
            colPacks.HeaderText = "Boxes";
            colPacks.MinimumWidth = 6;
            colPacks.Name = "colPacks";
            colPacks.ReadOnly = true;
            // 
            // lblItems
            // 
            lblItems.AutoSize = true;
            lblItems.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblItems.ForeColor = Color.FromArgb(17, 24, 39);
            lblItems.Location = new Point(3, 191);
            lblItems.Name = "lblItems";
            lblItems.Padding = new Padding(0, 13, 0, 8);
            lblItems.Size = new Size(258, 42);
            lblItems.TabIndex = 2;
            lblItems.Text = "Ingredients and supplies needed";
            // 
            // dgvItems
            // 
            dgvItems.AllowUserToAddRows = false;
            dgvItems.AllowUserToDeleteRows = false;
            dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvItems.BackgroundColor = Color.White;
            dgvItems.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvItems.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(107, 114, 128);
            dataGridViewCellStyle3.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(107, 114, 128);
            dgvItems.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvItems.ColumnHeadersHeight = 32;
            dgvItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvItems.Columns.AddRange(new DataGridViewColumn[] { colItem, colUnit, colQuantity, colNotes });
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.White;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle4.Padding = new Padding(8, 0, 8, 0);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(17, 24, 39);
            dataGridViewCellStyle4.SelectionForeColor = Color.White;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgvItems.DefaultCellStyle = dataGridViewCellStyle4;
            dgvItems.Dock = DockStyle.Fill;
            dgvItems.EnableHeadersVisualStyles = false;
            dgvItems.GridColor = Color.FromArgb(243, 244, 246);
            dgvItems.Location = new Point(3, 237);
            dgvItems.Margin = new Padding(3, 4, 3, 4);
            dgvItems.Name = "dgvItems";
            dgvItems.ReadOnly = true;
            dgvItems.RowHeadersVisible = false;
            dgvItems.RowHeadersWidth = 51;
            dgvItems.RowTemplate.Height = 32;
            dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvItems.Size = new Size(832, 249);
            dgvItems.TabIndex = 3;
            // 
            // colItem
            // 
            colItem.FillWeight = 40F;
            colItem.HeaderText = "Item";
            colItem.MinimumWidth = 6;
            colItem.Name = "colItem";
            colItem.ReadOnly = true;
            // 
            // colUnit
            // 
            colUnit.FillWeight = 12F;
            colUnit.HeaderText = "Unit";
            colUnit.MinimumWidth = 6;
            colUnit.Name = "colUnit";
            colUnit.ReadOnly = true;
            // 
            // colQuantity
            // 
            colQuantity.FillWeight = 18F;
            colQuantity.HeaderText = "Quantity";
            colQuantity.MinimumWidth = 6;
            colQuantity.Name = "colQuantity";
            colQuantity.ReadOnly = true;
            // 
            // colNotes
            // 
            colNotes.FillWeight = 30F;
            colNotes.HeaderText = "For dish / notes";
            colNotes.MinimumWidth = 6;
            colNotes.Name = "colNotes";
            colNotes.ReadOnly = true;
            // 
            // pnlSummaryCard
            // 
            pnlSummaryCard.BackColor = Color.White;
            pnlSummaryCard.BorderStyle = BorderStyle.FixedSingle;
            pnlSummaryCard.Controls.Add(txtSummary);
            pnlSummaryCard.Dock = DockStyle.Top;
            pnlSummaryCard.Location = new Point(23, 21);
            pnlSummaryCard.Margin = new Padding(3, 4, 3, 4);
            pnlSummaryCard.Name = "pnlSummaryCard";
            pnlSummaryCard.Padding = new Padding(16, 13, 16, 13);
            pnlSummaryCard.Size = new Size(868, 170);
            pnlSummaryCard.TabIndex = 0;
            // 
            // txtSummary
            // 
            txtSummary.BackColor = Color.White;
            txtSummary.BorderStyle = BorderStyle.None;
            txtSummary.Dock = DockStyle.Fill;
            txtSummary.Font = new Font("Segoe UI", 9.5F);
            txtSummary.ForeColor = Color.FromArgb(31, 41, 55);
            txtSummary.Location = new Point(16, 13);
            txtSummary.Margin = new Padding(3, 4, 3, 4);
            txtSummary.Multiline = true;
            txtSummary.Name = "txtSummary";
            txtSummary.ReadOnly = true;
            txtSummary.ScrollBars = ScrollBars.Vertical;
            txtSummary.Size = new Size(834, 142);
            txtSummary.TabIndex = 1;
            // 
            // pnlButtons
            // 
            pnlButtons.BackColor = Color.White;
            pnlButtons.Controls.Add(lblBudget);
            pnlButtons.Controls.Add(nudBudget);
            pnlButtons.Controls.Add(btnApprove);
            pnlButtons.Controls.Add(btnReturn);
            pnlButtons.Controls.Add(btnClose);
            pnlButtons.Dock = DockStyle.Bottom;
            pnlButtons.Location = new Point(0, 822);
            pnlButtons.Margin = new Padding(3, 4, 3, 4);
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(914, 85);
            pnlButtons.TabIndex = 2;
            // 
            // lblBudget
            // 
            lblBudget.AutoSize = true;
            lblBudget.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblBudget.ForeColor = Color.FromArgb(31, 41, 55);
            lblBudget.Location = new Point(23, 32);
            lblBudget.Name = "lblBudget";
            lblBudget.Size = new Size(162, 20);
            lblBudget.TabIndex = 0;
            lblBudget.Text = "Approved budget (₱):";
            // 
            // nudBudget
            // 
            nudBudget.BackColor = Color.FromArgb(249, 250, 251);
            nudBudget.BorderStyle = BorderStyle.FixedSingle;
            nudBudget.DecimalPlaces = 2;
            nudBudget.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            nudBudget.Location = new Point(191, 28);
            nudBudget.Margin = new Padding(3, 4, 3, 4);
            nudBudget.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            nudBudget.Name = "nudBudget";
            nudBudget.Size = new Size(171, 30);
            nudBudget.TabIndex = 1;
            nudBudget.ThousandsSeparator = true;
            // 
            // btnApprove
            // 
            btnApprove.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnApprove.BackColor = Color.FromArgb(17, 24, 39);
            btnApprove.Cursor = Cursors.Hand;
            btnApprove.FlatAppearance.BorderSize = 0;
            btnApprove.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 65, 81);
            btnApprove.FlatStyle = FlatStyle.Flat;
            btnApprove.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnApprove.ForeColor = Color.White;
            btnApprove.Location = new Point(565, 19);
            btnApprove.Margin = new Padding(3, 4, 3, 4);
            btnApprove.Name = "btnApprove";
            btnApprove.Size = new Size(114, 48);
            btnApprove.TabIndex = 2;
            btnApprove.Text = "Approve";
            btnApprove.UseVisualStyleBackColor = false;
            btnApprove.Click += btnApprove_Click;
            // 
            // btnReturn
            // 
            btnReturn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnReturn.BackColor = Color.White;
            btnReturn.Cursor = Cursors.Hand;
            btnReturn.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnReturn.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnReturn.FlatStyle = FlatStyle.Flat;
            btnReturn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnReturn.ForeColor = Color.FromArgb(17, 24, 39);
            btnReturn.Location = new Point(690, 19);
            btnReturn.Margin = new Padding(3, 4, 3, 4);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(101, 48);
            btnReturn.TabIndex = 3;
            btnReturn.Text = "Return";
            btnReturn.UseVisualStyleBackColor = false;
            btnReturn.Click += btnReturn_Click;
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.BackColor = Color.White;
            btnClose.Cursor = Cursors.Hand;
            btnClose.DialogResult = DialogResult.Cancel;
            btnClose.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnClose.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnClose.ForeColor = Color.FromArgb(75, 85, 99);
            btnClose.Location = new Point(802, 19);
            btnClose.Margin = new Padding(3, 4, 3, 4);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(89, 48);
            btnClose.TabIndex = 4;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            // 
            // RequisitionDetailsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            CancelButton = btnClose;
            ClientSize = new Size(914, 907);
            Controls.Add(pnlBody);
            Controls.Add(pnlTopHeader);
            Controls.Add(pnlButtons);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(775, 678);
            Name = "RequisitionDetailsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Sandria's Commissary — Requisition Details";
            pnlTopHeader.ResumeLayout(false);
            pnlBrandBadge.ResumeLayout(false);
            pnlBody.ResumeLayout(false);
            pnlGridsCard.ResumeLayout(false);
            tlp.ResumeLayout(false);
            tlp.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDishes).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
            pnlSummaryCard.ResumeLayout(false);
            pnlSummaryCard.PerformLayout();
            pnlButtons.ResumeLayout(false);
            pnlButtons.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudBudget).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTopHeader;
        private Panel pnlBrandBadge;
        private Label lblBrandInitials;
        private Label lblHeader;
        private Panel pnlBody;
        private Panel pnlSummaryCard;
        private TextBox txtSummary;
        private Panel pnlGridsCard;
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