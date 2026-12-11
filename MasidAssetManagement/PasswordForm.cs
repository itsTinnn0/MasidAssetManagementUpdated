namespace MasidAssetManagement
{
    public enum PasswordMode
    {
        SelfChange,   // signed-in user changes their own password (main form "Reset Password")
        Forced,       // required change right after sign-in (default/temporary password)
        AdminReset,   // an admin sets a temporary password for another user
        AdminCode     // an admin changes the Admin Access Code
    }

    public class PasswordForm : Form
    {
        private readonly PasswordMode _mode;
        private readonly int _targetUserId;
        private readonly string _targetUsername;
        private bool _needsQuestion;

        private TextBox? txtCurrent;
        private TextBox txtNew = null!;
        private TextBox txtConfirm = null!;
        private ComboBox? cmbQuestion;
        private TextBox? txtAnswer;
        private Button btnSave = null!;

        public PasswordForm(PasswordMode mode, int targetUserId = 0, string targetUsername = "")
        {
            _mode = mode;
            _targetUserId = targetUserId;
            _targetUsername = targetUsername;

            if (mode == PasswordMode.SelfChange || mode == PasswordMode.Forced)
            {
                UserRecord? me = AuthService.GetUser(Session.UserId);
                _needsQuestion = me != null && string.IsNullOrEmpty(me.SecurityQuestion);
            }

            BuildUi();
        }

        private bool IsSelf => _mode == PasswordMode.SelfChange || _mode == PasswordMode.Forced;

        private void BuildUi()
        {
            const int x = 28;
            const int w = 304;

            string title;
            string info;
            string currentLabel = "Current Password";
            string newLabel = "New Password (min. 8, letters + numbers)";
            string confirmLabel = "Confirm New Password";

            switch (_mode)
            {
                case PasswordMode.Forced:
                    title = "Set a New Password";
                    info = "For your security you must choose a new password before continuing.";
                    break;
                case PasswordMode.AdminReset:
                    title = "Reset Password";
                    info = "Set a temporary password for \"" + _targetUsername + "\". They must choose their own at the next sign-in.";
                    currentLabel = "Your Admin Password (to confirm)";
                    newLabel = "Temporary Password (letters + numbers)";
                    confirmLabel = "Confirm Temporary Password";
                    break;
                case PasswordMode.AdminCode:
                    title = "Change Admin Access Code";
                    info = "This code is required to sign up as an Administrator. Share it only with people you trust.";
                    currentLabel = "Your Admin Password (to confirm)";
                    newLabel = "New Admin Access Code (min. 8, no spaces)";
                    confirmLabel = "Confirm New Admin Access Code";
                    break;
                default:
                    title = "Reset Password";
                    info = "Enter your current password, then choose a new one.";
                    break;
            }

            Panel card = UI.PrepareDialog(this, "MASID - " + title, 360);

            int y = 16;
            card.Controls.Add(UI.MakeLabel(title, x, y, w, 30, 15F, true, UI.Slate));
            y += 34;
            card.Controls.Add(UI.MakeLabel(info, x, y, w, 40, 9F, false, UI.Gray));
            y += 50;

            txtCurrent = null;
            List<TextBox> secretBoxes = new List<TextBox>();

            card.Controls.Add(UI.MakeLabel(currentLabel, x, y, w, 20, 9.5F, true));
            txtCurrent = UI.MakeTextBox(x, y + 20, w, true, 100);
            card.Controls.Add(txtCurrent);
            secretBoxes.Add(txtCurrent);
            y += 56;

            card.Controls.Add(UI.MakeLabel(newLabel, x, y, w, 20, 9.5F, true));
            txtNew = UI.MakeTextBox(x, y + 20, w, true, 64);
            card.Controls.Add(txtNew);
            secretBoxes.Add(txtNew);
            y += 56;

            card.Controls.Add(UI.MakeLabel(confirmLabel, x, y, w, 20, 9.5F, true));
            txtConfirm = UI.MakeTextBox(x, y + 20, w, true, 64);
            card.Controls.Add(txtConfirm);
            secretBoxes.Add(txtConfirm);
            y += 52;

            card.Controls.Add(UI.MakeShowPassword(x, y, secretBoxes.ToArray()));
            y += 32;

            if (IsSelf && _needsQuestion)
            {
                card.Controls.Add(UI.MakeLabel("Security question (for password recovery)", x, y, w, 20, 9.5F, true));
                cmbQuestion = UI.MakeCombo(x, y + 20, w, Security.SecurityQuestions);
                cmbQuestion.SelectedIndex = 0;
                card.Controls.Add(cmbQuestion);
                y += 58;

                card.Controls.Add(UI.MakeLabel("Your Answer", x, y, w, 20, 9.5F, true));
                txtAnswer = UI.MakeTextBox(x, y + 20, w, false, 100);
                card.Controls.Add(txtAnswer);
                y += 62;
            }

            btnSave = UI.MakeButton("Save", x, y, 180, 38, UI.Blue);
            btnSave.Click += btnSave_Click;
            Button btnCancel = UI.MakeButton(_mode == PasswordMode.Forced ? "Log Out" : "Cancel", x + 190, y, 114, 38, UI.Gray);
            btnCancel.Click += (s, e) => DialogResult = DialogResult.Cancel;
            card.Controls.Add(btnSave);
            card.Controls.Add(btnCancel);

            AcceptButton = btnSave;
            CancelButton = btnCancel;

            UI.FinishDialog(this, card, y + 38);
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            string current = txtCurrent?.Text ?? string.Empty;
            string newValue = txtNew.Text;

            if (current.Length == 0)
            {
                UI.Warn(IsSelf ? "Please enter your current password." : "Please enter your own admin password to confirm.");
                return;
            }
            if (newValue != txtConfirm.Text)
            {
                UI.Warn("The two entries do not match.");
                return;
            }

            btnSave.Enabled = false;
            try
            {
                string? error;
                string successMessage;

                switch (_mode)
                {
                    case PasswordMode.AdminReset:
                        if (!Session.RequireAdmin()) return;
                        error = ConfirmAdminPassword(current)
                                ?? AuthService.AdminResetPassword(_targetUserId, newValue);
                        successMessage = "Temporary password set for \"" + _targetUsername +
                                         "\".\nTell them to sign in and choose their own password.";
                        break;

                    case PasswordMode.AdminCode:
                        if (!Session.RequireAdmin()) return;
                        error = ConfirmAdminPassword(current) ?? Security.ValidateAdminCode(newValue);
                        if (error == null)
                        {
                            AuthService.SetAdminCode(newValue);
                        }
                        successMessage = "The Admin Access Code has been changed.";
                        break;

                    default:
                        string? question = null;
                        string? answer = null;
                        if (_needsQuestion && cmbQuestion != null && txtAnswer != null)
                        {
                            question = cmbQuestion.SelectedItem as string;
                            answer = txtAnswer.Text;
                            if (question == null)
                            {
                                UI.Warn("Please choose a security question.");
                                return;
                            }
                        }
                        error = AuthService.ChangeOwnPassword(Session.UserId, current, newValue, question, answer);
                        successMessage = "Your password has been changed.";
                        break;
                }

                if (error != null)
                {
                    UI.Warn(error, "Cannot Save");
                    return;
                }

                UI.Info(successMessage, "Saved");
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                UI.DatabaseError(ex);
            }
            finally
            {
                if (DialogResult != DialogResult.OK)
                {
                    btnSave.Enabled = true;
                }
            }
        }

        // Admins must re-enter their own password before sensitive actions (protects an unattended screen).
        private static string? ConfirmAdminPassword(string password)
        {
            return AuthService.CheckPassword(Session.UserId, password, out string? error) ? null : error;
        }
    }
}
