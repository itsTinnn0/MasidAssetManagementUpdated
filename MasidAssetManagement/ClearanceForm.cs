using System.Data;
using System.Text;
using Microsoft.Data.SqlClient;

namespace MasidAssetManagement
{
    public partial class ClearanceForm : Form
    {
        public ClearanceForm()
        {
            InitializeComponent();
            txtPersonName.MaxLength = 100;
            lblResultDetail.Text = "Checks all assets still In Custody, Borrowed or reported Lost under the person's name.";
            DatabaseHelper.StyleGrid(dgvUnreturned);
        }

        private void btnCheck_Click(object? sender, EventArgs e)
        {
            string personName = Security.NormalizeName(txtPersonName.Text);
            if (personName.Length == 0 || personName == "-")
            {
                UI.Warn("Please enter a person's name.", "Missing Input");
                return;
            }

            // In Custody, Borrowed AND Lost: a person who reported an asset lost is still accountable for it.
            DataTable unreturned = DatabaseHelper.GetTable(
                @"SELECT Code, Name, Category, Cost, Status, Holder
                  FROM dbo.Assets
                  WHERE Status IN ('In Custody', 'Borrowed', 'Lost')
                    AND LOWER(Holder) = LOWER(@Holder)
                  ORDER BY Code ASC",
                new SqlParameter("@Holder", personName)
            );

            dgvUnreturned.DataSource = unreturned;

            if (unreturned.Rows.Count > 0)
            {
                ShowResult(Color.FromArgb(254, 226, 226), Color.FromArgb(153, 27, 27),
                    $"{personName} — Status: NOT CLEARED",
                    $"{unreturned.Rows.Count} asset(s) to return or account for.");
                return;
            }

            // No exact match: warn if a similar name still holds assets (typo or "Maria" vs "Maria Santos").
            string similarNames = FindSimilarHolders(personName);
            if (similarNames.Length > 0)
            {
                ShowResult(Color.FromArgb(254, 243, 199), Color.FromArgb(146, 64, 14),
                    $"{personName} — No exact match found",
                    "Similar names still hold assets: " + similarNames + ". Check the spelling before clearing.");
                return;
            }

            ShowResult(Color.FromArgb(220, 252, 231), Color.FromArgb(22, 101, 52),
                $"{personName} — Status: CLEARED",
                "No unreturned assets.");
        }

        private string FindSimilarHolders(string personName)
        {
            // Escape LIKE wildcards in what the user typed
            StringBuilder escaped = new StringBuilder();
            foreach (char c in personName)
            {
                if (c == '\\' || c == '%' || c == '_' || c == '[')
                {
                    escaped.Append('\\');
                }
                escaped.Append(c);
            }

            DataTable similar = DatabaseHelper.GetTable(
                @"SELECT DISTINCT TOP 5 Holder
                  FROM dbo.Assets
                  WHERE Status IN ('In Custody', 'Borrowed', 'Lost')
                    AND Holder <> '-'
                    AND Holder LIKE @Like ESCAPE '\'",
                new SqlParameter("@Like", "%" + escaped + "%")
            );

            List<string> names = new List<string>();
            foreach (DataRow row in similar.Rows)
            {
                names.Add(row["Holder"].ToString() ?? "");
            }
            return string.Join(", ", names);
        }

        private void ShowResult(Color back, Color fore, string title, string detail)
        {
            pnlResult.BackColor = back;
            lblResultTitle.ForeColor = fore;
            lblResultTitle.Text = title;
            lblResultDetail.ForeColor = fore;
            lblResultDetail.Text = detail;
        }
    }
}
