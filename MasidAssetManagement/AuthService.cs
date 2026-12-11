using System.Data;
using Microsoft.Data.SqlClient;

namespace MasidAssetManagement
{
    public class UserRecord
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = "Staff";
        public bool IsActive { get; set; } = true;
        public bool MustChangePassword { get; set; }
        public string? SecurityQuestion { get; set; }
    }

    public enum LoginStatus { Success, InvalidCredentials, Locked, Inactive, WrongRole }

    public class LoginResult
    {
        public LoginStatus Status { get; set; }
        public UserRecord? User { get; set; }
        public int LockSeconds { get; set; }
        public string? ActualRole { get; set; }
    }

    public static class AuthService
    {
        public const int MaxFailedAttempts = 5;
        public const int LockoutMinutes = 5;

        private const string GenericResetFailure =
            "The password could not be reset. Check your username and security answer, " +
            "or ask an Administrator to reset it for you.";

        private const string UserColumns =
            @"UserId, Username, FullName, Role, PasswordHash, PasswordSalt, IsActive, MustChangePassword,
              SecurityQuestion, SecurityAnswerHash, SecurityAnswerSalt,
              CASE WHEN LockoutUntil IS NOT NULL AND LockoutUntil > SYSDATETIME()
                   THEN DATEDIFF(SECOND, SYSDATETIME(), LockoutUntil) ELSE 0 END AS LockSeconds";

        private static int _adminCodeFailures;
        private static DateTime _adminCodeLockedUntil = DateTime.MinValue;

        private static DataRow? GetRowByUsername(string username)
        {
            DataTable dt = DatabaseHelper.GetTable(
                "SELECT " + UserColumns + " FROM dbo.Users WHERE Username = @Username",
                DatabaseHelper.Param("@Username", username));
            return dt.Rows.Count == 0 ? null : dt.Rows[0];
        }

        private static DataRow? GetRowById(int userId)
        {
            DataTable dt = DatabaseHelper.GetTable(
                "SELECT " + UserColumns + " FROM dbo.Users WHERE UserId = @Id",
                DatabaseHelper.Param("@Id", userId));
            return dt.Rows.Count == 0 ? null : dt.Rows[0];
        }

        private static UserRecord ToUser(DataRow row)
        {
            return new UserRecord
            {
                UserId = Convert.ToInt32(row["UserId"]),
                Username = row["Username"].ToString() ?? string.Empty,
                FullName = row["FullName"].ToString() ?? string.Empty,
                Role = row["Role"].ToString() ?? "Staff",
                IsActive = Convert.ToBoolean(row["IsActive"]),
                MustChangePassword = Convert.ToBoolean(row["MustChangePassword"]),
                SecurityQuestion = row["SecurityQuestion"] as string
            };
        }

        public static UserRecord? GetUser(int userId)
        {
            DataRow? row = GetRowById(userId);
            return row == null ? null : ToUser(row);
        }


        private static int RegisterFailure(int userId)
        {
            object? result = DatabaseHelper.ExecuteScalar(@"
UPDATE dbo.Users
   SET LockoutUntil   = CASE WHEN FailedAttempts + 1 >= @Max
                             THEN DATEADD(MINUTE, @Minutes, SYSDATETIME()) ELSE LockoutUntil END,
       FailedAttempts = CASE WHEN FailedAttempts + 1 >= @Max THEN 0 ELSE FailedAttempts + 1 END
 WHERE UserId = @Id;
SELECT CASE WHEN LockoutUntil IS NOT NULL AND LockoutUntil > SYSDATETIME()
            THEN DATEDIFF(SECOND, SYSDATETIME(), LockoutUntil) ELSE 0 END
  FROM dbo.Users WHERE UserId = @Id;",
                DatabaseHelper.Param("@Max", MaxFailedAttempts),
                DatabaseHelper.Param("@Minutes", LockoutMinutes),
                DatabaseHelper.Param("@Id", userId));
            return result == null ? 0 : Convert.ToInt32(result);
        }

        private static void ClearFailures(int userId)
        {
            DatabaseHelper.ExecuteQuery(
                "UPDATE dbo.Users SET FailedAttempts = 0, LockoutUntil = NULL WHERE UserId = @Id AND (FailedAttempts <> 0 OR LockoutUntil IS NOT NULL)",
                DatabaseHelper.Param("@Id", userId));
        }

        public static string FormatWait(int seconds)
        {
            if (seconds >= 60)
            {
                int minutes = (int)Math.Ceiling(seconds / 60.0);
                return minutes + (minutes == 1 ? " minute" : " minutes");
            }
            return Math.Max(seconds, 1) + " seconds";
        }

        public static LoginResult Login(string username, string password, string selectedRole)
        {
            DataRow? row = GetRowByUsername(username);
            if (row == null)
            {
                Security.VerifySecret(password, null, null);
                return new LoginResult { Status = LoginStatus.InvalidCredentials };
            }

            int userId = Convert.ToInt32(row["UserId"]);
            int lockSeconds = Convert.ToInt32(row["LockSeconds"]);
            if (lockSeconds > 0)
            {
                return new LoginResult { Status = LoginStatus.Locked, LockSeconds = lockSeconds };
            }

            bool passwordOk = Security.VerifySecret(password, row["PasswordHash"] as string, row["PasswordSalt"] as string);
            if (!passwordOk)
            {
                int lockedFor = RegisterFailure(userId);
                return lockedFor > 0
                    ? new LoginResult { Status = LoginStatus.Locked, LockSeconds = lockedFor }
                    : new LoginResult { Status = LoginStatus.InvalidCredentials };
            }

            ClearFailures(userId);
            UserRecord user = ToUser(row);

            if (!user.IsActive)
            {
                return new LoginResult { Status = LoginStatus.Inactive };
            }
            if (!string.Equals(user.Role, selectedRole, StringComparison.OrdinalIgnoreCase))
            {
                return new LoginResult { Status = LoginStatus.WrongRole, ActualRole = user.Role };
            }

            return new LoginResult { Status = LoginStatus.Success, User = user };
        }

        public static string? Register(string fullName, string username, string password, string role,
            string question, string answer, string? adminCode)
        {
            fullName = Security.NormalizeName(fullName);
            username = username.Trim();

            string? error = Security.ValidateFullName(fullName)
                         ?? Security.ValidateUsername(username)
                         ?? Security.ValidatePassword(password, username)
                         ?? Security.ValidateSecurityQA(question, answer);
            if (error != null)
            {
                return error;
            }

            if (role != "Admin" && role != "Staff")
            {
                return "Please choose an account type.";
            }

            if (role == "Admin")
            {
                string? codeError = CheckAdminCode(adminCode ?? string.Empty);
                if (codeError != null)
                {
                    return codeError;
                }
            }

            object? exists = DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(1) FROM dbo.Users WHERE Username = @Username",
                DatabaseHelper.Param("@Username", username));
            if (Convert.ToInt32(exists) > 0)
            {
                return "That username is already taken. Please choose another one.";
            }

            return InsertUser(fullName, username, password, role, question, answer, false);
        }

        internal static string? InsertUser(string fullName, string username, string password, string role,
            string? question, string? answer, bool mustChangePassword)
        {
            Security.HashSecret(password, out string pwHash, out string pwSalt);

            string? ansHash = null;
            string? ansSalt = null;
            if (!string.IsNullOrEmpty(question) && !string.IsNullOrEmpty(answer))
            {
                Security.HashSecret(Security.NormalizeAnswer(answer), out string h, out string s);
                ansHash = h;
                ansSalt = s;
            }

            try
            {
                DatabaseHelper.ExecuteQuery(
                    @"INSERT INTO dbo.Users (Username, FullName, Role, PasswordHash, PasswordSalt,
                                             SecurityQuestion, SecurityAnswerHash, SecurityAnswerSalt, MustChangePassword)
                      VALUES (@Username, @FullName, @Role, @PwHash, @PwSalt, @Question, @AnsHash, @AnsSalt, @Must)",
                    DatabaseHelper.Param("@Username", username),
                    DatabaseHelper.Param("@FullName", fullName),
                    DatabaseHelper.Param("@Role", role),
                    DatabaseHelper.Param("@PwHash", pwHash),
                    DatabaseHelper.Param("@PwSalt", pwSalt),
                    DatabaseHelper.Param("@Question", string.IsNullOrEmpty(question) ? null : question),
                    DatabaseHelper.Param("@AnsHash", ansHash),
                    DatabaseHelper.Param("@AnsSalt", ansSalt),
                    DatabaseHelper.Param("@Must", mustChangePassword));
                return null;
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                return "That username is already taken. Please choose another one.";
            }
        }

 
        private static string? GetSetting(string key)
        {
            return DatabaseHelper.ExecuteScalar(
                "SELECT SettingValue FROM dbo.AppSettings WHERE SettingKey = @K",
                DatabaseHelper.Param("@K", key)) as string;
        }

        private static void SetSetting(string key, string value)
        {
            DatabaseHelper.ExecuteQuery(
                @"UPDATE dbo.AppSettings SET SettingValue = @V WHERE SettingKey = @K;
                  IF @@ROWCOUNT = 0 INSERT INTO dbo.AppSettings (SettingKey, SettingValue) VALUES (@K, @V);",
                DatabaseHelper.Param("@K", key),
                DatabaseHelper.Param("@V", value));
        }

        public static bool IsAdminCodeConfigured()
        {
            return GetSetting("AdminCodeHash") != null && GetSetting("AdminCodeSalt") != null;
        }

        public static bool IsAdminCodeDefault()
        {
            return GetSetting("AdminCodeIsDefault") == "1";
        }

        public static void SetAdminCode(string code, bool isDefault = false)
        {
            Security.HashSecret(code, out string hash, out string salt);
            SetSetting("AdminCodeHash", hash);
            SetSetting("AdminCodeSalt", salt);
            SetSetting("AdminCodeIsDefault", isDefault ? "1" : "0");
        }

        public static string? CheckAdminCode(string code)
        {
            if (DateTime.Now < _adminCodeLockedUntil)
            {
                int left = (int)Math.Ceiling((_adminCodeLockedUntil - DateTime.Now).TotalSeconds);
                return "Too many wrong Admin Access Codes. Try again in " + FormatWait(left) + ".";
            }

            string? hash = GetSetting("AdminCodeHash");
            string? salt = GetSetting("AdminCodeSalt");
            if (hash == null || salt == null)
            {
                return "Admin sign-up is not available because no Admin Access Code has been set.";
            }

            if (!Security.VerifySecret(code, hash, salt))
            {
                _adminCodeFailures++;
                if (_adminCodeFailures >= MaxFailedAttempts)
                {
                    _adminCodeFailures = 0;
                    _adminCodeLockedUntil = DateTime.Now.AddMinutes(LockoutMinutes);
                    return "Too many wrong Admin Access Codes. Admin sign-up is blocked for " + LockoutMinutes + " minutes.";
                }
                return "Incorrect Admin Access Code.";
            }

            _adminCodeFailures = 0;
            return null;
        }

        public static string? GetSecurityQuestion(string username)
        {
            DataRow? row = GetRowByUsername(username.Trim());
            if (row == null || !Convert.ToBoolean(row["IsActive"]))
            {
                return null;
            }

            string? question = row["SecurityQuestion"] as string;
            return string.IsNullOrEmpty(question) || string.IsNullOrEmpty(row["SecurityAnswerHash"] as string) ? null : question;
        }

        public static string? ResetPasswordWithAnswer(string username, string answer, string newPassword)
        {
            username = username.Trim();
            string? policy = Security.ValidatePassword(newPassword, username);
            if (policy != null)
            {
                return policy;
            }

            DataRow? row = GetRowByUsername(username);
            if (row == null)
            {
                Security.VerifySecret(answer, null, null);
                return GenericResetFailure;
            }

            int userId = Convert.ToInt32(row["UserId"]);
            int lockSeconds = Convert.ToInt32(row["LockSeconds"]);
            if (lockSeconds > 0)
            {
                return "Too many failed attempts. Please try again in " + FormatWait(lockSeconds) + ".";
            }

            if (!Convert.ToBoolean(row["IsActive"]))
            {
                return GenericResetFailure;
            }

            bool answerOk = Security.VerifySecret(Security.NormalizeAnswer(answer),
                row["SecurityAnswerHash"] as string, row["SecurityAnswerSalt"] as string);
            if (!answerOk)
            {
                int lockedFor = RegisterFailure(userId);
                return lockedFor > 0
                    ? "Too many failed attempts. Please try again in " + FormatWait(lockedFor) + "."
                    : GenericResetFailure;
            }

            SetPassword(userId, newPassword, false);
            return null;
        }

        private static void SetPassword(int userId, string newPassword, bool mustChange)
        {
            Security.HashSecret(newPassword, out string hash, out string salt);
            DatabaseHelper.ExecuteQuery(
                @"UPDATE dbo.Users
                     SET PasswordHash = @H, PasswordSalt = @S, Password = NULL,
                         MustChangePassword = @Must, FailedAttempts = 0, LockoutUntil = NULL
                   WHERE UserId = @Id",
                DatabaseHelper.Param("@H", hash),
                DatabaseHelper.Param("@S", salt),
                DatabaseHelper.Param("@Must", mustChange),
                DatabaseHelper.Param("@Id", userId));
        }

        public static bool CheckPassword(int userId, string password, out string? error)
        {
            error = null;
            DataRow? row = GetRowById(userId);
            if (row == null)
            {
                error = "Account not found.";
                return false;
            }

            int lockSeconds = Convert.ToInt32(row["LockSeconds"]);
            if (lockSeconds > 0)
            {
                error = "Too many failed attempts. Please try again in " + FormatWait(lockSeconds) + ".";
                return false;
            }

            if (Security.VerifySecret(password, row["PasswordHash"] as string, row["PasswordSalt"] as string))
            {
                return true;
            }

            int lockedFor = RegisterFailure(userId);
            error = lockedFor > 0
                ? "Too many failed attempts. This account is locked for " + FormatWait(lockedFor) + "."
                : "The password you entered is incorrect.";
            return false;
        }

        public static string? ChangeOwnPassword(int userId, string currentPassword, string newPassword,
            string? question, string? answer)
        {
            UserRecord? user = GetUser(userId);
            if (user == null)
            {
                return "Account not found.";
            }

            string? policy = Security.ValidatePassword(newPassword, user.Username);
            if (policy != null)
            {
                return policy;
            }

            if (!CheckPassword(userId, currentPassword, out string? error))
            {
                return error;
            }

            if (currentPassword == newPassword)
            {
                return "The new password must be different from the current password.";
            }

            if (question != null)
            {
                string? qaError = Security.ValidateSecurityQA(question, answer);
                if (qaError != null)
                {
                    return qaError;
                }
                Security.HashSecret(Security.NormalizeAnswer(answer), out string ah, out string asalt);
                DatabaseHelper.ExecuteQuery(
                    "UPDATE dbo.Users SET SecurityQuestion = @Q, SecurityAnswerHash = @H, SecurityAnswerSalt = @S WHERE UserId = @Id",
                    DatabaseHelper.Param("@Q", question),
                    DatabaseHelper.Param("@H", ah),
                    DatabaseHelper.Param("@S", asalt),
                    DatabaseHelper.Param("@Id", userId));
            }

            SetPassword(userId, newPassword, false);
            return null;
        }


        public static DataTable GetAllUsers()
        {
            return DatabaseHelper.GetTable(@"
SELECT UserId, Username, FullName, Role,
       CASE WHEN IsActive = 1 THEN 'Active' ELSE 'Inactive' END AS Status,
       CASE WHEN LockoutUntil IS NOT NULL AND LockoutUntil > SYSDATETIME() THEN 'Locked' ELSE '-' END AS [Lock],
       CONVERT(VARCHAR(16), CreatedAt, 120) AS Created
  FROM dbo.Users
 ORDER BY Role, Username");
        }

        public static string? AdminResetPassword(int targetUserId, string tempPassword)
        {
            if (!Session.IsAdmin)
            {
                return "Only Administrators can reset other users' passwords.";
            }

            UserRecord? target = GetUser(targetUserId);
            if (target == null)
            {
                return "User not found.";
            }

            string? policy = Security.ValidatePassword(tempPassword, target.Username);
            if (policy != null)
            {
                return policy;
            }

            SetPassword(targetUserId, tempPassword, true);
            return null;
        }

        public static bool SetActive(int userId, bool active)
        {
            if (!Session.IsAdmin)
            {
                return false;
            }

            int rows = DatabaseHelper.ExecuteQuery(@"
UPDATE dbo.Users SET IsActive = @Active
 WHERE UserId = @Id
   AND (@Active = 1 OR Role <> 'Admin'
        OR EXISTS (SELECT 1 FROM dbo.Users WHERE Role = 'Admin' AND IsActive = 1 AND UserId <> @Id))",
                DatabaseHelper.Param("@Active", active),
                DatabaseHelper.Param("@Id", userId));
            return rows > 0;
        }

        public static bool SetRole(int userId, string role)
        {
            if (!Session.IsAdmin || (role != "Admin" && role != "Staff"))
            {
                return false;
            }

            int rows = DatabaseHelper.ExecuteQuery(@"
UPDATE dbo.Users SET Role = @Role
 WHERE UserId = @Id
   AND (@Role = 'Admin' OR Role = 'Staff'
        OR EXISTS (SELECT 1 FROM dbo.Users WHERE Role = 'Admin' AND IsActive = 1 AND UserId <> @Id))",
                DatabaseHelper.Param("@Role", role),
                DatabaseHelper.Param("@Id", userId));
            return rows > 0;
        }
    }
}
