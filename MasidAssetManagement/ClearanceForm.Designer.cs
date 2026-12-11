namespace MasidAssetManagement
{
    partial class ClearanceForm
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
            this.pnlSearch = new System.Windows.Forms.Panel();
            this.lblPerson = new System.Windows.Forms.Label();
            this.txtPersonName = new System.Windows.Forms.TextBox();
            this.btnCheck = new System.Windows.Forms.Button();
            this.pnlResult = new System.Windows.Forms.Panel();
            this.lblResultTitle = new System.Windows.Forms.Label();
            this.lblResultDetail = new System.Windows.Forms.Label();
            this.dgvUnreturned = new System.Windows.Forms.DataGridView();
            this.pnlSearch.SuspendLayout();
            this.pnlResult.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUnreturned)).BeginInit();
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
            this.lblHeader.Text = "Personnel Asset Clearance";
            // 
            // pnlSearch
            // 
            this.pnlSearch.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlSearch.BackColor = System.Drawing.Color.White;
            this.pnlSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSearch.Controls.Add(this.btnCheck);
            this.pnlSearch.Controls.Add(this.txtPersonName);
            this.pnlSearch.Controls.Add(this.lblPerson);
            this.pnlSearch.Location = new System.Drawing.Point(24, 62);
            this.pnlSearch.Name = "pnlSearch";
            this.pnlSearch.Size = new System.Drawing.Size(866, 75);
            this.pnlSearch.TabIndex = 1;
            // 
            // lblPerson
            // 
            this.lblPerson.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblPerson.Location = new System.Drawing.Point(18, 25);
            this.lblPerson.Name = "lblPerson";
            this.lblPerson.Size = new System.Drawing.Size(145, 22);
            this.lblPerson.TabIndex = 0;
            this.lblPerson.Text = "Enter Person's Name:";
            // 
            // txtPersonName
            // 
            this.txtPersonName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPersonName.Location = new System.Drawing.Point(170, 22);
            this.txtPersonName.Name = "txtPersonName";
            this.txtPersonName.Size = new System.Drawing.Size(260, 25);
            this.txtPersonName.TabIndex = 1;
            // 
            // btnCheck
            // 
            this.btnCheck.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnCheck.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCheck.FlatAppearance.BorderSize = 0;
            this.btnCheck.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCheck.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnCheck.ForeColor = System.Drawing.Color.White;
            this.btnCheck.Location = new System.Drawing.Point(448, 19);
            this.btnCheck.Name = "btnCheck";
            this.btnCheck.Size = new System.Drawing.Size(150, 32);
            this.btnCheck.TabIndex = 2;
            this.btnCheck.Text = "Check Clearance";
            this.btnCheck.UseVisualStyleBackColor = false;
            this.btnCheck.Click += new System.EventHandler(this.btnCheck_Click);
            // 
            // pnlResult
            // 
            this.pnlResult.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlResult.BackColor = System.Drawing.Color.White;
            this.pnlResult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlResult.Controls.Add(this.lblResultDetail);
            this.pnlResult.Controls.Add(this.lblResultTitle);
            this.pnlResult.Location = new System.Drawing.Point(24, 152);
            this.pnlResult.Name = "pnlResult";
            this.pnlResult.Size = new System.Drawing.Size(866, 78);
            this.pnlResult.TabIndex = 2;
            // 
            // lblResultTitle
            // 
            this.lblResultTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblResultTitle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblResultTitle.Location = new System.Drawing.Point(18, 12);
            this.lblResultTitle.Name = "lblResultTitle";
            this.lblResultTitle.Size = new System.Drawing.Size(820, 26);
            this.lblResultTitle.TabIndex = 0;
            this.lblResultTitle.Text = "Status: Enter a person's name above to verify clearance";
            // 
            // lblResultDetail
            // 
            this.lblResultDetail.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblResultDetail.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblResultDetail.Location = new System.Drawing.Point(18, 42);
            this.lblResultDetail.Name = "lblResultDetail";
            this.lblResultDetail.Size = new System.Drawing.Size(820, 22);
            this.lblResultDetail.TabIndex = 1;
            this.lblResultDetail.Text = "Checks all assets currently In Custody or Borrowed by the person.";
            // 
            // dgvUnreturned
            // 
            this.dgvUnreturned.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvUnreturned.Location = new System.Drawing.Point(24, 246);
            this.dgvUnreturned.Name = "dgvUnreturned";
            this.dgvUnreturned.Size = new System.Drawing.Size(866, 410);
            this.dgvUnreturned.TabIndex = 3;
            // 
            // ClearanceForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.ClientSize = new System.Drawing.Size(915, 680);
            this.Controls.Add(this.dgvUnreturned);
            this.Controls.Add(this.pnlResult);
            this.Controls.Add(this.pnlSearch);
            this.Controls.Add(this.lblHeader);
            this.Name = "ClearanceForm";
            this.Text = "Clearance";
            this.pnlSearch.ResumeLayout(false);
            this.pnlSearch.PerformLayout();
            this.pnlResult.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUnreturned)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Panel pnlSearch;
        private System.Windows.Forms.Label lblPerson;
        private System.Windows.Forms.TextBox txtPersonName;
        private System.Windows.Forms.Button btnCheck;
        private System.Windows.Forms.Panel pnlResult;
        private System.Windows.Forms.Label lblResultTitle;
        private System.Windows.Forms.Label lblResultDetail;
        private System.Windows.Forms.DataGridView dgvUnreturned;
    }
}
