using System.Data;

namespace MasidAssetManagement
{
    public class DatabaseNotUpgradedException : Exception
    {
        public DatabaseNotUpgradedException(string message) : base(message) { }
    }

    public static class DatabaseInitializer
    {
        public const string DefaultAdminUsername = "juan";
        public const string DefaultAdminPassword = "1234";
        public const string DefaultAdminCode = "MasidAdmin2026"; //Default admin access code

        public static void Initialize()
        {
            object? ready = DatabaseHelper.ExecuteScalar(@"
SELECT CASE WHEN OBJECT_ID(N'dbo.Users', N'U') IS NOT NULL
             AND OBJECT_ID(N'dbo.AppSettings', N'U') IS NOT NULL
             AND COL_LENGTH(N'dbo.Users', N'Password') IS NOT NULL
             AND COL_LENGTH(N'dbo.Users', N'PasswordHash') IS NOT NULL
             AND COL_LENGTH(N'dbo.Users', N'Role') IS NOT NULL
             AND COL_LENGTH(N'dbo.Users', N'FailedAttempts') IS NOT NULL
             AND COL_LENGTH(N'dbo.Users', N'MustChangePassword') IS NOT NULL
            THEN 1 ELSE 0 END");

            if (Convert.ToInt32(ready) != 1)
            {
                throw new DatabaseNotUpgradedException(
                    "The database has not been upgraded yet.\n\n" +
                    "Open SQL Server Management Studio and run the updated script:\n" +
                    "Database\\MasidAssetDB.sql\n\nThen start the program again.");
            }

            UpgradeLegacyPasswords();
            EnsureDefaultAdmin();
            EnsureAdminCode();
        }

        private static void UpgradeLegacyPasswords()
        {
            DataTable legacy = DatabaseHelper.GetTable(
                "SELECT UserId, Password FROM dbo.Users WHERE PasswordHash IS NULL AND Password IS NOT NULL");

            foreach (DataRow row in legacy.Rows)
            {
                Security.HashSecret(row["Password"].ToString() ?? string.Empty, out string hash, out string salt);
                DatabaseHelper.ExecuteQuery(
                    @"UPDATE dbo.Users
                         SET PasswordHash = @H, PasswordSalt = @S, Password = NULL, MustChangePassword = 1
                       WHERE UserId = @Id",
                    DatabaseHelper.Param("@H", hash),
                    DatabaseHelper.Param("@S", salt),
                    DatabaseHelper.Param("@Id", Convert.ToInt32(row["UserId"])));
            }
        }

        private static void EnsureDefaultAdmin()
        {
            object? count = DatabaseHelper.ExecuteScalar("SELECT COUNT(*) FROM dbo.Users");
            if (Convert.ToInt32(count) == 0)
            {
                AuthService.InsertUser("Juan Dela Cruz", DefaultAdminUsername, DefaultAdminPassword,
                    "Admin", null, null, true);
            }
        }

        private static void EnsureAdminCode()
        {
            if (!AuthService.IsAdminCodeConfigured())
            {
                AuthService.SetAdminCode(DefaultAdminCode, true);
            }
        }
    }
}
