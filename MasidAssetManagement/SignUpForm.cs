namespace MasidAssetManagement
{
    public class SignUpForm : Form
    {
        public string CreatedUsername { get; private set; } = string.Empty;
        public string CreatedRole { get; private set; } = "Staff";

        private TextBox txtFullName = null!;
        private TextBox txtUsername = null!;
        private RadioButton rbStaff = null!;
        private RadioButton rbAdmin = null!;
        private TextBox txtAdminCode = null!;
        private TextBox txtPassword = null!;
        private TextBox txtConfirm = null!;
        private ComboBox cmbQuestion = null!;
        private TextBox txtAnswer = null!;
        private Button btnCreate = null!;

        public SignUpForm()
        {
            BuildUi();
        }

        private void BuildUi()
        {
            const int x = 28;
            const int w = 304;
            Panel card = UI.PrepareDialog(this, "MASID - Create Account", 360);

            int y = 16;
            card.Controls.Add(UI.MakeLabel("Create Account", x, y, w, 30, 15F, true, UI.Slate));
            y += 32;
            card.Controls.Add(UI.MakeLabel("Fill in your details to register a new account.", x, y, w, 20, 9F, false, UI.Gray));
            y += 32;

            card.Controls.Add(UI.MakeLabel("Full Name", x, y, w, 20, 9.5F, true));
            txtFullName = UI.MakeTextBox(x, y + 20, w, false, 100);
            card.Controls.Add(txtFullName);
            y += 56;

            card.Controls.Add(UI.MakeLabel("Username", x, y, w, 20, 9.5F, true));
            txtUsername = UI.MakeTextBox(x, y + 20, w, false, 30);
            card.Controls.Add(txtUsername);
            y += 56;

            card.Controls.Add(UI.MakeLabel("Account Type", x, y, w, 20, 9.5F, true));
            rbStaff = new RadioButton { Text = "Staff", Checked = true, Location = new Point(x, y + 22), Size = new Size(100, 26), Font = new Font("Segoe UI", 10F), Cursor = Cursors.Hand };
            rbAdmin = new RadioButton { Text = "Admin", Location = new Point(x + 140, y + 22), Size = new Size(100, 26), Font = new Font("Segoe UI", 10F), Cursor = Cursors.Hand };
            rbAdmin.CheckedChanged += (s, e) =>
            {
                txtAdminCode.Enabled = rbAdmin.Checked;
                if (!rbAdmin.Checked)
                {
                    txtAdminCode.Clear();
                }
            };
            card.Controls.Add(rbStaff);
            card.Controls.Add(rbAdmin);
            y += 54;

            card.Controls.Add(UI.MakeLabel("Admin Access Code (Admin only)", x, y, w, 20, 9.5F, true));
            txtAdminCode = UI.MakeTextBox(x, y + 20, w, true, 64);
            txtAdminCode.Enabled = false;
            card.Controls.Add(txtAdminCode);
            y += 56;

            card.Controls.Add(UI.MakeLabel("Password (min. 8, letters + numbers)", x, y, w, 20, 9.5F, true));
            txtPassword = UI.MakeTextBox(x, y + 20, w, true, 64);
            card.Controls.Add(txtPassword);
            y += 56;

            card.Controls.Add(UI.MakeLabel("Confirm Password", x, y, w, 20, 9.5F, true));
            txtConfirm = UI.MakeTextBox(x, y + 20, w, true, 64);
            card.Controls.Add(txtConfirm);
            y += 52;

            card.Controls.Add(UI.MakeShowPassword(x, y, txtPassword, txtConfirm, txtAdminCode));
            y += 32;

            card.Controls.Add(UI.MakeLabel("Security Question (for password recovery)", x, y, w, 20, 9.5F, true));
            cmbQuestion = UI.MakeCombo(x, y + 20, w, Security.SecurityQuestions);
            cmbQuestion.SelectedIndex = 0;
            card.Controls.Add(cmbQuestion);
            y += 58;

            card.Controls.Add(UI.MakeLabel("Your Answer", x, y, w, 20, 9.5F, true));
            txtAnswer = UI.MakeTextBox(x, y + 20, w, false, 100);
            card.Controls.Add(txtAnswer);
            y += 62;

            btnCreate = UI.MakeButton("Create Account", x, y, 180, 38, UI.Blue);
            btnCreate.Click += btnCreate_Click;
            Button btnCancel = UI.MakeButton("Cancel", x + 190, y, 114, 38, UI.Gray);
            btnCancel.Click += (s, e) => DialogResult = DialogResult.Cancel;
            card.Controls.Add(btnCreate);
            card.Controls.Add(btnCancel);

            AcceptButton = btnCreate;
            CancelButton = btnCancel;

            UI.FinishDialog(this, card, y + 38);
        }

        private void InitializeComponent()
        {

        }

        private void btnCreate_Click(object? sender, EventArgs e)
        {
            string role = rbAdmin.Checked ? "Admin" : "Staff";

            if (txtPassword.Text != txtConfirm.Text)
            {
                UI.Warn("The two passwords do not match.");
                txtConfirm.Focus();
                return;
            }

            btnCreate.Enabled = false;
            try
            {
                string? error = AuthService.Register(
                    txtFullName.Text,
                    txtUsername.Text,
                    txtPassword.Text,
                    role,
                    cmbQuestion.SelectedItem as string ?? string.Empty,
                    txtAnswer.Text,
                    txtAdminCode.Text);

                if (error != null)
                {
                    UI.Warn(error, "Cannot Create Account");
                    return;
                }

                CreatedUsername = txtUsername.Text.Trim();
                CreatedRole = role;
                UI.Info("Account created! You can now sign in as " + role + ".", "Welcome to MASID");
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                UI.DatabaseError(ex);
            }
            finally
            {
                btnCreate.Enabled = true;
            }
        }
    }
}
