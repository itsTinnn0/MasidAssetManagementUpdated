using System.Data;

namespace MasidAssetManagement
{
    public class UsersForm : Form
    {
        private DataGridView dgvUsers = null!;

        public UsersForm()
        {
            BuildUi();
            LoadUsers();
        }

        private void BuildUi()
        {
            SuspendLayout();
            BackColor = Color.FromArgb(248, 250, 252);
            ClientSize = new Size(915, 680);
            Name = "UsersForm";
            Text = "User Accounts";

            Controls.Add(UI.MakeLabel("User Accounts", 24, 18, 400, 32, 16F, true, Color.FromArgb(15, 23, 42)));
            Controls.Add(UI.MakeLabel(
                "Select a user, then choose an action. Locked accounts are unlocked by resetting the password.",
                24, 54, 860, 20, 9.5F, false, UI.Gray));

            Button btnReset = UI.MakeButton("Reset Password", 24, 84, 150, 34, UI.Blue);
            Button btnToggle = UI.MakeButton("Activate / Deactivate", 182, 84, 180, 34, UI.Slate);
            Button btnRole = UI.MakeButton("Change Role", 370, 84, 130, 34, UI.Slate);
            Button btnCode = UI.MakeButton("Admin Access Code", 508, 84, 170, 34, UI.Slate);
            Button btnRefresh = UI.MakeButton("Refresh", 686, 84, 100, 34, UI.Gray);

            btnReset.Click += btnReset_Click;
            btnToggle.Click += btnToggle_Click;
            btnRole.Click += btnRole_Click;
            btnCode.Click += btnCode_Click;
            btnRefresh.Click += (s, e) => LoadUsers();

            Controls.Add(btnReset);
            Controls.Add(btnToggle);
            Controls.Add(btnRole);
            Controls.Add(btnCode);
            Controls.Add(btnRefresh);

            dgvUsers = new DataGridView
            {
                Location = new Point(24, 132),
                Size = new Size(866, 524),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            DatabaseHelper.StyleGrid(dgvUsers);
            dgvUsers.DataBindingComplete += (s, e) =>
            {
                if (dgvUsers.Columns.Contains("UserId"))
                {
                    dgvUsers.Columns["UserId"]!.Visible = false;
                }
            };
            Controls.Add(dgvUsers);

            ResumeLayout(false);
        }

        private void LoadUsers()
        {
            dgvUsers.DataSource = AuthService.GetAllUsers();
        }

        private bool TryGetSelected(out int userId, out string username, out string role, out bool isActive)
        {
            userId = 0;
            username = string.Empty;
            role = string.Empty;
            isActive = false;

            DataGridViewRow? row = dgvUsers.CurrentRow;
            if (row == null)
            {
                UI.Warn("Please select a user from the list first.");
                return false;
            }

            userId = Convert.ToInt32(row.Cells["UserId"].Value);
            username = row.Cells["Username"].Value?.ToString() ?? string.Empty;
            role = row.Cells["Role"].Value?.ToString() ?? string.Empty;
            isActive = row.Cells["Status"].Value?.ToString() == "Active";
            return true;
        }

        private void btnReset_Click(object? sender, EventArgs e)
        {
            if (!Session.RequireAdmin() || !TryGetSelected(out int id, out string username, out _, out _)) return;

            if (id == Session.UserId)
            {
                UI.Info("To change your own password use the \"Reset Password\" button at the bottom of the left menu.");
                return;
            }

            using (PasswordForm form = new PasswordForm(PasswordMode.AdminReset, id, username))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LoadUsers();
                }
            }
        }

        private void btnToggle_Click(object? sender, EventArgs e)
        {
            if (!Session.RequireAdmin() || !TryGetSelected(out int id, out string username, out _, out bool isActive)) return;

            if (id == Session.UserId)
            {
                UI.Warn("You cannot deactivate your own account.");
                return;
            }

            string action = isActive ? "deactivate" : "activate";
            if (!UI.Confirm("Do you want to " + action + " the account \"" + username + "\"?"))
            {
                return;
            }

            if (!AuthService.SetActive(id, !isActive))
            {
                UI.Warn("The change was not made. There must always be at least one active Administrator.");
            }
            LoadUsers();
        }

        private void btnRole_Click(object? sender, EventArgs e)
        {
            if (!Session.RequireAdmin() || !TryGetSelected(out int id, out string username, out string role, out _)) return;

            if (id == Session.UserId)
            {
                UI.Warn("You cannot change your own role.");
                return;
            }

            string newRole = role == "Admin" ? "Staff" : "Admin";
            if (!UI.Confirm("Change \"" + username + "\" from " + role + " to " + newRole + "?"))
            {
                return;
            }

            if (!AuthService.SetRole(id, newRole))
            {
                UI.Warn("The change was not made. There must always be at least one active Administrator.");
            }
            LoadUsers();
        }

        private void btnCode_Click(object? sender, EventArgs e)
        {
            if (!Session.RequireAdmin()) return;

            using (PasswordForm form = new PasswordForm(PasswordMode.AdminCode))
            {
                form.ShowDialog(this);
            }
        }
    }
}
