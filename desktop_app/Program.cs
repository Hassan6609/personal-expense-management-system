// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

using PersonalExpensesApp.Forms;

namespace PersonalExpensesApp;

/// <summary>Application entry point: prepares the database, then shows Login and the main window.</summary>
internal static class Program
{
    [STAThread]
    private static void Main()
    {
        // Crisp text on 125 % / 150 % screens while the layout keeps its designed size.
        Application.SetHighDpiMode(HighDpiMode.DpiUnawareGdiScaled);
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        try
        {
            DatabaseInitializer.EnsureCreated();
        }
        catch (Exception ex)
        {
            MessageHelper.Error(
                "The app could not connect to MySQL.\n\n" +
                "1. Make sure MySQL Server is running.\n" +
                "2. Open appsettings.json (next to the .exe) and set the correct user and password.\n\n" +
                "Details: " + ex.Message);
            return;
        }

        // Show the login screen again after every logout.
        while (true)
        {
            using (var login = new LoginForm())
            {
                if (login.ShowDialog() != DialogResult.OK) return;
            }

            var main = new MainForm();
            Application.Run(main);
            if (!main.LogoutRequested) break;
            SessionManager.Logout();
        }
    }
}
