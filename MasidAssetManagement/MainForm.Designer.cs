namespace MasidAssetManagement
{
    partial class MainForm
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
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblOverview = new System.Windows.Forms.Label();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.btnApprovals = new System.Windows.Forms.Button();
            this.lblLifecycle = new System.Windows.Forms.Label();
            this.btnRegistry = new System.Windows.Forms.Button();
            this.btnProcurement = new System.Windows.Forms.Button();
            this.btnCustody = new System.Windows.Forms.Button();
            this.btnTransfers = new System.Windows.Forms.Button();
            this.btnLossBorrowed = new System.Windows.Forms.Button();
            this.btnClearance = new System.Windows.Forms.Button();
            this.btnDisposal = new System.Windows.Forms.Button();
            this.lblAdmin = new System.Windows.Forms.Label();
            this.btnUsers = new System.Windows.Forms.Button();
            this.btnResetPassword = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.pnlContent = new System.Windows.Forms.Panel();
            this.pnlSidebar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Controls.Add(this.btnResetPassword);
            this.pnlSidebar.Controls.Add(this.btnUsers);
            this.pnlSidebar.Controls.Add(this.lblAdmin);
            this.pnlSidebar.Controls.Add(this.btnDisposal);
            this.pnlSidebar.Controls.Add(this.btnClearance);
            this.pnlSidebar.Controls.Add(this.btnLossBorrowed);
            this.pnlSidebar.Controls.Add(this.btnTransfers);
            this.pnlSidebar.Controls.Add(this.btnCustody);
            this.pnlSidebar.Controls.Add(this.btnProcurement);
            this.pnlSidebar.Controls.Add(this.btnRegistry);
            this.pnlSidebar.Controls.Add(this.lblLifecycle);
            this.pnlSidebar.Controls.Add(this.btnApprovals);
            this.pnlSidebar.Controls.Add(this.btnDashboard);
            this.pnlSidebar.Controls.Add(this.lblOverview);
            this.pnlSidebar.Controls.Add(this.lblWelcome);
            this.pnlSidebar.Controls.Add(this.lblBrand);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(235, 680);
            this.pnlSidebar.TabIndex = 0;
            // 
            // lblBrand
            // 
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.White;
            this.lblBrand.Location = new System.Drawing.Point(16, 16);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(200, 30);
            this.lblBrand.TabIndex = 0;
            this.lblBrand.Text = "MASID";
            // 
            // lblWelcome
            // 
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblWelcome.Location = new System.Drawing.Point(18, 48);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(205, 36);
            this.lblWelcome.TabIndex = 1;
            this.lblWelcome.AutoEllipsis = true;
            this.lblWelcome.Text = "Welcome, User";
            // 
            // lblOverview
            // 
            this.lblOverview.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblOverview.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblOverview.Location = new System.Drawing.Point(18, 84);
            this.lblOverview.Name = "lblOverview";
            this.lblOverview.Size = new System.Drawing.Size(180, 18);
            this.lblOverview.TabIndex = 2;
            this.lblOverview.Text = "OVERVIEW";
            // 
            // btnDashboard
            // 
            this.btnDashboard.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnDashboard.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.Location = new System.Drawing.Point(12, 106);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnDashboard.Size = new System.Drawing.Size(211, 36);
            this.btnDashboard.TabIndex = 3;
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.UseVisualStyleBackColor = false;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // 
            // btnApprovals
            // 
            this.btnApprovals.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnApprovals.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnApprovals.FlatAppearance.BorderSize = 0;
            this.btnApprovals.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApprovals.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnApprovals.ForeColor = System.Drawing.Color.White;
            this.btnApprovals.Location = new System.Drawing.Point(12, 146);
            this.btnApprovals.Name = "btnApprovals";
            this.btnApprovals.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnApprovals.Size = new System.Drawing.Size(211, 36);
            this.btnApprovals.TabIndex = 4;
            this.btnApprovals.Text = "Approvals";
            this.btnApprovals.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnApprovals.UseVisualStyleBackColor = false;
            this.btnApprovals.Click += new System.EventHandler(this.btnApprovals_Click);
            // 
            // lblLifecycle
            // 
            this.lblLifecycle.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblLifecycle.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblLifecycle.Location = new System.Drawing.Point(18, 198);
            this.lblLifecycle.Name = "lblLifecycle";
            this.lblLifecycle.Size = new System.Drawing.Size(180, 18);
            this.lblLifecycle.TabIndex = 5;
            this.lblLifecycle.Text = "ASSET LIFECYCLE";
            // 
            // btnRegistry
            // 
            this.btnRegistry.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnRegistry.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegistry.FlatAppearance.BorderSize = 0;
            this.btnRegistry.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegistry.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnRegistry.ForeColor = System.Drawing.Color.White;
            this.btnRegistry.Location = new System.Drawing.Point(12, 220);
            this.btnRegistry.Name = "btnRegistry";
            this.btnRegistry.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnRegistry.Size = new System.Drawing.Size(211, 36);
            this.btnRegistry.TabIndex = 6;
            this.btnRegistry.Text = "Asset Registry && Intake";
            this.btnRegistry.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRegistry.UseVisualStyleBackColor = false;
            this.btnRegistry.Click += new System.EventHandler(this.btnRegistry_Click);
            // 
            // btnProcurement
            // 
            this.btnProcurement.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnProcurement.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnProcurement.FlatAppearance.BorderSize = 0;
            this.btnProcurement.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProcurement.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnProcurement.ForeColor = System.Drawing.Color.White;
            this.btnProcurement.Location = new System.Drawing.Point(12, 260);
            this.btnProcurement.Name = "btnProcurement";
            this.btnProcurement.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnProcurement.Size = new System.Drawing.Size(211, 36);
            this.btnProcurement.TabIndex = 7;
            this.btnProcurement.Text = "Procurement && Delivery";
            this.btnProcurement.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnProcurement.UseVisualStyleBackColor = false;
            this.btnProcurement.Click += new System.EventHandler(this.btnProcurement_Click);
            // 
            // btnCustody
            // 
            this.btnCustody.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnCustody.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCustody.FlatAppearance.BorderSize = 0;
            this.btnCustody.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCustody.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnCustody.ForeColor = System.Drawing.Color.White;
            this.btnCustody.Location = new System.Drawing.Point(12, 300);
            this.btnCustody.Name = "btnCustody";
            this.btnCustody.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnCustody.Size = new System.Drawing.Size(211, 36);
            this.btnCustody.TabIndex = 8;
            this.btnCustody.Text = "Custody (PAR / ICS)";
            this.btnCustody.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCustody.UseVisualStyleBackColor = false;
            this.btnCustody.Click += new System.EventHandler(this.btnCustody_Click);
            // 
            // btnTransfers
            // 
            this.btnTransfers.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnTransfers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTransfers.FlatAppearance.BorderSize = 0;
            this.btnTransfers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTransfers.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnTransfers.ForeColor = System.Drawing.Color.White;
            this.btnTransfers.Location = new System.Drawing.Point(12, 340);
            this.btnTransfers.Name = "btnTransfers";
            this.btnTransfers.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnTransfers.Size = new System.Drawing.Size(211, 36);
            this.btnTransfers.TabIndex = 9;
            this.btnTransfers.Text = "Transfers (PTR)";
            this.btnTransfers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTransfers.UseVisualStyleBackColor = false;
            this.btnTransfers.Click += new System.EventHandler(this.btnTransfers_Click);
            // 
            // btnLossBorrowed
            // 
            this.btnLossBorrowed.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnLossBorrowed.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLossBorrowed.FlatAppearance.BorderSize = 0;
            this.btnLossBorrowed.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLossBorrowed.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnLossBorrowed.ForeColor = System.Drawing.Color.White;
            this.btnLossBorrowed.Location = new System.Drawing.Point(12, 380);
            this.btnLossBorrowed.Name = "btnLossBorrowed";
            this.btnLossBorrowed.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnLossBorrowed.Size = new System.Drawing.Size(211, 36);
            this.btnLossBorrowed.TabIndex = 10;
            this.btnLossBorrowed.Text = "Loss && Borrowed Property";
            this.btnLossBorrowed.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLossBorrowed.UseVisualStyleBackColor = false;
            this.btnLossBorrowed.Click += new System.EventHandler(this.btnLossBorrowed_Click);
            // 
            // btnClearance
            // 
            this.btnClearance.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnClearance.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClearance.FlatAppearance.BorderSize = 0;
            this.btnClearance.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearance.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnClearance.ForeColor = System.Drawing.Color.White;
            this.btnClearance.Location = new System.Drawing.Point(12, 420);
            this.btnClearance.Name = "btnClearance";
            this.btnClearance.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnClearance.Size = new System.Drawing.Size(211, 36);
            this.btnClearance.TabIndex = 11;
            this.btnClearance.Text = "Clearance";
            this.btnClearance.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClearance.UseVisualStyleBackColor = false;
            this.btnClearance.Click += new System.EventHandler(this.btnClearance_Click);
            // 
            // btnDisposal
            // 
            this.btnDisposal.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnDisposal.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDisposal.FlatAppearance.BorderSize = 0;
            this.btnDisposal.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDisposal.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnDisposal.ForeColor = System.Drawing.Color.White;
            this.btnDisposal.Location = new System.Drawing.Point(12, 460);
            this.btnDisposal.Name = "btnDisposal";
            this.btnDisposal.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnDisposal.Size = new System.Drawing.Size(211, 36);
            this.btnDisposal.TabIndex = 12;
            this.btnDisposal.Text = "Disposal";
            this.btnDisposal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDisposal.UseVisualStyleBackColor = false;
            this.btnDisposal.Click += new System.EventHandler(this.btnDisposal_Click);
            // 
            // lblAdmin
            // 
            this.lblAdmin.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblAdmin.ForeColor = System.Drawing.Color.FromArgb(148, 163, 184);
            this.lblAdmin.Location = new System.Drawing.Point(18, 505);
            this.lblAdmin.Name = "lblAdmin";
            this.lblAdmin.Size = new System.Drawing.Size(180, 18);
            this.lblAdmin.TabIndex = 14;
            this.lblAdmin.Text = "ADMINISTRATION";
            // 
            // btnUsers
            // 
            this.btnUsers.BackColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.btnUsers.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUsers.FlatAppearance.BorderSize = 0;
            this.btnUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUsers.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnUsers.ForeColor = System.Drawing.Color.White;
            this.btnUsers.Location = new System.Drawing.Point(12, 525);
            this.btnUsers.Name = "btnUsers";
            this.btnUsers.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.btnUsers.Size = new System.Drawing.Size(211, 36);
            this.btnUsers.TabIndex = 15;
            this.btnUsers.Text = "User Accounts";
            this.btnUsers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnUsers.UseVisualStyleBackColor = false;
            this.btnUsers.Click += new System.EventHandler(this.btnUsers_Click);
            // 
            // btnResetPassword
            // 
            this.btnResetPassword.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnResetPassword.BackColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.btnResetPassword.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnResetPassword.FlatAppearance.BorderSize = 0;
            this.btnResetPassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnResetPassword.ForeColor = System.Drawing.Color.White;
            this.btnResetPassword.Location = new System.Drawing.Point(16, 576);
            this.btnResetPassword.Name = "btnResetPassword";
            this.btnResetPassword.Size = new System.Drawing.Size(203, 36);
            this.btnResetPassword.TabIndex = 16;
            this.btnResetPassword.Text = "Reset Password";
            this.btnResetPassword.UseVisualStyleBackColor = false;
            this.btnResetPassword.Click += new System.EventHandler(this.btnResetPassword_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(16, 622);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(203, 36);
            this.btnLogout.TabIndex = 13;
            this.btnLogout.Text = "Log Out";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(235, 0);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(915, 680);
            this.pnlContent.TabIndex = 1;
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(1150, 680);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSidebar);
            this.MinimumSize = new System.Drawing.Size(1020, 700);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MASID - Public Asset Management System";
            this.pnlSidebar.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblOverview;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnApprovals;
        private System.Windows.Forms.Label lblLifecycle;
        private System.Windows.Forms.Button btnRegistry;
        private System.Windows.Forms.Button btnProcurement;
        private System.Windows.Forms.Button btnCustody;
        private System.Windows.Forms.Button btnTransfers;
        private System.Windows.Forms.Button btnLossBorrowed;
        private System.Windows.Forms.Button btnClearance;
        private System.Windows.Forms.Button btnDisposal;
        private System.Windows.Forms.Label lblAdmin;
        private System.Windows.Forms.Button btnUsers;
        private System.Windows.Forms.Button btnResetPassword;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlContent;
    }
}
