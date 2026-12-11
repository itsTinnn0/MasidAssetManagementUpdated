namespace MasidAssetManagement
{
    partial class CustodyForm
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

        private void InitializeComponent()
        {
            this.lblHeader = new System.Windows.Forms.Label();
            this.pnlIssue = new System.Windows.Forms.Panel();
            this.lblIssueCode = new System.Windows.Forms.Label();
            this.txtIssueCode = new System.Windows.Forms.TextBox();
            this.lblHolder = new System.Windows.Forms.Label();
            this.txtHolder = new System.Windows.Forms.TextBox();
            this.btnIssue = new System.Windows.Forms.Button();
            this.lblDeliveredTitle = new System.Windows.Forms.Label();
            this.dgvDelivered = new System.Windows.Forms.DataGridView();
            this.lblCustodyTitle = new System.Windows.Forms.Label();
            this.btnReturnOffice = new System.Windows.Forms.Button();
            this.dgvCustody = new System.Windows.Forms.DataGridView();
            this.pnlIssue.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDelivered)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustody)).BeginInit();
            this.SuspendLayout();
            // 
            // lblHeader
            // 
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblHeader.Location = new System.Drawing.Point(24, 18);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(380, 32);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "Custody (PAR / ICS)";
            // 
            // pnlIssue
            // 
            this.pnlIssue.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlIssue.BackColor = System.Drawing.Color.White;
            this.pnlIssue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlIssue.Controls.Add(this.btnIssue);
            this.pnlIssue.Controls.Add(this.txtHolder);
            this.pnlIssue.Controls.Add(this.lblHolder);
            this.pnlIssue.Controls.Add(this.txtIssueCode);
            this.pnlIssue.Controls.Add(this.lblIssueCode);
            this.pnlIssue.Location = new System.Drawing.Point(24, 58);
            this.pnlIssue.Name = "pnlIssue";
            this.pnlIssue.Size = new System.Drawing.Size(866, 70);
            this.pnlIssue.TabIndex = 1;
            // 
            // lblIssueCode
            // 
            this.lblIssueCode.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblIssueCode.Location = new System.Drawing.Point(16, 23);
            this.lblIssueCode.Name = "lblIssueCode";
            this.lblIssueCode.Size = new System.Drawing.Size(135, 22);
            this.lblIssueCode.TabIndex = 0;
            this.lblIssueCode.Text = "Delivered Asset Code:";
            // 
            // txtIssueCode
            // 
            this.txtIssueCode.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtIssueCode.Location = new System.Drawing.Point(155, 20);
            this.txtIssueCode.Name = "txtIssueCode";
            this.txtIssueCode.Size = new System.Drawing.Size(115, 25);
            this.txtIssueCode.TabIndex = 1;
            // 
            // lblHolder
            // 
            this.lblHolder.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblHolder.Location = new System.Drawing.Point(288, 23);
            this.lblHolder.Name = "lblHolder";
            this.lblHolder.Size = new System.Drawing.Size(115, 22);
            this.lblHolder.TabIndex = 2;
            this.lblHolder.Text = "Issue To (Name):";
            // 
            // txtHolder
            // 
            this.txtHolder.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtHolder.Location = new System.Drawing.Point(405, 20);
            this.txtHolder.Name = "txtHolder";
            this.txtHolder.Size = new System.Drawing.Size(220, 25);
            this.txtHolder.TabIndex = 3;
            // 
            // btnIssue
            // 
            this.btnIssue.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnIssue.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIssue.FlatAppearance.BorderSize = 0;
            this.btnIssue.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIssue.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnIssue.ForeColor = System.Drawing.Color.White;
            this.btnIssue.Location = new System.Drawing.Point(642, 17);
            this.btnIssue.Name = "btnIssue";
            this.btnIssue.Size = new System.Drawing.Size(145, 32);
            this.btnIssue.TabIndex = 4;
            this.btnIssue.Text = "Issue Asset";
            this.btnIssue.UseVisualStyleBackColor = false;
            this.btnIssue.Click += new System.EventHandler(this.btnIssue_Click);
            // 
            // lblDeliveredTitle
            // 
            this.lblDeliveredTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblDeliveredTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblDeliveredTitle.Location = new System.Drawing.Point(24, 140);
            this.lblDeliveredTitle.Name = "lblDeliveredTitle";
            this.lblDeliveredTitle.Size = new System.Drawing.Size(340, 22);
            this.lblDeliveredTitle.TabIndex = 2;
            this.lblDeliveredTitle.Text = "Delivered Assets (Available to Issue)";
            // 
            // dgvDelivered
            // 
            this.dgvDelivered.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvDelivered.Location = new System.Drawing.Point(24, 166);
            this.dgvDelivered.Name = "dgvDelivered";
            this.dgvDelivered.Size = new System.Drawing.Size(866, 200);
            this.dgvDelivered.TabIndex = 3;
            this.dgvDelivered.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDelivered_CellClick);
            // 
            // lblCustodyTitle
            // 
            this.lblCustodyTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblCustodyTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblCustodyTitle.Location = new System.Drawing.Point(24, 384);
            this.lblCustodyTitle.Name = "lblCustodyTitle";
            this.lblCustodyTitle.Size = new System.Drawing.Size(340, 22);
            this.lblCustodyTitle.TabIndex = 4;
            this.lblCustodyTitle.Text = "Assets Currently In Custody";
            // 
            // btnReturnOffice
            // 
            this.btnReturnOffice.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnReturnOffice.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnReturnOffice.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReturnOffice.FlatAppearance.BorderSize = 0;
            this.btnReturnOffice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReturnOffice.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnReturnOffice.ForeColor = System.Drawing.Color.White;
            this.btnReturnOffice.Location = new System.Drawing.Point(695, 378);
            this.btnReturnOffice.Name = "btnReturnOffice";
            this.btnReturnOffice.Size = new System.Drawing.Size(195, 30);
            this.btnReturnOffice.TabIndex = 5;
            this.btnReturnOffice.Text = "Return Selected to Office";
            this.btnReturnOffice.UseVisualStyleBackColor = false;
            this.btnReturnOffice.Click += new System.EventHandler(this.btnReturnOffice_Click);
            // 
            // dgvCustody
            // 
            this.dgvCustody.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCustody.Location = new System.Drawing.Point(24, 414);
            this.dgvCustody.Name = "dgvCustody";
            this.dgvCustody.Size = new System.Drawing.Size(866, 242);
            this.dgvCustody.TabIndex = 6;
            // 
            // CustodyForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.ClientSize = new System.Drawing.Size(915, 680);
            this.Controls.Add(this.dgvCustody);
            this.Controls.Add(this.btnReturnOffice);
            this.Controls.Add(this.lblCustodyTitle);
            this.Controls.Add(this.dgvDelivered);
            this.Controls.Add(this.lblDeliveredTitle);
            this.Controls.Add(this.pnlIssue);
            this.Controls.Add(this.lblHeader);
            this.Name = "CustodyForm";
            this.Text = "Custody (PAR / ICS)";
            this.pnlIssue.ResumeLayout(false);
            this.pnlIssue.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDelivered)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustody)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Panel pnlIssue;
        private System.Windows.Forms.Label lblIssueCode;
        private System.Windows.Forms.TextBox txtIssueCode;
        private System.Windows.Forms.Label lblHolder;
        private System.Windows.Forms.TextBox txtHolder;
        private System.Windows.Forms.Button btnIssue;
        private System.Windows.Forms.Label lblDeliveredTitle;
        private System.Windows.Forms.DataGridView dgvDelivered;
        private System.Windows.Forms.Label lblCustodyTitle;
        private System.Windows.Forms.Button btnReturnOffice;
        private System.Windows.Forms.DataGridView dgvCustody;
    }
}
