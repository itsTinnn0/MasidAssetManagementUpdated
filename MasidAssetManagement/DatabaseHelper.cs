using System.Data;
using Microsoft.Data.SqlClient;

namespace MasidAssetManagement
{
    public static class DatabaseHelper
    {
        public static string ConnectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=MasidAssetDB;Trusted_Connection=True;TrustServerCertificate=True;Connect Timeout=10;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public static DataTable GetTable(string query, params SqlParameter[] parameters)
        {
            DataTable table = new DataTable();
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }

                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(table);
                }
            }
            return table;
        }

        public static int ExecuteQuery(string query, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static object? ExecuteScalar(string query, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = GetConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                if (parameters != null && parameters.Length > 0)
                {
                    cmd.Parameters.AddRange(parameters);
                }

                conn.Open();
                return cmd.ExecuteScalar();
            }
        }

        public static SqlParameter Param(string name, object? value)
        {
            return new SqlParameter(name, value ?? DBNull.Value);
        }

        public static string AddAsset(string name, string category, decimal cost)
        {
            const string sql = @"
SET NOCOUNT ON;
BEGIN TRY
    BEGIN TRAN;
    DECLARE @Id INT;
    INSERT INTO dbo.Assets (Code, Name, Category, Cost, Status, Holder)
    VALUES (LEFT(CONVERT(NVARCHAR(36), NEWID()), 20), @Name, @Category, @Cost, 'Pending', '-');
    SET @Id = SCOPE_IDENTITY();
    UPDATE dbo.Assets
       SET Code = 'A' + CASE WHEN @Id < 1000 THEN RIGHT('000' + CAST(@Id AS NVARCHAR(10)), 3)
                             ELSE CAST(@Id AS NVARCHAR(10)) END
     WHERE AssetId = @Id;
    SELECT Code FROM dbo.Assets WHERE AssetId = @Id;
    COMMIT TRAN;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRAN;
    THROW;
END CATCH";

            object? result = ExecuteScalar(sql,
                new SqlParameter("@Name", name),
                new SqlParameter("@Category", category),
                new SqlParameter("@Cost", SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = cost });
            return Convert.ToString(result) ?? string.Empty;
        }


        public static bool TryTransition(string code, string fromStatus, string toStatus, string? newHolder = null)
        {
            return TryTransition(code, new[] { fromStatus }, toStatus, newHolder);
        }

        public static bool TryTransition(string code, string[] fromStatuses, string toStatus, string? newHolder = null)
        {
            List<SqlParameter> parameters = new List<SqlParameter>
            {
                new SqlParameter("@NewStatus", toStatus),
                new SqlParameter("@Code", code)
            };

            List<string> placeholders = new List<string>();
            for (int i = 0; i < fromStatuses.Length; i++)
            {
                placeholders.Add("@From" + i);
                parameters.Add(new SqlParameter("@From" + i, fromStatuses[i]));
            }

            string holderClause = string.Empty;
            if (newHolder != null)
            {
                holderClause = ", Holder = @NewHolder";
                parameters.Add(new SqlParameter("@NewHolder", newHolder));
            }

            string sql = "UPDATE dbo.Assets SET Status = @NewStatus" + holderClause +
                         " WHERE Code = @Code AND Status IN (" + string.Join(", ", placeholders) + ")";

            return ExecuteQuery(sql, parameters.ToArray()) > 0;
        }

        public static DataTable GetAssetsByStatus(string status)
        {
            if (status == "ALL")
            {
                return GetTable("SELECT Code, Name, Category, Cost, Status, Holder FROM dbo.Assets ORDER BY Code ASC");
            }

            return GetTable(
                "SELECT Code, Name, Category, Cost, Status, Holder FROM dbo.Assets WHERE Status = @Status ORDER BY Code ASC",
                new SqlParameter("@Status", status)
            );
        }

        public static Asset? FindAssetByCode(string code)
        {
            DataTable dt = GetTable(
                "SELECT AssetId, Code, Name, Category, Cost, Status, Holder FROM dbo.Assets WHERE UPPER(Code) = UPPER(@Code)",
                new SqlParameter("@Code", code.Trim())
            );

            if (dt.Rows.Count == 0)
            {
                return null;
            }

            DataRow row = dt.Rows[0];
            return new Asset
            {
                AssetId = Convert.ToInt32(row["AssetId"]),
                Code = row["Code"].ToString() ?? string.Empty,
                Name = row["Name"].ToString() ?? string.Empty,
                Category = row["Category"].ToString() ?? string.Empty,
                Cost = Convert.ToDecimal(row["Cost"]),
                Status = row["Status"].ToString() ?? string.Empty,
                Holder = row["Holder"].ToString() ?? "-"
            };
        }

        public static void StyleGrid(DataGridView grid)
        {
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.RowHeadersVisible = false;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grid.ColumnHeadersHeight = 34;
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            grid.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            grid.RowTemplate.Height = 30;

            grid.DataBindingComplete += (s, e) =>
            {
                if (grid.Columns.Contains("Cost"))
                {
                    grid.Columns["Cost"]!.DefaultCellStyle.Format = "N2";
                    grid.Columns["Cost"]!.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
            };
        }
    }
}
