namespace MasidAssetManagement
{
    public partial class MainForm : Form
    {
        private Form? activeForm = null;

        // The signed-in user comes from Session (set by the login screen).
        public MainForm()
        {
            InitializeComponent();

            lblWelcome.Text = "Welcome, " + Session.FullName + "!" + Environment.NewLine +
                              (Session.IsAdmin ? "Administrator" : "Staff");
            Text = "MASID - Public Asset Management System  [" + (Session.IsAdmin ? "Admin" : "Staff") + "]";

            ArrangeSidebar();
            OpenChildForm(new DashboardForm(), btnDashboard);

            Shown += MainForm_Shown;
        }

        private void MainForm_Shown(object? sender, EventArgs e)
        {
            // Remind admins to replace the factory Admin Access Code that ships with the program.
            try
            {
                if (Session.IsAdmin && AuthService.IsAdminCodeDefault())
                {
                    UI.Warn("The Admin Access Code is still the default one from the documentation.\n\n" +
                            "Anyone who knows it can create an Admin account. Please change it now:\n" +
                            "User Accounts  >  Admin Access Code.", "Security Reminder");
                }
            }
            catch (Exception ex)
            {
                UI.DatabaseError(ex);
            }
        }

        // Lays out the sidebar from the top. Items the user may not use are hidden WITHOUT leaving gaps.
        private void ArrangeSidebar()
        {
            int y = 100;
            bool admin = Session.IsAdmin;

            void Header(Label label, bool visible)
            {
                label.Visible = visible;
                if (!visible) return;
                label.Top = y;
                y += 20;
            }

            void Item(Button button, bool visible)
            {
                button.Visible = visible;
                if (!visible) return;
                button.Height = 34;
                button.Top = y;
                y += 37;
            }

            Header(lblOverview, true);
            Item(btnDashboard, true);
            Item(btnApprovals, admin);
            y += 6;
            Header(lblLifecycle, true);
            Item(btnRegistry, true);
            Item(btnProcurement, true);
            Item(btnCustody, true);
            Item(btnTransfers, true);
            Item(btnLossBorrowed, true);
            Item(btnClearance, true);
            Item(btnDisposal, admin);
            y += 6;
            Header(lblAdmin, admin);
            Item(btnUsers, admin);
        }

        // Simple helper to load any module Form into the main panel
        private void OpenChildForm(Form childForm, Button activeButton)
        {
            if (activeForm != null)
            {
                activeForm.Close();
                activeForm.Dispose();
            }

            ResetMenuColors();
            activeButton.BackColor = Color.FromArgb(37, 99, 235);
            activeButton.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

            activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(childForm);
            childForm.Show();
        }

        private void ResetMenuColors()
        {
            Button[] buttons =
            {
                btnDashboard, btnApprovals, btnRegistry, btnProcurement,
                btnCustody, btnTransfers, btnLossBorrowed, btnClearance, btnDisposal, btnUsers
            };

            foreach (Button btn in buttons)
            {
                btn.BackColor = Color.FromArgb(30, 41, 59);
                btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            }
        }

        private void btnDashboard_Click(object? sender, EventArgs e) => OpenChildForm(new DashboardForm(), btnDashboard);
        private void btnRegistry_Click(object? sender, EventArgs e) => OpenChildForm(new AssetRegistryForm(), btnRegistry);
        private void btnProcurement_Click(object? sender, EventArgs e) => OpenChildForm(new ProcurementForm(), btnProcurement);
        private void btnCustody_Click(object? sender, EventArgs e) => OpenChildForm(new CustodyForm(), btnCustody);
        private void btnTransfers_Click(object? sender, EventArgs e) => OpenChildForm(new TransfersForm(), btnTransfers);
        private void btnLossBorrowed_Click(object? sender, EventArgs e) => OpenChildForm(new LossBorrowedForm(), btnLossBorrowed);
        private void btnClearance_Click(object? sender, EventArgs e) => OpenChildForm(new ClearanceForm(), btnClearance);

        // Admin-only modules: the buttons are hidden for Staff, and each handler checks again.
        private void btnApprovals_Click(object? sender, EventArgs e)
        {
            if (Session.RequireAdmin()) OpenChildForm(new ApprovalsForm(), btnApprovals);
        }

        private void btnDisposal_Click(object? sender, EventArgs e)
        {
            if (Session.RequireAdmin()) OpenChildForm(new DisposalForm(), btnDisposal);
        }

        private void btnUsers_Click(object? sender, EventArgs e)
        {
            if (Session.RequireAdmin()) OpenChildForm(new UsersForm(), btnUsers);
        }

        private void btnResetPassword_Click(object? sender, EventArgs e)
        {
            using (PasswordForm form = new PasswordForm(PasswordMode.SelfChange))
            {
                form.ShowDialog(this);
            }
        }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            if (!UI.Confirm("Do you want to log out?", "Log Out"))
            {
                return;
            }

            Session.LogoutRequested = true;   // Program.cs sees this and shows the login screen again
            Close();
        }
    }
}
