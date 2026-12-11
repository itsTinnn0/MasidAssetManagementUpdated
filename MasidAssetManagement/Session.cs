namespace MasidAssetManagement
{
    public static class Session
    {
        public static int UserId { get; private set; }
        public static string Username { get; private set; } = string.Empty;
        public static string FullName { get; private set; } = string.Empty;
        public static string Role { get; private set; } = string.Empty;

        public static bool LogoutRequested { get; set; }

        public static bool IsAdmin => string.Equals(Role, "Admin", StringComparison.OrdinalIgnoreCase);

        public static void Start(UserRecord user)
        {
            UserId = user.UserId;
            Username = user.Username;
            FullName = user.FullName;
            Role = user.Role;
        }

        public static void End()
        {
            UserId = 0;
            Username = string.Empty;
            FullName = string.Empty;
            Role = string.Empty;
        }

        public static bool RequireAdmin()
        {
            if (IsAdmin)
            {
                return true;
            }

            UI.Warn("This action is only available to Administrators.", "Access Denied");
            return false;
        }
    }
}
