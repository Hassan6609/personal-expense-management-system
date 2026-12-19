// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Data;

/// <summary>Database operations for income and expense records (table: transactions).</summary>
public static class TransactionRepository
{
    // ---------- Insert / Update / Delete ----------

    /// <summary>
    /// Inserts a transaction only if the category belongs to the user and its type matches.
    /// Returns false when that check fails.
    /// </summary>
    public static bool Insert(TransactionRecord t)
    {
        using var conn = DbConnection.Open();
        using var cmd = new MySqlCommand(
            @"INSERT INTO transactions (user_id, category_id, transaction_type, amount, transaction_date, payment_method, note)
              SELECT @u, c.category_id, @type, @amount, @date, @pay, @note
              FROM categories c
              WHERE c.category_id=@cat AND c.user_id=@u AND c.category_type=@type", conn);
        AddCommon(cmd, t);
        return cmd.ExecuteNonQuery() == 1;
    }

    public static bool Update(TransactionRecord t)
    {
        using var conn = DbConnection.Open();
        using var cmd = new MySqlCommand(
            @"UPDATE transactions tr
              JOIN categories c ON c.category_id=@cat AND c.user_id=@u AND c.category_type=@type
              SET tr.category_id=c.category_id, tr.transaction_type=@type, tr.amount=@amount,
                  tr.transaction_date=@date, tr.payment_method=@pay, tr.note=@note
              WHERE tr.transaction_id=@id AND tr.user_id=@u", conn);
        AddCommon(cmd, t);
        cmd.Parameters.AddWithValue("@id", t.Id);
        return cmd.ExecuteNonQuery() == 1;
    }

    private static void AddCommon(MySqlCommand cmd, TransactionRecord t)
    {
        cmd.Parameters.AddWithValue("@u", t.UserId);
        cmd.Parameters.AddWithValue("@cat", t.CategoryId);
        cmd.Parameters.AddWithValue("@type", t.Type);
        cmd.Parameters.AddWithValue("@amount", t.Amount);
        cmd.Parameters.AddWithValue("@date", t.Date.Date);
        cmd.Parameters.AddWithValue("@pay", string.IsNullOrWhiteSpace(t.PaymentMethod) ? "Cash" : t.PaymentMethod);
        cmd.Parameters.AddWithValue("@note", string.IsNullOrWhiteSpace(t.Note) ? DBNull.Value : t.Note);
    }

    public static void Delete(int transactionId, int userId)
    {
        using var conn = DbConnection.Open();
        using var cmd = new MySqlCommand(
            "DELETE FROM transactions WHERE transaction_id=@id AND user_id=@u", conn);
        cmd.Parameters.AddWithValue("@id", transactionId);
        cmd.Parameters.AddWithValue("@u", userId);
        cmd.ExecuteNonQuery();
    }

    // ---------- Queries ----------

    /// <summary>Search within [from, toExclusive). Pass null for filters you do not need.</summary>
    public static List<TransactionRecord> Search(int userId, DateTime from, DateTime toExclusive,
        string type = null, int? categoryId = null, string text = null)
    {
        var list = new List<TransactionRecord>();
        using var conn = DbConnection.Open();
        string sql =
            @"SELECT t.transaction_id, t.category_id, c.category_name, t.transaction_type, t.amount,
                     t.transaction_date, t.payment_method, t.note
              FROM transactions t
              JOIN categories c ON c.category_id = t.category_id
              WHERE t.user_id=@u AND t.transaction_date>=@f AND t.transaction_date<@t";
        if (type != null) sql += " AND t.transaction_type=@type";
        if (categoryId.HasValue) sql += " AND t.category_id=@cat";
        if (!string.IsNullOrWhiteSpace(text)) sql += " AND (c.category_name LIKE @q OR t.note LIKE @q OR t.payment_method LIKE @q)";
        sql += " ORDER BY t.transaction_date DESC, t.transaction_id DESC";

        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@u", userId);
        cmd.Parameters.AddWithValue("@f", from.Date);
        cmd.Parameters.AddWithValue("@t", toExclusive.Date);
        if (type != null) cmd.Parameters.AddWithValue("@type", type);
        if (categoryId.HasValue) cmd.Parameters.AddWithValue("@cat", categoryId.Value);
        if (!string.IsNullOrWhiteSpace(text)) cmd.Parameters.AddWithValue("@q", "%" + text.Trim() + "%");

        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new TransactionRecord
            {
                Id = r.GetInt32(0),
                UserId = userId,
                CategoryId = r.GetInt32(1),
                CategoryName = r.GetString(2),
                Type = r.GetString(3),
                Amount = r.GetDecimal(4),
                Date = r.GetDateTime(5),
                PaymentMethod = r.IsDBNull(6) ? "" : r.GetString(6),
                Note = r.IsDBNull(7) ? "" : r.GetString(7)
            });
        }
        return list;
    }

    public static (decimal Income, decimal Expense) GetMonthTotals(int userId, DateTime from, DateTime toExclusive)
    {
        using var conn = DbConnection.Open();
        using var cmd = new MySqlCommand(
            @"SELECT COALESCE(SUM(CASE WHEN transaction_type='Income' THEN amount END),0),
                     COALESCE(SUM(CASE WHEN transaction_type='Expense' THEN amount END),0)
              FROM transactions
              WHERE user_id=@u AND transaction_date>=@f AND transaction_date<@t", conn);
        cmd.Parameters.AddWithValue("@u", userId);
        cmd.Parameters.AddWithValue("@f", from.Date);
        cmd.Parameters.AddWithValue("@t", toExclusive.Date);
        using var r = cmd.ExecuteReader();
        r.Read();
        return (r.GetDecimal(0), r.GetDecimal(1));
    }

    /// <summary>Income and expense totals of every transaction the user ever saved.</summary>
    public static (decimal Income, decimal Expense) GetAllTimeTotals(int userId)
    {
        using var conn = DbConnection.Open();
        using var cmd = new MySqlCommand(
            @"SELECT COALESCE(SUM(CASE WHEN transaction_type='Income' THEN amount END),0),
                     COALESCE(SUM(CASE WHEN transaction_type='Expense' THEN amount END),0)
              FROM transactions WHERE user_id=@u", conn);
        cmd.Parameters.AddWithValue("@u", userId);
        using var r = cmd.ExecuteReader();
        r.Read();
        return (r.GetDecimal(0), r.GetDecimal(1));
    }

    public static List<KeyValuePair<string, decimal>> GetExpenseByCategory(int userId, DateTime from, DateTime toExclusive)
    {
        var list = new List<KeyValuePair<string, decimal>>();
        using var conn = DbConnection.Open();
        using var cmd = new MySqlCommand(
            @"SELECT c.category_name, SUM(t.amount)
              FROM transactions t
              JOIN categories c ON c.category_id = t.category_id
              WHERE t.user_id=@u AND t.transaction_type='Expense' AND t.transaction_date>=@f AND t.transaction_date<@t
              GROUP BY c.category_id, c.category_name
              ORDER BY SUM(t.amount) DESC", conn);
        cmd.Parameters.AddWithValue("@u", userId);
        cmd.Parameters.AddWithValue("@f", from.Date);
        cmd.Parameters.AddWithValue("@t", toExclusive.Date);
        using var r = cmd.ExecuteReader();
        while (r.Read()) list.Add(new KeyValuePair<string, decimal>(r.GetString(0), r.GetDecimal(1)));
        return list;
    }

    /// <summary>Total expenses for each of the last N months ending at endMonth (inclusive).</summary>
    public static List<KeyValuePair<string, decimal>> GetMonthlyExpenses(int userId, DateTime endMonth, int months)
    {
        DateTime start = endMonth.AddMonths(-(months - 1));
        DateTime end = endMonth.AddMonths(1);
        var totals = new Dictionary<(int, int), decimal>();

        using (var conn = DbConnection.Open())
        using (var cmd = new MySqlCommand(
            @"SELECT YEAR(transaction_date), MONTH(transaction_date), SUM(amount)
              FROM transactions
              WHERE user_id=@u AND transaction_type='Expense' AND transaction_date>=@f AND transaction_date<@t
              GROUP BY YEAR(transaction_date), MONTH(transaction_date)", conn))
        {
            cmd.Parameters.AddWithValue("@u", userId);
            cmd.Parameters.AddWithValue("@f", start.Date);
            cmd.Parameters.AddWithValue("@t", end.Date);
            using var r = cmd.ExecuteReader();
            while (r.Read()) totals[(r.GetInt32(0), r.GetInt32(1))] = r.GetDecimal(2);
        }

        var result = new List<KeyValuePair<string, decimal>>();
        for (int i = 0; i < months; i++)
        {
            DateTime m = start.AddMonths(i);
            totals.TryGetValue((m.Year, m.Month), out decimal v);
            result.Add(new KeyValuePair<string, decimal>(m.ToString("MMM", CultureInfo.CurrentCulture), v));
        }
        return result;
    }

    public static List<BreakdownRow> GetBreakdown(int userId, DateTime from, DateTime toExclusive,
        string type = null, int? categoryId = null)
    {
        var list = new List<BreakdownRow>();
        using var conn = DbConnection.Open();
        string sql =
            @"SELECT c.category_name, t.transaction_type, COUNT(*), SUM(t.amount)
              FROM transactions t
              JOIN categories c ON c.category_id = t.category_id
              WHERE t.user_id=@u AND t.transaction_date>=@f AND t.transaction_date<@t";
        if (type != null) sql += " AND t.transaction_type=@type";
        if (categoryId.HasValue) sql += " AND t.category_id=@cat";
        sql += " GROUP BY c.category_id, c.category_name, t.transaction_type ORDER BY t.transaction_type, SUM(t.amount) DESC";

        using var cmd = new MySqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@u", userId);
        cmd.Parameters.AddWithValue("@f", from.Date);
        cmd.Parameters.AddWithValue("@t", toExclusive.Date);
        if (type != null) cmd.Parameters.AddWithValue("@type", type);
        if (categoryId.HasValue) cmd.Parameters.AddWithValue("@cat", categoryId.Value);

        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new BreakdownRow
            {
                Category = r.GetString(0),
                Type = r.GetString(1),
                Count = Convert.ToInt32(r.GetInt64(2)),
                Total = r.GetDecimal(3)
            });
        }
        return list;
    }

    // ---------- paging (the list shows 50 records at a time) ----------

    /// <summary>Adds the filter parameters to the command and returns the WHERE text (same filters as Search).</summary>
    private static string BuildWhere(MySqlCommand cmd, int userId, DateTime from, DateTime toExclusive,
        string type, int? categoryId, string text)
    {
        string where = " WHERE t.user_id=@u AND t.transaction_date>=@f AND t.transaction_date<@t";
        cmd.Parameters.AddWithValue("@u", userId);
        cmd.Parameters.AddWithValue("@f", from.Date);
        cmd.Parameters.AddWithValue("@t", toExclusive.Date);
        if (type != null) { where += " AND t.transaction_type=@type"; cmd.Parameters.AddWithValue("@type", type); }
        if (categoryId.HasValue) { where += " AND t.category_id=@cat"; cmd.Parameters.AddWithValue("@cat", categoryId.Value); }
        if (!string.IsNullOrWhiteSpace(text))
        {
            where += " AND (c.category_name LIKE @q OR t.note LIKE @q OR t.payment_method LIKE @q)";
            cmd.Parameters.AddWithValue("@q", "%" + text.Trim() + "%");
        }
        return where;
    }

    /// <summary>Income / expense totals and counts of EVERY record that matches the filters (not only the visible page).</summary>
    public static (decimal Income, decimal Expense, int IncomeCount, int ExpenseCount) GetFilteredTotals(
        int userId, DateTime from, DateTime toExclusive, string type = null, int? categoryId = null, string text = null)
    {
        using var conn = DbConnection.Open();
        using var cmd = new MySqlCommand { Connection = conn };
        string where = BuildWhere(cmd, userId, from, toExclusive, type, categoryId, text);
        cmd.CommandText =
            @"SELECT COALESCE(SUM(CASE WHEN t.transaction_type='Income' THEN t.amount END),0),
                     COALESCE(SUM(CASE WHEN t.transaction_type='Expense' THEN t.amount END),0),
                     COUNT(CASE WHEN t.transaction_type='Income' THEN 1 END),
                     COUNT(CASE WHEN t.transaction_type='Expense' THEN 1 END)
              FROM transactions t
              JOIN categories c ON c.category_id = t.category_id" + where;
        using var r = cmd.ExecuteReader();
        r.Read();
        return (r.GetDecimal(0), r.GetDecimal(1), Convert.ToInt32(r.GetValue(2)), Convert.ToInt32(r.GetValue(3)));
    }

    /// <summary>One page of records (newest first). offset = page * pageSize.</summary>
    public static List<TransactionRecord> SearchPage(int userId, DateTime from, DateTime toExclusive,
        string type, int? categoryId, string text, int offset, int limit)
    {
        var list = new List<TransactionRecord>();
        using var conn = DbConnection.Open();
        using var cmd = new MySqlCommand { Connection = conn };
        string where = BuildWhere(cmd, userId, from, toExclusive, type, categoryId, text);
        cmd.CommandText =
            @"SELECT t.transaction_id, t.category_id, c.category_name, t.transaction_type, t.amount,
                     t.transaction_date, t.payment_method, t.note
              FROM transactions t
              JOIN categories c ON c.category_id = t.category_id" + where +
            " ORDER BY t.transaction_date DESC, t.transaction_id DESC LIMIT @limit OFFSET @offset";
        cmd.Parameters.AddWithValue("@limit", limit);
        cmd.Parameters.AddWithValue("@offset", offset);

        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new TransactionRecord
            {
                Id = r.GetInt32(0),
                UserId = userId,
                CategoryId = r.GetInt32(1),
                CategoryName = r.GetString(2),
                Type = r.GetString(3),
                Amount = r.GetDecimal(4),
                Date = r.GetDateTime(5),
                PaymentMethod = r.IsDBNull(6) ? "" : r.GetString(6),
                Note = r.IsDBNull(7) ? "" : r.GetString(7)
            });
        }
        return list;
    }
}
