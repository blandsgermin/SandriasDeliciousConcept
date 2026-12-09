#nullable disable
namespace SandriasDeliciousConcept.Requisition
{
    partial class NewItemForm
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
            pnlCard = new Panel();
            lblName = new Label();
            txtItemName = new TextBox();
            lblUnit = new Label();
            cboUnit = new ComboBox();
            btnOk = new Button();
            btnCancel = new Button();
            pnlCard.SuspendLayout();
            SuspendLayout();

            // 
            // pnlCard
            // 
            pnlCard.BackColor = Color.White;
            pnlCard.BorderStyle = BorderStyle.FixedSingle;
            pnlCard.Controls.Add(lblName);
            pnlCard.Controls.Add(txtItemName);
            pnlCard.Controls.Add(lblUnit);
            pnlCard.Controls.Add(cboUnit);
            pnlCard.Controls.Add(btnOk);
            pnlCard.Controls.Add(btnCancel);
            pnlCard.Location = new Point(16, 16);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(388, 206);
            pnlCard.TabIndex = 0;

            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblName.ForeColor = Color.FromArgb(31, 41, 55);
            lblName.Location = new Point(20, 20);
            lblName.Name = "lblName";
            lblName.Size = new Size(69, 15);
            lblName.TabIndex = 0;
            lblName.Text = "Item name";

            // 
            // txtItemName
            // 
            txtItemName.BackColor = Color.FromArgb(249, 250, 251);
            txtItemName.BorderStyle = BorderStyle.FixedSingle;
            txtItemName.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            txtItemName.ForeColor = Color.FromArgb(17, 24, 39);
            txtItemName.Location = new Point(20, 41);
            txtItemName.Name = "txtItemName";
            txtItemName.Size = new Size(346, 25);
            txtItemName.TabIndex = 1;

            // 
            // lblUnit
            // 
            lblUnit.AutoSize = true;
            lblUnit.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUnit.ForeColor = Color.FromArgb(31, 41, 55);
            lblUnit.Location = new Point(20, 80);
            lblUnit.Name = "lblUnit";
            lblUnit.Size = new Size(31, 15);
            lblUnit.TabIndex = 2;
            lblUnit.Text = "Unit";

            // 
            // cboUnit
            // 
            cboUnit.BackColor = Color.FromArgb(249, 250, 251);
            cboUnit.DropDownStyle = ComboBoxStyle.DropDownList;
            cboUnit.FlatStyle = FlatStyle.Flat;
            cboUnit.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            cboUnit.ForeColor = Color.FromArgb(17, 24, 39);
            cboUnit.Location = new Point(20, 101);
            cboUnit.Name = "cboUnit";
            cboUnit.Size = new Size(180, 25);
            cboUnit.TabIndex = 3;

            // 
            // btnOk
            // 
            btnOk.BackColor = Color.FromArgb(17, 24, 39);
            btnOk.Cursor = Cursors.Hand;
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 65, 81);
            btnOk.FlatStyle = FlatStyle.Flat;
            btnOk.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnOk.ForeColor = Color.White;
            btnOk.Location = new Point(182, 148);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(96, 36);
            btnOk.TabIndex = 4;
            btnOk.Text = "Add item";
            btnOk.UseVisualStyleBackColor = false;
            btnOk.Click += btnOk_Click;

            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.White;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(209, 213, 219);
            btnCancel.FlatAppearance.BorderSize = 1;
            btnCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 231, 235);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(55, 65, 81);
            btnCancel.Location = new Point(284, 148);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(82, 36);
            btnCancel.TabIndex = 5;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;

            // 
            // NewItemForm
            // 
            AcceptButton = btnOk;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            CancelButton = btnCancel;
            ClientSize = new Size(420, 238);
            Controls.Add(pnlCard);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "NewItemForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Sandria's Commissary — New Item";
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCard;
        private Label lblName;
        private TextBox txtItemName;
        private Label lblUnit;
        private ComboBox cboUnit;
        private Button btnOk;
        private Button btnCancel;
    }
}