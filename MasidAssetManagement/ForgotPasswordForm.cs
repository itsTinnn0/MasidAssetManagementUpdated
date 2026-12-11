namespace MasidAssetManagement
{
    public class ForgotPasswordForm : Form
    {
        private readonly string _initialUsername;
        private string _lookedUpUsername = string.Empty;

        private TextBox txtUsername = null!;
        private Button btnFind = null!;
        private Label lblQuestion = null!;
        private TextBox txtAnswer = null!;
        private TextBox txtNew = null!;
        private TextBox txtConfirm = null!;
        private CheckBox chkShow = null!;
        private Button btnReset = null!;

        public ForgotPasswordForm(string initialUsername = "")
        {
            _initialUsername = initialUsername;
            BuildUi();
        }

        private void BuildUi()
        {
            const int x = 28;
            const int w = 304;
            Panel card = UI.PrepareDialog(this, "MASID - Forgot Password", 360);

            int y = 16;
            card.Controls.Add(UI.MakeLabel("Forgot Password", x, y, w, 30, 15F, true, UI.Slate));
            y += 32;
            card.Controls.Add(UI.MakeLabel("Answer your security question to set a new password.", x, y, w, 20, 9F, false, UI.Gray));
            y += 32;

            // Step 1
            card.Controls.Add(UI.MakeLabel("Step 1 - Your username", x, y, w, 20, 9.5F, true));
            txtUsername = UI.MakeTextBox(x, y + 20, 200, false, 50);
            txtUsername.Text = _initialUsername;
            txtUsername.TextChanged += (s, e) => ResetStepTwo();
            card.Controls.Add(txtUsername);
            btnFind = UI.MakeButton("Find", x + 208, y + 18, 96, 30, UI.Blue);
            btnFind.Click += btnFind_Click;
            card.Controls.Add(btnFind);
            y += 62;

            // Step 2
            card.Controls.Add(UI.MakeLabel("Step 2 - Security question", x, y, w, 20, 9.5F, true));
            lblQuestion = UI.MakeLabel("(Enter your username above and press Find)", x, y + 22, w, 38, 9.5F, false, UI.Gray);
            card.Controls.Add(lblQuestion);
            y += 64;

            card.Controls.Add(UI.MakeLabel("Your Answer", x, y, w, 20, 9.5F, true));
            txtAnswer = UI.MakeTextBox(x, y + 20, w, false, 100);
            card.Controls.Add(txtAnswer);
            y += 56;

            card.Controls.Add(UI.MakeLabel("New Password (min. 8, letters + numbers)", x, y, w, 20, 9.5F, true));
            txtNew = UI.MakeTextBox(x, y + 20, w, true, 64);
            card.Controls.Add(txtNew);
            y += 56;

            card.Controls.Add(UI.MakeLabel("Confirm New Password", x, y, w, 20, 9.5F, true));
            txtConfirm = UI.MakeTextBox(x, y + 20, w, true, 64);
            card.Controls.Add(txtConfirm);
            y += 52;

            chkShow = UI.MakeShowPassword(x, y, txtNew, txtConfirm);
            card.Controls.Add(chkShow);
            y += 34;

            btnReset = UI.MakeButton("Reset Password", x, y, 180, 38, UI.Blue);
            btnReset.Click += btnReset_Click;
            Button btnCancel = UI.MakeButton("Cancel", x + 190, y, 114, 38, UI.Gray);
            btnCancel.Click += (s, e) => DialogResult = DialogResult.Cancel;
            card.Controls.Add(btnReset);
            card.Controls.Add(btnCancel);
            CancelButton = btnCancel;

            ResetStepTwo();
            UI.FinishDialog(this, card, y + 38);
        }

        private void ResetStepTwo()
        {
            _lookedUpUsername = string.Empty;
            lblQuestion.Text = "(Enter your username above and press Find)";
            lblQuestion.ForeColor = UI.Gray;
            txtAnswer.Enabled = false;
            txtNew.Enabled = false;
            txtConfirm.Enabled = false;
            chkShow.Enabled = false;
            btnReset.Enabled = false;
            AcceptButton = btnFind;
        }

        private void btnFind_Click(object? sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            if (username.Length == 0)
            {
                UI.Warn("Please enter your username first.");
                return;
            }

            try
            {
                // Unknown users (and users without a question) get a decoy question, so this screen
                // cannot be used to find out which usernames exist.
                string question = AuthService.GetSecurityQuestion(username) ?? Security.SecurityQuestions[0];

                _lookedUpUsername = username;
                lblQuestion.Text = question;
                lblQuestion.ForeColor = UI.Slate;
                txtAnswer.Enabled = true;
                txtNew.Enabled = true;
                txtConfirm.Enabled = true;
                chkShow.Enabled = true;
                btnReset.Enabled = true;
                AcceptButton = btnReset;
                txtAnswer.Focus();
            }
            catch (Exception ex)
            {
                UI.DatabaseError(ex);
            }
        }

        private void btnReset_Click(object? sender, EventArgs e)
        {
            if (_lookedUpUsername.Length == 0)
            {
                UI.Warn("Please find your account first.");
                return;
            }
            if (txtAnswer.Text.Trim().Length == 0)
            {
                UI.Warn("Please type the answer to your security question.");
                return;
            }
            if (txtNew.Text != txtConfirm.Text)
            {
                UI.Warn("The two new passwords do not match.");
                return;
            }

            btnReset.Enabled = false;
            try
            {
                string? error = AuthService.ResetPasswordWithAnswer(_lookedUpUsername, txtAnswer.Text, txtNew.Text);
                if (error != null)
                {
                    UI.Warn(error, "Cannot Reset Password");
                    txtAnswer.Clear();
                    return;
                }

                UI.Info("Your password has been reset. You can now sign in with the new password.", "Password Reset");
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
                    btnReset.Enabled = true;
                }
            }
        }
    }
}
