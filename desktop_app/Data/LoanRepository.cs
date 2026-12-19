// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Data;

/// <summary>Database operations for loans and their payments (tables: loans, loan_payments).</summary>
public static class LoanRepository
{
    public static List<Loan> GetAll(int userId)
    {
        var list = new List<Loan>();
        using var conn = DbConnection.Open();
        using var cmd = new MySqlCommand(
            @"SELECT l.loan_id, l.person_name, l.loan_type, l.amount, l.loan_date, l.due_date, l.note,
                     COALESCE((SELECT SUM(p.amount) FROM loan_payments p WHERE p.loan_id = l.loan_id), 0)
              FROM loans l
              WHERE l.user_id=@u
              ORDER BY l.loan_date DESC, l.loan_id DESC", conn);
        cmd.Parameters.AddWithValue("@u", userId);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new Loan
            {
                LoanId = r.GetInt32(0),
                UserId = userId,
                Person = r.GetString(1),
                Type = r.GetString(2),
                Amount = r.GetDecimal(3),
                Date = r.GetDateTime(4),
                DueDate = r.IsDBNull(5) ? (DateTime?)null : r.GetDateTime(5),
                Note = r.IsDBNull(6) ? "" : r.GetString(6),
                Paid = r.GetDecimal(7)
            });
        }
        return list;
    }

    public static Loan Get(int loanId, int userId) => GetAll(userId).FirstOrDefault(l => l.LoanId == loanId);

    public static void Add(int userId, string person, string type, decimal amount, DateTime date, DateTime? due, string note)
    {
        using var conn = DbConnection.Open();
        using var cmd = new MySqlCommand(
            @"INSERT INTO loans (user_id, person_name, loan_type, amount, loan_date, due_date, note)
              VALUES (@u, @p, @t, @a, @d, @due, @n)", conn);
        cmd.Parameters.AddWithValue("@u", userId);
        cmd.Parameters.AddWithValue("@p", person);
        cmd.Parameters.AddWithValue("@t", type);
        cmd.Parameters.AddWithValue("@a", amount);
        cmd.Parameters.AddWithValue("@d", date.Date);
        cmd.Parameters.AddWithValue("@due", due.HasValue ? (object)due.Value.Date : DBNull.Value);
        cmd.Parameters.AddWithValue("@n", string.IsNullOrWhiteSpace(note) ? DBNull.Value : note);
        cmd.ExecuteNonQuery();
    }

    public static void Delete(int loanId, int userId)
    {
        using var conn = DbConnection.Open();
        using var cmd = new MySqlCommand("DELETE FROM loans WHERE loan_id=@l AND user_id=@u", conn);
        cmd.Parameters.AddWithValue("@l", loanId);
        cmd.Parameters.AddWithValue("@u", userId);
        cmd.ExecuteNonQuery();
    }

    public static List<LoanPayment> GetPayments(int loanId, int userId)
    {
        var list = new List<LoanPayment>();
        using var conn = DbConnection.Open();
        using var cmd = new MySqlCommand(
            @"SELECT payment_id, amount, payment_date, note FROM loan_payments
              WHERE loan_id=@l AND user_id=@u ORDER BY payment_date DESC, payment_id DESC", conn);
        cmd.Parameters.AddWithValue("@l", loanId);
        cmd.Parameters.AddWithValue("@u", userId);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new LoanPayment
            {
                PaymentId = r.GetInt32(0),
                LoanId = loanId,
                Amount = r.GetDecimal(1),
                Date = r.GetDateTime(2),
                Note = r.IsDBNull(3) ? "" : r.GetString(3)
            });
        }
        return list;
    }

    /// <summary>Saves a payment only if it is not more than what is still left. Returns false otherwise.</summary>
    public static bool AddPayment(int loanId, int userId, decimal amount, DateTime date, string note)
    {
        using var conn = DbConnection.Open();
        using var tx = conn.BeginTransaction();

        decimal left;
        using (var q = new MySqlCommand(
            @"SELECT l.amount - COALESCE((SELECT SUM(p.amount) FROM loan_payments p WHERE p.loan_id = l.loan_id), 0)
              FROM loans l WHERE l.loan_id=@l AND l.user_id=@u FOR UPDATE", conn, tx))
        {
            q.Parameters.AddWithValue("@l", loanId);
            q.Parameters.AddWithValue("@u", userId);
            object o = q.ExecuteScalar();
            if (o == null || o == DBNull.Value) { tx.Rollback(); return false; }
            left = Convert.ToDecimal(o);
        }
        if (amount > left) { tx.Rollback(); return false; }

        using (var ins = new MySqlCommand(
            "INSERT INTO loan_payments (loan_id, user_id, amount, payment_date, note) VALUES (@l, @u, @a, @d, @n)", conn, tx))
        {
            ins.Parameters.AddWithValue("@l", loanId);
            ins.Parameters.AddWithValue("@u", userId);
            ins.Parameters.AddWithValue("@a", amount);
            ins.Parameters.AddWithValue("@d", date.Date);
            ins.Parameters.AddWithValue("@n", string.IsNullOrWhiteSpace(note) ? DBNull.Value : note);
            ins.ExecuteNonQuery();
        }
        tx.Commit();
        return true;
    }

    public static void DeletePayment(int paymentId, int userId)
    {
        using var conn = DbConnection.Open();
        using var cmd = new MySqlCommand("DELETE FROM loan_payments WHERE payment_id=@p AND user_id=@u", conn);
        cmd.Parameters.AddWithValue("@p", paymentId);
        cmd.Parameters.AddWithValue("@u", userId);
        cmd.ExecuteNonQuery();
    }

    /// <summary>Open (not yet paid back) amounts: what you owe, what friends owe you, and how many loans are overdue.</summary>
    public static (decimal Owe, decimal Owed, int OweCount, int OwedCount, int OverdueCount) GetTotals(int userId)
    {
        decimal owe = 0m, owed = 0m; int oweN = 0, owedN = 0, late = 0;
        foreach (var l in GetAll(userId))
        {
            if (l.IsSettled) continue;
            if (l.Type == "Borrowed") { owe += l.Outstanding; oweN++; } else { owed += l.Outstanding; owedN++; }
            if (l.IsOverdue) late++;
        }
        return (owe, owed, oweN, owedN, late);
    }
}
