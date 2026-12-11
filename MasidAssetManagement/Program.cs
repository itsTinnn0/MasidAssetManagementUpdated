namespace MasidAssetManagement
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Any error that is not caught inside a form ends up here instead of crashing the program.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) => ShowUnexpectedError(e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                if (e.ExceptionObject is Exception ex)
                {
                    ShowUnexpectedError(ex);
                }
            };

            try
            {
                DatabaseInitializer.Initialize();
            }
            catch (DatabaseNotUpgradedException ex)
            {
                UI.Error(ex.Message, "Database Upgrade Required");
                return;
            }
            catch (Exception ex)
            {
                UI.DatabaseError(ex);
                return;
            }

            // Sign in -> use the app -> (Log Out) -> sign in again ... until the user quits.
            // One login window at a time is created and disposed, so nothing is left running in the background.
            while (true)
            {
                Session.End();
                Session.LogoutRequested = false;

                using (LoginForm login = new LoginForm())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                    {
                        return;
                    }
                }

                using (MainForm main = new MainForm())
                {
                    Application.Run(main);
                }

                if (!Session.LogoutRequested)
                {
                    return;
                }
            }
        }

        private static void ShowUnexpectedError(Exception ex)
        {
            if (ex is Microsoft.Data.SqlClient.SqlException)
            {
                UI.DatabaseError(ex);
            }
            else
            {
                UI.Error("Something went wrong:\n\n" + ex.Message + "\n\nYour data was not changed by this error.",
                    "Unexpected Error");
            }
        }
    }
}
