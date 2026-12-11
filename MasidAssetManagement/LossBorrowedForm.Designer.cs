namespace MasidAssetManagement
{
    partial class LossBorrowedForm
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
            this.pnlControls = new System.Windows.Forms.Panel();
            this.lblCode = new System.Windows.Forms.Label();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.lblBorrower = new System.Windows.Forms.Label();
            this.txtBorrower = new System.Windows.Forms.TextBox();
            this.btnReportLost = new System.Windows.Forms.Button();
            this.btnLend = new System.Windows.Forms.Button();
            this.btnReturnBorrowed = new System.Windows.Forms.Button();
            this.btnMarkFound = new System.Windows.Forms.Button();
            this.lblFilter = new System.Windows.Forms.Label();
            this.cmbFilter = new System.Windows.Forms.ComboBox();
            this.dgvAssets = new System.Windows.Forms.DataGridView();
            this.pnlControls.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAssets)).BeginInit();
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
            this.lblHeader.Text = "Loss && Borrowed Property";
            // 
            // pnlControls
            // 
            this.pnlControls.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlControls.BackColor = System.Drawing.Color.White;
            this.pnlControls.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlControls.Controls.Add(this.btnMarkFound);
            this.pnlControls.Controls.Add(this.btnReturnBorrowed);
            this.pnlControls.Controls.Add(this.btnLend);
            this.pnlControls.Controls.Add(this.btnReportLost);
            this.pnlControls.Controls.Add(this.txtBorrower);
            this.pnlControls.Controls.Add(this.lblBorrower);
            this.pnlControls.Controls.Add(this.txtCode);
            this.pnlControls.Controls.Add(this.lblCode);
            this.pnlControls.Location = new System.Drawing.Point(24, 62);
            this.pnlControls.Name = "pnlControls";
            this.pnlControls.Size = new System.Drawing.Size(866, 118);
            this.pnlControls.TabIndex = 1;
            // 
            // lblCode
            // 
            this.lblCode.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblCode.Location = new System.Drawing.Point(18, 18);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new System.Drawing.Size(95, 22);
            this.lblCode.TabIndex = 0;
            this.lblCode.Text = "Asset Code:";
            // 
            // txtCode
            // 
            this.txtCode.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCode.Location = new System.Drawing.Point(115, 15);
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(130, 25);
            this.txtCode.TabIndex = 1;
            // 
            // lblBorrower
            // 
            this.lblBorrower.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblBorrower.Location = new System.Drawing.Point(270, 18);
            this.lblBorrower.Name = "lblBorrower";
            this.lblBorrower.Size = new System.Drawing.Size(185, 22);
            this.lblBorrower.TabIndex = 2;
            this.lblBorrower.Text = "Borrower Name (for Lending):";
            // 
            // txtBorrower
            // 
            this.txtBorrower.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtBorrower.Location = new System.Drawing.Point(460, 15);
            this.txtBorrower.Name = "txtBorrower";
            this.txtBorrower.Size = new System.Drawing.Size(230, 25);
            this.txtBorrower.TabIndex = 3;
            // 
            // btnReportLost
            // 
            this.btnReportLost.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnReportLost.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReportLost.FlatAppearance.BorderSize = 0;
            this.btnReportLost.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReportLost.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnReportLost.ForeColor = System.Drawing.Color.White;
            this.btnReportLost.Location = new System.Drawing.Point(18, 62);
            this.btnReportLost.Name = "btnReportLost";
            this.btnReportLost.Size = new System.Drawing.Size(195, 34);
            this.btnReportLost.TabIndex = 4;
            this.btnReportLost.Text = "Report Lost (In Custody)";
            this.btnReportLost.UseVisualStyleBackColor = false;
            this.btnReportLost.Click += new System.EventHandler(this.btnReportLost_Click);
            // 
            // btnLend
            // 
            this.btnLend.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btnLend.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLend.FlatAppearance.BorderSize = 0;
            this.btnLend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLend.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLend.ForeColor = System.Drawing.Color.White;
            this.btnLend.Location = new System.Drawing.Point(225, 62);
            this.btnLend.Name = "btnLend";
            this.btnLend.Size = new System.Drawing.Size(185, 34);
            this.btnLend.TabIndex = 5;
            this.btnLend.Text = "Lend Asset (Delivered)";
            this.btnLend.UseVisualStyleBackColor = false;
            this.btnLend.Click += new System.EventHandler(this.btnLend_Click);
            // 
            // btnReturnBorrowed
            // 
            this.btnReturnBorrowed.BackColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.btnReturnBorrowed.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnReturnBorrowed.FlatAppearance.BorderSize = 0;
            this.btnReturnBorrowed.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReturnBorrowed.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnReturnBorrowed.ForeColor = System.Drawing.Color.White;
            this.btnReturnBorrowed.Location = new System.Drawing.Point(422, 62);
            this.btnReturnBorrowed.Name = "btnReturnBorrowed";
            this.btnReturnBorrowed.Size = new System.Drawing.Size(195, 34);
            this.btnReturnBorrowed.TabIndex = 6;
            this.btnReturnBorrowed.Text = "Return Borrowed Asset";
            this.btnReturnBorrowed.UseVisualStyleBackColor = false;
            this.btnReturnBorrowed.Click += new System.EventHandler(this.btnReturnBorrowed_Click);
            // 
            // btnMarkFound
            // 
            this.btnMarkFound.BackColor = System.Drawing.Color.FromArgb(217, 119, 6);
            this.btnMarkFound.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMarkFound.FlatAppearance.BorderSize = 0;
            this.btnMarkFound.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMarkFound.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnMarkFound.ForeColor = System.Drawing.Color.White;
            this.btnMarkFound.Location = new System.Drawing.Point(629, 62);
            this.btnMarkFound.Name = "btnMarkFound";
            this.btnMarkFound.Size = new System.Drawing.Size(215, 34);
            this.btnMarkFound.TabIndex = 7;
            this.btnMarkFound.Text = "Mark Lost Asset as Found";
            this.btnMarkFound.UseVisualStyleBackColor = false;
            this.btnMarkFound.Click += new System.EventHandler(this.btnMarkFound_Click);
            // 
            // lblFilter
            // 
            this.lblFilter.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblFilter.Location = new System.Drawing.Point(24, 195);
            this.lblFilter.Name = "lblFilter";
            this.lblFilter.Size = new System.Drawing.Size(115, 22);
            this.lblFilter.TabIndex = 2;
            this.lblFilter.Text = "View By Status:";
            // 
            // cmbFilter
            // 
            this.cmbFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFilter.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cmbFilter.Items.AddRange(new object[] { "ALL", "In Custody", "Delivered", "Borrowed", "Lost" });
            this.cmbFilter.Location = new System.Drawing.Point(142, 192);
            this.cmbFilter.Name = "cmbFilter";
            this.cmbFilter.Size = new System.Drawing.Size(180, 24);
            this.cmbFilter.TabIndex = 3;
            this.cmbFilter.SelectedIndexChanged += new System.EventHandler(this.cmbFilter_SelectedIndexChanged);
            // 
            // dgvAssets
            // 
            this.dgvAssets.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvAssets.Location = new System.Drawing.Point(24, 226);
            this.dgvAssets.Name = "dgvAssets";
            this.dgvAssets.Size = new System.Drawing.Size(866, 430);
            this.dgvAssets.TabIndex = 4;
            this.dgvAssets.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAssets_CellClick);
            // 
            // LossBorrowedForm
            // 
            this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.ClientSize = new System.Drawing.Size(915, 680);
            this.Controls.Add(this.dgvAssets);
            this.Controls.Add(this.cmbFilter);
            this.Controls.Add(this.lblFilter);
            this.Controls.Add(this.pnlControls);
            this.Controls.Add(this.lblHeader);
            this.Name = "LossBorrowedForm";
            this.Text = "Loss & Borrowed Property";
            this.pnlControls.ResumeLayout(false);
            this.pnlControls.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAssets)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Panel pnlControls;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.Label lblBorrower;
        private System.Windows.Forms.TextBox txtBorrower;
        private System.Windows.Forms.Button btnReportLost;
        private System.Windows.Forms.Button btnLend;
        private System.Windows.Forms.Button btnReturnBorrowed;
        private System.Windows.Forms.Button btnMarkFound;
        private System.Windows.Forms.Label lblFilter;
        private System.Windows.Forms.ComboBox cmbFilter;
        private System.Windows.Forms.DataGridView dgvAssets;
    }
}
