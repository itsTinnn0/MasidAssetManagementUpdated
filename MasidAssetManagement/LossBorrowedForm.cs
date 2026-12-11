namespace MasidAssetManagement
{
    public partial class LossBorrowedForm : Form
    {
        public LossBorrowedForm()
        {
            InitializeComponent();
            txtCode.MaxLength = 20;
            txtBorrower.MaxLength = 100;
            DatabaseHelper.StyleGrid(dgvAssets);
            cmbFilter.SelectedIndex = 0;
            LoadFiltered();
        }

        private void LoadFiltered()
        {
            string filter = cmbFilter.SelectedItem?.ToString() ?? "ALL";
            dgvAssets.DataSource = DatabaseHelper.GetAssetsByStatus(filter);
        }

        private void cmbFilter_SelectedIndexChanged(object? sender, EventArgs e)
        {
            LoadFiltered();
        }

        private void dgvAssets_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtCode.Text = dgvAssets.Rows[e.RowIndex].Cells["Code"].Value?.ToString() ?? "";
            }
        }

        // Looks the asset up and checks it is in the status this action needs.
        // Returns null (after telling the user why) when the action cannot go ahead.
        private Asset? GetAssetInStatus(string requiredStatus)
        {
            if (string.IsNullOrWhiteSpace(txtCode.Text))
            {
                UI.Warn("Please click an asset in the list (or type its code) first.", "No Asset Selected");
                return null;
            }

            Asset? asset = DatabaseHelper.FindAssetByCode(txtCode.Text);
            if (asset == null)
            {
                UI.Warn("Asset not found.", "Not Found");
                return null;
            }

            if (asset.Status != requiredStatus)
            {
                UI.Warn($"Asset status is '{asset.Status}', must be '{requiredStatus}'.", "Invalid Status");
                LoadFiltered();
                return null;
            }

            return asset;
        }

        private void ReportStale()
        {
            UI.Warn(UI.StaleMessage, "Already Changed");
            LoadFiltered();
        }

        // [1] Report lost (In Custody -> Lost)
        private void btnReportLost_Click(object? sender, EventArgs e)
        {
            Asset? asset = GetAssetInStatus("In Custody");
            if (asset == null) return;

            if (!UI.Confirm($"Report this asset as LOST?\n\n{asset.Code} - {asset.Name}\nLast holder: {asset.Holder}\n\n" +
                            "The holder will still be listed as responsible for it in the Clearance check."))
            {
                return;
            }

            if (!DatabaseHelper.TryTransition(asset.Code, "In Custody", "Lost"))
            {
                ReportStale();
                return;
            }

            UI.Info($"{asset.Name}\nReported as lost.\nLast holder: {asset.Holder}", "Reported Lost");

            txtCode.Clear();
            LoadFiltered();
        }

        // [2] Lend asset (Delivered -> Borrowed)
        private void btnLend_Click(object? sender, EventArgs e)
        {
            string? error = Security.ValidateHolder(txtBorrower.Text, out string borrower);
            if (error != null)
            {
                UI.Warn(error, "Invalid Borrower Name");
                txtBorrower.Focus();
                return;
            }

            Asset? asset = GetAssetInStatus("Delivered");
            if (asset == null) return;

            if (!UI.Confirm($"Lend this asset to {borrower}?\n\n{asset.Code} - {asset.Name}"))
            {
                return;
            }

            if (!DatabaseHelper.TryTransition(asset.Code, "Delivered", "Borrowed", borrower))
            {
                ReportStale();
                return;
            }

            UI.Info($"{asset.Name}\nLent to: {borrower}", "Asset Borrowed");

            txtCode.Clear();
            txtBorrower.Clear();
            LoadFiltered();
        }

        // [3] Return borrowed asset (Borrowed -> Delivered)
        private void btnReturnBorrowed_Click(object? sender, EventArgs e)
        {
            Asset? asset = GetAssetInStatus("Borrowed");
            if (asset == null) return;

            if (!UI.Confirm($"Mark this asset as returned by {asset.Holder}?\n\n{asset.Code} - {asset.Name}"))
            {
                return;
            }

            if (!DatabaseHelper.TryTransition(asset.Code, "Borrowed", "Delivered", "-"))
            {
                ReportStale();
                return;
            }

            UI.Info($"{asset.Name}\nReturned to office.", "Returned");

            txtCode.Clear();
            LoadFiltered();
        }

        // [4] Mark lost asset as found
        private void btnMarkFound_Click(object? sender, EventArgs e)
        {
            Asset? asset = GetAssetInStatus("Lost");
            if (asset == null) return;

            bool hasHolder = !string.IsNullOrWhiteSpace(asset.Holder) && asset.Holder != "-";

            string newStatus;
            string newHolder;

            if (hasHolder)
            {
                DialogResult answer = MessageBox.Show(
                    $"Return to last holder ({asset.Holder})?\n\nYes = Back to In Custody\nNo = Back to office (Delivered)",
                    "Lost Asset Found",
                    MessageBoxButtons.YesNoCancel,
                    MessageBoxIcon.Question
                );

                if (answer == DialogResult.Cancel)
                {
                    return;
                }

                if (answer == DialogResult.Yes)
                {
                    newStatus = "In Custody";
                    newHolder = asset.Holder;
                }
                else
                {
                    newStatus = "Delivered";
                    newHolder = "-";
                }
            }
            else
            {
                newStatus = "Delivered";
                newHolder = "-";
            }

            if (!DatabaseHelper.TryTransition(asset.Code, "Lost", newStatus, newHolder))
            {
                ReportStale();
                return;
            }

            UI.Info($"{asset.Name}\nFound ({newStatus})", "Asset Found");

            txtCode.Clear();
            LoadFiltered();
        }
    }
}
