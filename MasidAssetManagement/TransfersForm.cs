namespace MasidAssetManagement
{
    public partial class TransfersForm : Form
    {
        public TransfersForm()
        {
            InitializeComponent();
            txtCode.MaxLength = 20;
            txtNewHolder.MaxLength = 100;
            DatabaseHelper.StyleGrid(dgvCustody);
            LoadCustody();
        }

        private void LoadCustody()
        {
            dgvCustody.DataSource = DatabaseHelper.GetAssetsByStatus("In Custody");
        }

        private void dgvCustody_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtCode.Text = dgvCustody.Rows[e.RowIndex].Cells["Code"].Value?.ToString() ?? "";
            }
        }

        private void btnTransfer_Click(object? sender, EventArgs e)
        {
            string? error = Security.ValidateHolder(txtNewHolder.Text, out string newHolder);
            if (error != null)
            {
                UI.Warn(error, "Invalid Name");
                txtNewHolder.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCode.Text))
            {
                UI.Warn("Please click an asset in the list (or type its code) first.", "No Asset Selected");
                return;
            }

            Asset? asset = DatabaseHelper.FindAssetByCode(txtCode.Text);
            if (asset == null)
            {
                UI.Warn("Asset not found.", "Not Found");
                return;
            }

            if (asset.Status != "In Custody")
            {
                UI.Warn($"Asset status is '{asset.Status}', must be 'In Custody'.", "Invalid Status");
                LoadCustody();
                return;
            }

            string previousHolder = asset.Holder;

            if (string.Equals(previousHolder, newHolder, StringComparison.OrdinalIgnoreCase))
            {
                UI.Warn($"{newHolder} already holds this asset. Enter a different person.", "Same Holder");
                return;
            }

            if (!UI.Confirm($"Transfer this asset?\n\n{asset.Code} - {asset.Name}\nFrom: {previousHolder}\nTo: {newHolder}"))
            {
                return;
            }

            // Stays 'In Custody'; only succeeds if it is still In Custody right now.
            if (!DatabaseHelper.TryTransition(asset.Code, "In Custody", "In Custody", newHolder))
            {
                UI.Warn(UI.StaleMessage, "Already Changed");
                LoadCustody();
                return;
            }

            UI.Info($"{asset.Name}\nFrom: {previousHolder}\nTo: {newHolder}", "Transfer Complete");

            txtCode.Clear();
            txtNewHolder.Clear();
            LoadCustody();
        }
    }
}
