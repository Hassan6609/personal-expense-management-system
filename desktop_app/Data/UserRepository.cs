// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Data;

/// <summary>Database operations for user accounts (table: users).</summary>
public static class UserRepository
{
    // Categories created automatically for every new account.
    private static readonly (string Name, string Type)[] DefaultCategories =
    {
        ("Food", "Expense"), ("Transport", "Expense"), ("Bills", "Expense"), ("Shopping", "Expense"),
        ("Education", "Expense"), ("Health", "Expense"), ("Entertainment", "Expense"), ("Other", "Expense"),
        ("Salary", "Income"), ("Allowance", "Income"), ("Freelance", "Income"), ("Other", "Income")
    };

    public static User GetByEmail(string email)
    {
        using var conn = DbConnection.Open();
        using var cmd = new MySqlCommand(
            "SELECT user_id, full_name, email, password_hash, currency_label FROM users WHERE email=@e LIMIT 1", conn);
        cmd.Parameters.AddWithValue("@e", email);
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;
        return new User
        {
            UserId = r.GetInt32(0),
            FullName = r.GetString(1),
            Email = r.GetString(2),
            PasswordHash = r.GetString(3),
            CurrencyLabel = r.GetString(4)
        };
    }

    public static bool EmailExists(string email)
    {
        using var conn = DbConnection.Open();
        using var cmd = new MySqlCommand("SELECT COUNT(*) FROM users WHERE email=@e", conn);
        cmd.Parameters.AddWithValue("@e", email);
        return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
    }

    /// <summary>Creates the user and their default categories. Returns false if the email is taken.</summary>
    public static bool Register(string fullName, string email, string passwordHash)
    {
        using var conn = DbConnection.Open();
        using var tx = conn.BeginTransaction();
        try
        {
            using var ins = new MySqlCommand(
                "INSERT INTO users (full_name, email, password_hash) VALUES (@n, @e, @p)", conn, tx);
            ins.Parameters.AddWithValue("@n", fullName);
            ins.Parameters.AddWithValue("@e", email);
            ins.Parameters.AddWithValue("@p", passwordHash);
            ins.ExecuteNonQuery();
            long userId = ins.LastInsertedId;

            foreach (var (name, type) in DefaultCategories)
            {
                using var cat = new MySqlCommand(
                    "INSERT INTO categories (user_id, category_name, category_type, is_default) VALUES (@u, @n, @t, TRUE)", conn, tx);
                cat.Parameters.AddWithValue("@u", userId);
                cat.Parameters.AddWithValue("@n", name);
                cat.Parameters.AddWithValue("@t", type);
                cat.ExecuteNonQuery();
            }
            tx.Commit();
            return true;
        }
        catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.DuplicateKeyEntry)
        {
            tx.Rollback();
            return false;
        }
    }

    public static void UpdateProfile(int userId, string fullName, string currencyLabel)
    {
        using var conn = DbConnection.Open();
        using var cmd = new MySqlCommand(
            "UPDATE users SET full_name=@n, currency_label=@c WHERE user_id=@u", conn);
        cmd.Parameters.AddWithValue("@n", fullName);
        cmd.Parameters.AddWithValue("@c", currencyLabel);
        cmd.Parameters.AddWithValue("@u", userId);
        cmd.ExecuteNonQuery();
    }

    public static void UpdatePassword(int userId, string passwordHash)
    {
        using var conn = DbConnection.Open();
        using var cmd = new MySqlCommand("UPDATE users SET password_hash=@p WHERE user_id=@u", conn);
        cmd.Parameters.AddWithValue("@p", passwordHash);
        cmd.Parameters.AddWithValue("@u", userId);
        cmd.ExecuteNonQuery();
    }
}
