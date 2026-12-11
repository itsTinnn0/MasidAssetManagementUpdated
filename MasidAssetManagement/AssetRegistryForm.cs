namespace MasidAssetManagement
{
    public partial class AssetRegistryForm : Form
    {
        public AssetRegistryForm()
        {
            InitializeComponent();

            txtName.MaxLength = 150;
            txtCategory.MaxLength = 100;
            txtCost.MaxLength = 15;

            DatabaseHelper.StyleGrid(dgvAssets);
            LoadAssets();
        }

        private void LoadAssets()
        {
            dgvAssets.DataSource = DatabaseHelper.GetAssetsByStatus("ALL");
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            string? error = Security.ValidateAssetText(txtName.Text, "asset name", 150, out string name);
            if (error != null)
            {
                UI.Warn(error, "Invalid Asset Name");
                txtName.Focus();
                return;
            }

            error = Security.ValidateAssetText(txtCategory.Text, "category", 100, out string category);
            if (error != null)
            {
                UI.Warn(error, "Invalid Category");
                txtCategory.Focus();
                return;
            }

            error = Security.ValidateCost(txtCost.Text, out decimal cost);
            if (error != null)
            {
                UI.Warn(error, "Invalid Cost");
                txtCost.Focus();
                return;
            }

            string code = DatabaseHelper.AddAsset(name, category, cost);

            UI.Info($"Added! Code: {code}\nStatus: Pending (Awaiting approval)", "Asset Registered");

            ClearFields();
            LoadAssets();
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtName.Clear();
            txtCategory.Clear();
            txtCost.Clear();
            txtName.Focus();
        }
    }
}
