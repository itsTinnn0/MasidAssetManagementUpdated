namespace MasidAssetManagement
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();

            // Only the words "Sign Up" are the clickable link
            int start = lnkSignUp.Text.IndexOf("Sign Up", StringComparison.Ordinal);
            if (start >= 0)
            {
                lnkSignUp.LinkArea = new LinkArea(start, "Sign Up".Length);
            }
        }

        private string SelectedRole => rbAdmin.Checked ? "Admin" : "Staff";

        private void chkShowPassword_CheckedChanged(object? sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void btnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                UI.Warn("Please enter both username and password.", "Missing Input");
                return;
            }

            btnLogin.Enabled = false;
            try
            {
                LoginResult result = AuthService.Login(username, password, SelectedRole);

                switch (result.Status)
                {
                    case LoginStatus.Success:
                        CompleteLogin(result.User!);
                        return;

                    case LoginStatus.Locked:
                        UI.Warn("Too many failed attempts. This account is temporarily locked.\n" +
                                "Please try again in " + AuthService.FormatWait(result.LockSeconds) + ".",
                            "Account Locked");
                        break;

                    case LoginStatus.Inactive:
                        UI.Warn("This account has been deactivated. Please contact an Administrator.",
                            "Account Deactivated");
                        break;

                    case LoginStatus.WrongRole:
                        UI.Warn("This account is registered as " + result.ActualRole + ".\n" +
                                "Please choose \"" + result.ActualRole + "\" under \"Sign in as\" and try again.",
                            "Wrong Account Type");
                        break;

                    default:
                        UI.Error("Wrong username or password.", "Login Failed");
                        break;
                }

                txtPassword.Clear();
                txtPassword.Focus();
            }
            catch (Exception ex)
            {
                UI.DatabaseError(ex);
            }
            finally
            {
                btnLogin.Enabled = true;
            }
        }

        private void CompleteLogin(UserRecord user)
        {
            Session.Start(user);

            // First sign-in after sign-up by an admin reset, or after upgrading from v1: must choose a new password.
            if (user.MustChangePassword)
            {
                using (PasswordForm form = new PasswordForm(PasswordMode.Forced))
                {
                    if (form.ShowDialog(this) != DialogResult.OK)
                    {
                        Session.End();
                        txtPassword.Clear();
                        txtPassword.Focus();
                        return;
                    }
                }
            }

            DialogResult = DialogResult.OK;
        }

        private void lnkForgot_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
        {
            using (ForgotPasswordForm form = new ForgotPasswordForm(txtUsername.Text.Trim()))
            {
                form.ShowDialog(this);
            }
            txtPassword.Clear();
        }

        private void lnkSignUp_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
        {
            using (SignUpForm form = new SignUpForm())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    txtUsername.Text = form.CreatedUsername;
                    rbAdmin.Checked = form.CreatedRole == "Admin";
                    rbStaff.Checked = form.CreatedRole != "Admin";
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
        }

        private void btnExit_Click(object? sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }
    }
}
