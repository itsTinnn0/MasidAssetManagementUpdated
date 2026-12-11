namespace MasidAssetManagement
{
    public partial class ApprovalsForm : Form
    {
        public ApprovalsForm()
        {
            InitializeComponent();
            txtCode.MaxLength = 20;
            DatabaseHelper.StyleGrid(dgvPending);
            LoadPending();
        }

        private void LoadPending()
        {
            dgvPending.DataSource = DatabaseHelper.GetAssetsByStatus("Pending");
        }

        private void dgvPending_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtCode.Text = dgvPending.Rows[e.RowIndex].Cells["Code"].Value?.ToString() ?? "";
            }
        }

        private void btnApprove_Click(object? sender, EventArgs e)
        {
            UpdateApprovalStatus("Approved");
        }

        private void btnReject_Click(object? sender, EventArgs e)
        {
            UpdateApprovalStatus("Rejected");
        }

        private void UpdateApprovalStatus(string newStatus)
        {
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

            if (asset.Status != "Pending")
            {
                UI.Warn($"Asset status is '{asset.Status}', must be 'Pending'.", "Invalid Status");
                LoadPending();
                return;
            }

            string verb = newStatus == "Approved" ? "approve" : "reject";
            if (!UI.Confirm($"Do you want to {verb} this asset?\n\n{asset.Code} - {asset.Name}\nCost: ₱{asset.Cost:N2}"))
            {
                return;
            }

            // Only succeeds if the asset is STILL Pending (another admin may have just handled it).
            if (!DatabaseHelper.TryTransition(asset.Code, "Pending", newStatus))
            {
                UI.Warn(UI.StaleMessage, "Already Changed");
                LoadPending();
                return;
            }

            UI.Info($"{asset.Name} {newStatus.ToLower()}.", "Updated");

            txtCode.Clear();
            LoadPending();
        }
    }
}
