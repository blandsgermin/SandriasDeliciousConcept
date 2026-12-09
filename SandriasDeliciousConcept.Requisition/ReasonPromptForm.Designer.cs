#nullable disable
namespace SandriasDeliciousConcept.Requisition
{
    partial class ReasonPromptForm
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
            lblPrompt = new Label();
            txtReason = new TextBox();
            btnOk = new Button();
            btnCancel = new Button();
            pnlCard.SuspendLayout();
            SuspendLayout();

            // 
            // pnlCard
            // 
            pnlCard.BackColor = Color.White;
            pnlCard.BorderStyle = BorderStyle.FixedSingle;
            pnlCard.Controls.Add(lblPrompt);
            pnlCard.Controls.Add(txtReason);
            pnlCard.Controls.Add(btnOk);
            pnlCard.Controls.Add(btnCancel);
            pnlCard.Location = new Point(16, 16);
            pnlCard.Name = "pnlCard";
            pnlCard.Size = new Size(408, 156);
            pnlCard.TabIndex = 0;

            // 
            // lblPrompt
            // 
            lblPrompt.AutoSize = true;
            lblPrompt.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblPrompt.ForeColor = Color.FromArgb(17, 24, 39);
            lblPrompt.Location = new Point(20, 20);
            lblPrompt.Name = "lblPrompt";
            lblPrompt.Size = new Size(55, 17);
            lblPrompt.TabIndex = 0;
            lblPrompt.Text = "Reason:";

            // 
            // txtReason
            // 
            txtReason.BackColor = Color.FromArgb(249, 250, 251);
            txtReason.BorderStyle = BorderStyle.FixedSingle;
            txtReason.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            txtReason.ForeColor = Color.FromArgb(17, 24, 39);
            txtReason.Location = new Point(20, 46);
            txtReason.Name = "txtReason";
            txtReason.Size = new Size(366, 25);
            txtReason.TabIndex = 1;

            // 
            // btnOk
            // 
            btnOk.BackColor = Color.FromArgb(17, 24, 39);
            btnOk.Cursor = Cursors.Hand;
            btnOk.DialogResult = DialogResult.OK;
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.FlatAppearance.MouseOverBackColor = Color.FromArgb(55, 65, 81);
            btnOk.FlatStyle = FlatStyle.Flat;
            btnOk.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnOk.ForeColor = Color.White;
            btnOk.Location = new Point(214, 96);
            btnOk.Name = "btnOk";
            btnOk.Size = new Size(84, 34);
            btnOk.TabIndex = 2;
            btnOk.Text = "OK";
            btnOk.UseVisualStyleBackColor = false;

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
            btnCancel.Location = new Point(304, 96);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(82, 34);
            btnCancel.TabIndex = 3;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;

            // 
            // ReasonPromptForm
            // 
            AcceptButton = btnOk;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            CancelButton = btnCancel;
            ClientSize = new Size(440, 188);
            Controls.Add(pnlCard);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ReasonPromptForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Sandria's Commissary — Reason";
            pnlCard.ResumeLayout(false);
            pnlCard.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlCard;
        private Label lblPrompt;
        private TextBox txtReason;
        private Button btnOk;
        private Button btnCancel;
    }
}