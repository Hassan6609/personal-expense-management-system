// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Data;

/// <summary>Database operations for income and expense categories (table: categories).</summary>
public static class CategoryRepository
{
    public static List<Category> GetAll(int userId, string type = null)
    {
        var list = new List<Category>();
        using var conn = DbConnection.Open();
        string sql = "SELECT category_id, user_id, category_name, category_type, is_default FROM categories WHERE user_id=@u";
        if (type != null) sql += " AND category_type=@t";
        sql += " ORDER BY category_type, category_name";
        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@u", userId);
        if (type != null) cmd.Parameters.AddWithValue("@t", type);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new Category
            {
                CategoryId = r.GetInt32(0),
                UserId = r.GetInt32(1),
                Name = r.GetString(2),
                Type = r.GetString(3),
                IsDefault = r.GetBoolean(4)
            });
        }
        return list;
    }

    /// <summary>Returns false when the same name already exists for this user and type.</summary>
    public static bool Add(int userId, string name, string type)
    {
        try
        {
            using var conn = DbConnection.Open();
            using var cmd = new MySqlCommand(
                "INSERT INTO categories (user_id, category_name, category_type, is_default) VALUES (@u, @n, @t, FALSE)", conn);
            cmd.Parameters.AddWithValue("@u", userId);
            cmd.Parameters.AddWithValue("@n", name);
            cmd.Parameters.AddWithValue("@t", type);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.DuplicateKeyEntry) { return false; }
    }

    public static bool Rename(int categoryId, int userId, string newName)
    {
        try
        {
            using var conn = DbConnection.Open();
            using var cmd = new MySqlCommand(
                "UPDATE categories SET category_name=@n WHERE category_id=@c AND user_id=@u", conn);
            cmd.Parameters.AddWithValue("@n", newName);
            cmd.Parameters.AddWithValue("@c", categoryId);
            cmd.Parameters.AddWithValue("@u", userId);
            cmd.ExecuteNonQuery();
            return true;
        }
        catch (MySqlException ex) when (ex.ErrorCode == MySqlErrorCode.DuplicateKeyEntry) { return false; }
    }

    public static int CountTransactions(int categoryId, int userId)
    {
        using var conn = DbConnection.Open();
        using var cmd = new MySqlCommand(
            "SELECT COUNT(*) FROM transactions WHERE category_id=@c AND user_id=@u", conn);
        cmd.Parameters.AddWithValue("@c", categoryId);
        cmd.Parameters.AddWithValue("@u", userId);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    public static void Delete(int categoryId, int userId)
    {
        using var conn = DbConnection.Open();
        using var cmd = new MySqlCommand(
            "DELETE FROM categories WHERE category_id=@c AND user_id=@u AND is_default=FALSE", conn);
        cmd.Parameters.AddWithValue("@c", categoryId);
        cmd.Parameters.AddWithValue("@u", userId);
        cmd.ExecuteNonQuery();
    }
}
