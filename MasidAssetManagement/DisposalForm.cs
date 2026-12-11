namespace MasidAssetManagement
{
    public partial class DisposalForm : Form
    {
        public DisposalForm()
        {
            InitializeComponent();
            txtCode.MaxLength = 20;
            DatabaseHelper.StyleGrid(dgvAssets);
            LoadAllAssets();
        }

        private void LoadAllAssets()
        {
            dgvAssets.DataSource = DatabaseHelper.GetAssetsByStatus("ALL");
        }

        private void dgvAssets_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtCode.Text = dgvAssets.Rows[e.RowIndex].Cells["Code"].Value?.ToString() ?? "";
            }
        }

        private void btnDispose_Click(object? sender, EventArgs e)
        {
            // Disposal is permanent, so it is limited to administrators.
            if (!Session.RequireAdmin())
            {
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

            if (asset.Status != "Delivered" && asset.Status != "Lost")
            {
                UI.Warn(
                    $"Cannot dispose asset.\nCurrent status: {asset.Status}\nOnly Delivered or Lost assets can be disposed.",
                    "Cannot Dispose");
                return;
            }

            if (!UI.Confirm($"Dispose of this asset? This cannot be undone.\n\n{asset.Code} - {asset.Name}\nCurrent status: {asset.Status}",
                    "Confirm Disposal"))
            {
                return;
            }

            if (!DatabaseHelper.TryTransition(asset.Code, new[] { "Delivered", "Lost" }, "Disposed", "-"))
            {
                UI.Warn(UI.StaleMessage, "Already Changed");
                LoadAllAssets();
                return;
            }

            UI.Info($"{asset.Name}\nStatus: Disposed", "Asset Disposed");

            txtCode.Clear();
            LoadAllAssets();
        }
    }
}
