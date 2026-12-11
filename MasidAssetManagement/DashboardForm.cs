using System.Data;
using System.Text;

namespace MasidAssetManagement
{
    public partial class DashboardForm : Form
    {
        private DataView? assetView;

        public DashboardForm()
        {
            InitializeComponent();
            DatabaseHelper.StyleGrid(dgvAssets);
            LoadDashboard();
        }

        private void LoadDashboard()
        {
            try
            {
                DataTable all = DatabaseHelper.GetAssetsByStatus("ALL");
                assetView = new DataView(all);
                dgvAssets.DataSource = assetView;
                ApplySearch();

                int totalAssets = all.Rows.Count;
                decimal totalCost = 0;
                foreach (DataRow row in all.Rows)
                {
                    totalCost += Convert.ToDecimal(row["Cost"]);
                }

                flpCards.Controls.Clear();
                flpCards.Controls.Add(CreateStatCard("Total Assets", totalAssets.ToString(), Color.FromArgb(37, 99, 235)));
                flpCards.Controls.Add(CreateStatCard("Total Value", "₱" + totalCost.ToString("N2"), Color.FromArgb(16, 185, 129)));
                flpCards.Controls.Add(CreateStatCard("Pending", CountStatus(all, "Pending").ToString(), Color.FromArgb(245, 158, 11)));
                flpCards.Controls.Add(CreateStatCard("Approved", CountStatus(all, "Approved").ToString(), Color.FromArgb(14, 165, 233)));
                flpCards.Controls.Add(CreateStatCard("Rejected", CountStatus(all, "Rejected").ToString(), Color.FromArgb(239, 68, 68)));
                flpCards.Controls.Add(CreateStatCard("Delivered", CountStatus(all, "Delivered").ToString(), Color.FromArgb(99, 102, 241)));
                flpCards.Controls.Add(CreateStatCard("In Custody", CountStatus(all, "In Custody").ToString(), Color.FromArgb(22, 163, 74)));
                flpCards.Controls.Add(CreateStatCard("Borrowed", CountStatus(all, "Borrowed").ToString(), Color.FromArgb(168, 85, 247)));
                flpCards.Controls.Add(CreateStatCard("Lost", CountStatus(all, "Lost").ToString(), Color.FromArgb(220, 38, 38)));
                flpCards.Controls.Add(CreateStatCard("Disposed", CountStatus(all, "Disposed").ToString(), Color.FromArgb(100, 116, 139)));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading dashboard: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int CountStatus(DataTable dt, string status)
        {
            int count = 0;
            foreach (DataRow row in dt.Rows)
            {
                if (string.Equals(row["Status"].ToString(), status, StringComparison.OrdinalIgnoreCase))
                {
                    count++;
                }
            }
            return count;
        }

        private Panel CreateStatCard(string title, string value, Color accentColor)
        {
            Panel card = new Panel
            {
                Size = new Size(162, 86),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 0, 10, 10)
            };

            Panel strip = new Panel
            {
                Size = new Size(162, 4),
                BackColor = accentColor,
                Dock = DockStyle.Top
            };

            Label lblCardTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 116, 139),
                Location = new Point(10, 14),
                Size = new Size(140, 20)
            };

            Label lblCardValue = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 13F, FontStyle.Bold),
                ForeColor = Color.FromArgb(15, 23, 42),
                Location = new Point(10, 40),
                Size = new Size(142, 30)
            };

            card.Controls.Add(lblCardValue);
            card.Controls.Add(lblCardTitle);
            card.Controls.Add(strip);
            return card;
        }

        private void btnRefresh_Click(object? sender, EventArgs e)
        {
            LoadDashboard();
        }

        private void txtSearch_TextChanged(object? sender, EventArgs e)
        {
            ApplySearch();
        }

        // Filters the grid by asset code, name, category, status or holder (person).
        private void ApplySearch()
        {
            if (assetView == null)
            {
                return;
            }

            string text = txtSearch.Text.Trim();
            if (text.Length == 0)
            {
                assetView.RowFilter = string.Empty;
                return;
            }

            StringBuilder safe = new StringBuilder();
            foreach (char c in text)
            {
                switch (c)
                {
                    case '\'':
                        safe.Append("''");
                        break;
                    case '[':
                    case ']':
                    case '*':
                    case '%':
                        safe.Append('[').Append(c).Append(']');
                        break;
                    default:
                        safe.Append(c);
                        break;
                }
            }

            string t = safe.ToString();
            assetView.RowFilter =
                $"Code LIKE '%{t}%' OR Name LIKE '%{t}%' OR Category LIKE '%{t}%' OR Status LIKE '%{t}%' OR Holder LIKE '%{t}%'";
        }
    }
}
