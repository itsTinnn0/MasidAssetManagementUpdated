namespace MasidAssetManagement
{
    public partial class ProcurementForm : Form
    {
        public ProcurementForm()
        {
            InitializeComponent();
            txtCode.MaxLength = 20;
            DatabaseHelper.StyleGrid(dgvApproved);
            LoadApproved();
        }

        private void LoadApproved()
        {
            dgvApproved.DataSource = DatabaseHelper.GetAssetsByStatus("Approved");
        }

        private void dgvApproved_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtCode.Text = dgvApproved.Rows[e.RowIndex].Cells["Code"].Value?.ToString() ?? "";
            }
        }

        private void btnDeliver_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCode.Text))
            {
                UI.Warn("Please click an approved asset in the list (or type its code) first.", "No Asset Selected");
                return;
            }

            Asset? asset = DatabaseHelper.FindAssetByCode(txtCode.Text);
            if (asset == null)
            {
                UI.Warn("Asset not found.", "Not Found");
                return;
            }

            if (asset.Status != "Approved")
            {
                UI.Warn($"Asset status is '{asset.Status}', must be 'Approved'.", "Invalid Status");
                LoadApproved();
                return;
            }

            if (!DatabaseHelper.TryTransition(asset.Code, "Approved", "Delivered"))
            {
                UI.Warn(UI.StaleMessage, "Already Changed");
                LoadApproved();
                return;
            }

            UI.Info($"{asset.Name}\nMarked as delivered.", "Delivered");

            txtCode.Clear();
            LoadApproved();
        }
    }
}
