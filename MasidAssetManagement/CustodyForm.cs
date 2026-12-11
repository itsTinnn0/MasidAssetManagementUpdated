namespace MasidAssetManagement
{
    public partial class CustodyForm : Form
    {
        public CustodyForm()
        {
            InitializeComponent();
            txtIssueCode.MaxLength = 20;
            txtHolder.MaxLength = 100;
            DatabaseHelper.StyleGrid(dgvDelivered);
            DatabaseHelper.StyleGrid(dgvCustody);
            LoadTables();
        }

        private void LoadTables()
        {
            dgvDelivered.DataSource = DatabaseHelper.GetAssetsByStatus("Delivered");
            dgvCustody.DataSource = DatabaseHelper.GetAssetsByStatus("In Custody");
        }

        private void dgvDelivered_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtIssueCode.Text = dgvDelivered.Rows[e.RowIndex].Cells["Code"].Value?.ToString() ?? "";
            }
        }

        private void btnIssue_Click(object? sender, EventArgs e)
        {
            string? error = Security.ValidateHolder(txtHolder.Text, out string holder);
            if (error != null)
            {
                UI.Warn(error, "Invalid Recipient Name");
                txtHolder.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtIssueCode.Text))
            {
                UI.Warn("Please click a delivered asset in the list (or type its code) first.", "No Asset Selected");
                return;
            }

            Asset? asset = DatabaseHelper.FindAssetByCode(txtIssueCode.Text);
            if (asset == null)
            {
                UI.Warn("Asset not found.", "Not Found");
                return;
            }

            if (asset.Status != "Delivered")
            {
                UI.Warn($"Asset status is '{asset.Status}', must be 'Delivered'.", "Invalid Status");
                LoadTables();
                return;
            }

            if (!UI.Confirm($"Issue this asset to {holder}?\n\n{asset.Code} - {asset.Name}"))
            {
                return;
            }

            if (!DatabaseHelper.TryTransition(asset.Code, "Delivered", "In Custody", holder))
            {
                UI.Warn(UI.StaleMessage, "Already Changed");
                LoadTables();
                return;
            }

            UI.Info($"{asset.Name}\nIssued to: {holder}", "Asset Issued");

            txtIssueCode.Clear();
            txtHolder.Clear();
            LoadTables();
        }

        private void btnReturnOffice_Click(object? sender, EventArgs e)
        {
            // Use the row the user is actually on, and make them confirm it by name
            // (the grid pre-selects the first row, which is easy to return by accident).
            DataGridViewRow? row = dgvCustody.CurrentRow;
            if (row == null || dgvCustody.Rows.Count == 0)
            {
                UI.Warn("Please select an asset in custody from the bottom table.", "No Selection");
                return;
            }

            string code = row.Cells["Code"].Value?.ToString() ?? "";
            string name = row.Cells["Name"].Value?.ToString() ?? "";
            string holder = row.Cells["Holder"].Value?.ToString() ?? "";

            if (!UI.Confirm($"Return this asset to the office?\n\n{code} - {name}\nCurrently held by: {holder}"))
            {
                return;
            }

            if (!DatabaseHelper.TryTransition(code, "In Custody", "Delivered", "-"))
            {
                UI.Warn(UI.StaleMessage, "Already Changed");
                LoadTables();
                return;
            }

            UI.Info($"{name}\nReturned to office.", "Returned");

            LoadTables();
        }
    }
}
