namespace MasidAssetManagement
{
    partial class TransfersForm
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
            this.pnlAction = new System.Windows.Forms.Panel();
            this.lblCode = new System.Windows.Forms.Label();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.lblNewHolder = new System.Windows.Forms.Label();
            this.txtNewHolder = new System.Windows.Forms.TextBox();
            this.btnTransfer = new System.Windows.Forms.Button();
            this.dgvCustody = new System.Windows.Forms.DataGridView();
            this.pnlAction.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustody)).BeginInit();
            this.SuspendLayout();
            // 
            // lblHeader
            // 
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
            this.lblHeader.Location = new System.Drawing.Point(24, 18);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(420, 32);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "Transfers (PTR - In Custody Assets)";
            // 
            // pnlAction
            // 
            this.pnlAction.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlAction.BackColor = System.Drawing.Color.White;
            this.pnlAction.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAction.Controls.Add(this.btnTransfer);
            this.pnlAction.Controls.Add(this.txtNewHolder);
            this.pnlAction.Controls.Add(this.lblNewHolder);
            this.pnlAction.Controls.Add(this.txtCode);
            this.pnlAction.Controls.Add(this.lblCode);
            this.pnlAction.Location = new System.Drawing.Point(24, 62);
            this.pnlAction.Name = "pnlAction";
            this.pnlAction.Size = new System.Drawing.Size(866, 75);
            this.pnlAction.TabIndex = 1;
            // 
            // lblCode
            // 
            this.lblCode.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCode.Location = new System.Drawing.Point(18, 25);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new System.Drawing.Size(95, 22);
            this.lblCode.TabIndex = 0;
            this.lblCode.Text = "Asset Code:";
            // 
            // txtCode
            // 
            this.txtCode.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCode.Location = new System.Drawing.Point(115, 22);
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(120, 25);
            this.txtCode.TabIndex = 1;
            // 
            // lblNewHolder
            // 
            this.lblNewHolder.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblNewHolder.Location = new System.Drawing.Point(255, 25);
            this.lblNewHolder.Name = "lblNewHolder";
            this.lblNewHolder.Size = new System.Drawing.Size(135, 22);
            this.lblNewHolder.TabIndex = 2;
            this.lblNewHolder.Text = "Transfer To (Name):";
            // 
            // txtNewHolder
            // 
            this.txtNewHolder.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNewHolder.Location = new System.Drawing.Point(395, 22);
            this.txtNewHolder.Name = "txtNewHolder";
            this.txtNewHolder.Size = new System.Drawing.Size(220, 25);
            this.txtNewHolder.TabIndex = 3;
            // 
            // btnTransfer
            // 
            this.btnTransfer.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnTransfer.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTransfer.FlatAppearance.BorderSize = 0;
            this.btnTransfer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTransfer.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnTransfer.ForeColor = System.Drawing.Color.White;
            this.btnTransfer.Location = new System.Drawing.Point(635, 19);
            this.btnTransfer.Name = "btnTransfer";
            this.btnTransfer.Size = new System.Drawing.Size(145, 32);
            this.btnTransfer.TabIndex = 4;
            this.btnTransfer.Text = "Transfer Asset";
            this.btnTransfer.UseVisualStyleBackColor = false;
            this.btnTransfer.Click += new System.EventHandler(this.btnTransfer_Click);
            // 
            // dgvCustody
            // 
            this.dgvCustody.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvCustody.Location = new System.Drawing.Point(24, 152);
            this.dgvCustody.Name = "dgvCustody";
            this.dgvCustody.Size = new System.Drawing.Size(866, 504);
            this.dgvCustody.TabIndex = 2;
            this.dgvCustody.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCustody_CellClick);
            // 
            // TransfersForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.ClientSize = new System.Drawing.Size(915, 680);
            this.Controls.Add(this.dgvCustody);
            this.Controls.Add(this.pnlAction);
            this.Controls.Add(this.lblHeader);
            this.Name = "TransfersForm";
            this.Text = "Transfers (PTR)";
            this.pnlAction.ResumeLayout(false);
            this.pnlAction.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustody)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Panel pnlAction;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.Label lblNewHolder;
        private System.Windows.Forms.TextBox txtNewHolder;
        private System.Windows.Forms.Button btnTransfer;
        private System.Windows.Forms.DataGridView dgvCustody;
    }
}
