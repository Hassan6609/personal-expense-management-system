// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

using Microsoft.Extensions.Configuration;

namespace PersonalExpensesApp.Data;

/// <summary>
/// Database settings are read with Microsoft.Extensions.Configuration from appsettings.json.
/// Nothing is hard-coded. Environment variables with the prefix PEMS_ override the file,
/// for example PEMS_Password, PEMS_Server, PEMS_Port, PEMS_Database, PEMS_User.
/// </summary>
public static class DbConnection
{
    private static IConfigurationRoot _config;

    internal static IConfigurationRoot Configuration => _config ??= BuildConfiguration();

    private static IConfigurationRoot BuildConfiguration()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (!File.Exists(path)) throw new FileNotFoundException("appsettings.json was not found.", path);
        return new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .AddEnvironmentVariables(prefix: "PEMS_")
            .Build();
    }

    private static string Text(string key, string fallback)
    {
        string v = Configuration[key];
        return string.IsNullOrWhiteSpace(v) ? fallback : v;
    }

    private static string Server => Text("Server", "localhost");
    private static uint Port => uint.TryParse(Configuration["Port"], out uint p) ? p : 3306u;
    private static string User => Text("User", "root");
    private static string Password => Configuration["Password"] ?? "";

    public static string DatabaseName => Text("Database", "personal_expenses_db");

    /// <summary>Connection string without a database (used to create the database).</summary>
    public static string ServerConnectionString
    {
        get
        {
            return new MySqlConnectionStringBuilder
            {
                Server = Server,
                Port = Port,
                UserID = User,
                Password = Password
            }.ConnectionString;
        }
    }

    public static string ConnectionString
    {
        get
        {
            return new MySqlConnectionStringBuilder
            {
                Server = Server,
                Port = Port,
                UserID = User,
                Password = Password,
                Database = DatabaseName
            }.ConnectionString;
        }
    }

    public static MySqlConnection Open()
    {
        var conn = new MySqlConnection(ConnectionString);
        conn.Open();
        return conn;
    }
}
