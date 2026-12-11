namespace MasidAssetManagement
{
    internal static class UI
    {
        public static readonly Color Blue = Color.FromArgb(37, 99, 235);
        public static readonly Color Slate = Color.FromArgb(30, 41, 59);
        public static readonly Color Gray = Color.FromArgb(100, 116, 139);
        public static readonly Color PageBack = Color.FromArgb(241, 245, 249);
        public static readonly Color TextDark = Color.FromArgb(51, 65, 85);
        public static readonly Color Red = Color.FromArgb(220, 38, 38);
        public static readonly Color Green = Color.FromArgb(22, 163, 74);

        public const string StaleMessage =
            "This asset was changed by someone else a moment ago, so nothing was saved.\n" +
            "The list has been refreshed - please check the new status and try again.";

        public static void Info(string message, string title = "MASID") =>
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);

        public static void Warn(string message, string title = "Please Check") =>
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);

        public static void Error(string message, string title = "Error") =>
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);

        public static bool Confirm(string message, string title = "Please Confirm") =>
            MessageBox.Show(message, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) == DialogResult.Yes;

        public static void DatabaseError(Exception ex)
        {
            Error("Could not reach the database:\n" + ex.Message +
                  "\n\nPlease make sure SQL Server is running and Database\\MasidAssetDB.sql has been executed.",
                "Database Error");
        }

        public static Label MakeLabel(string text, int x, int y, int w, int h = 20, float size = 9.5F,
            bool bold = false, Color? color = null)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(w, h),
                Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = color ?? TextDark
            };
        }

        public static TextBox MakeTextBox(int x, int y, int w, bool password = false, int maxLength = 100)
        {
            return new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(w, 26),
                Font = new Font("Segoe UI", 10.5F),
                MaxLength = maxLength,
                UseSystemPasswordChar = password
            };
        }

        public static Button MakeButton(string text, int x, int y, int w, int h, Color back)
        {
            Button b = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(w, h),
                BackColor = back,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        public static ComboBox MakeCombo(int x, int y, int w, IEnumerable<string> items)
        {
            ComboBox c = new ComboBox
            {
                Location = new Point(x, y),
                Size = new Size(w, 28),
                Font = new Font("Segoe UI", 10F),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            foreach (string item in items)
            {
                c.Items.Add(item);
            }
            return c;
        }

        public static CheckBox MakeShowPassword(int x, int y, params TextBox[] boxes)
        {
            CheckBox chk = new CheckBox
            {
                Text = "Show password",
                Location = new Point(x, y),
                Size = new Size(160, 22),
                Font = new Font("Segoe UI", 9F),
                ForeColor = Gray
            };
            chk.CheckedChanged += (s, e) =>
            {
                foreach (TextBox b in boxes)
                {
                    b.UseSystemPasswordChar = !chk.Checked;
                }
            };
            return chk;
        }

        public static Panel PrepareDialog(Form form, string title, int cardWidth)
        {
            form.SuspendLayout();
            form.Font = new Font("Segoe UI", 9F);
            form.AutoScaleDimensions = new SizeF(96F, 96F);
            form.AutoScaleMode = AutoScaleMode.Dpi;
            form.Text = title;
            form.FormBorderStyle = FormBorderStyle.FixedDialog;
            form.MaximizeBox = false;
            form.MinimizeBox = false;
            form.ShowInTaskbar = false;
            form.StartPosition = FormStartPosition.CenterParent;
            form.BackColor = PageBack;

            Panel card = new Panel
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(20, 20),
                Size = new Size(cardWidth, 100)
            };
            form.Controls.Add(card);
            return card;
        }

        public static void FinishDialog(Form form, Panel card, int contentBottom)
        {
            card.Height = contentBottom + 22;
            form.ClientSize = new Size(card.Width + 40, card.Height + 40);
            form.ResumeLayout(false);
            form.PerformLayout();
        }
    }
}
