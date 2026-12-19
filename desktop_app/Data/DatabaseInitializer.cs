// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Data;

public static class DatabaseInitializer
{
    /// <summary>Creates the database and tables if they do not exist yet.</summary>
    public static void EnsureCreated()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Database", "schema.sql");
        if (!File.Exists(path)) throw new FileNotFoundException("schema.sql was not found.", path);

        string sql = File.ReadAllText(path).Replace("personal_expenses_db", DbConnection.DatabaseName);

        using var conn = new MySqlConnection(DbConnection.ServerConnectionString);
        conn.Open();

        foreach (string raw in sql.Split(';'))
        {
            string stmt = string.Join("\n", raw.Split('\n').Where(l => !l.TrimStart().StartsWith("--"))).Trim();
            if (stmt.Length == 0) continue;
            using var cmd = new MySqlCommand(stmt, conn);
            cmd.ExecuteNonQuery();
        }

        // Upgrade path: a users table created from the blueprint has no currency_label column.
        using var check = new MySqlCommand(
            "SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=@db AND TABLE_NAME='users' AND COLUMN_NAME='currency_label'", conn);
        check.Parameters.AddWithValue("@db", DbConnection.DatabaseName);
        if (Convert.ToInt32(check.ExecuteScalar()) == 0)
        {
            using var alter = new MySqlCommand(
                $"ALTER TABLE `{DbConnection.DatabaseName}`.users ADD COLUMN currency_label VARCHAR(10) NOT NULL DEFAULT 'Rs'", conn);
            alter.ExecuteNonQuery();
        }
    }
}
