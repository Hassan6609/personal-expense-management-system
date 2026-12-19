// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Data;

/// <summary>Stores the hashed password reset code (table: password_resets).</summary>
public static class PasswordResetRepository
{
    /// <summary>Stores a fresh code for the user (replaces any earlier one).</summary>
    public static void Save(int userId, string codeHash, DateTime expiresUtc, DateTime sentUtc)
    {
        using var conn = DbConnection.Open();
        using var cmd = new MySqlCommand(
            @"INSERT INTO password_resets (user_id, code_hash, expires_at, sent_at, attempts)
              VALUES (@u, @h, @e, @s, 0)
              ON DUPLICATE KEY UPDATE code_hash=VALUES(code_hash), expires_at=VALUES(expires_at),
                                      sent_at=VALUES(sent_at), attempts=0", conn);
        cmd.Parameters.AddWithValue("@u", userId);
        cmd.Parameters.AddWithValue("@h", codeHash);
        cmd.Parameters.AddWithValue("@e", expiresUtc);
        cmd.Parameters.AddWithValue("@s", sentUtc);
        cmd.ExecuteNonQuery();
    }

    public static ResetRecord Get(int userId)
    {
        using var conn = DbConnection.Open();
        using var cmd = new MySqlCommand(
            "SELECT code_hash, expires_at, sent_at, attempts FROM password_resets WHERE user_id=@u", conn);
        cmd.Parameters.AddWithValue("@u", userId);
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;
        return new ResetRecord
        {
            UserId = userId,
            CodeHash = r.GetString(0),
            ExpiresUtc = r.GetDateTime(1),
            SentUtc = r.GetDateTime(2),
            Attempts = r.GetInt32(3)
        };
    }

    public static void IncrementAttempts(int userId)
    {
        using var conn = DbConnection.Open();
        using var cmd = new MySqlCommand("UPDATE password_resets SET attempts = attempts + 1 WHERE user_id=@u", conn);
        cmd.Parameters.AddWithValue("@u", userId);
        cmd.ExecuteNonQuery();
    }

    public static void Delete(int userId)
    {
        using var conn = DbConnection.Open();
        using var cmd = new MySqlCommand("DELETE FROM password_resets WHERE user_id=@u", conn);
        cmd.Parameters.AddWithValue("@u", userId);
        cmd.ExecuteNonQuery();
    }
}
