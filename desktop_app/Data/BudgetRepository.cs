// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Data;

/// <summary>Reads and saves the monthly budget (table: monthly_budgets).</summary>
public static class BudgetRepository
{
    public static MonthlyBudget Get(int userId, DateTime month)
    {
        var first = SessionManager.FirstOfMonth(month);
        using var conn = DbConnection.Open();
        using var cmd = new MySqlCommand(
            "SELECT budget_id, budget_amount FROM monthly_budgets WHERE user_id=@u AND budget_month=@m", conn);
        cmd.Parameters.AddWithValue("@u", userId);
        cmd.Parameters.AddWithValue("@m", first);
        using var r = cmd.ExecuteReader();
        if (!r.Read()) return null;
        return new MonthlyBudget { BudgetId = r.GetInt32(0), UserId = userId, Month = first, Amount = r.GetDecimal(1) };
    }

    public static void Save(int userId, DateTime month, decimal amount)
    {
        using var conn = DbConnection.Open();
        using var cmd = new MySqlCommand(
            @"INSERT INTO monthly_budgets (user_id, budget_month, budget_amount) VALUES (@u, @m, @a)
              ON DUPLICATE KEY UPDATE budget_amount = VALUES(budget_amount)", conn);
        cmd.Parameters.AddWithValue("@u", userId);
        cmd.Parameters.AddWithValue("@m", SessionManager.FirstOfMonth(month));
        cmd.Parameters.AddWithValue("@a", amount);
        cmd.ExecuteNonQuery();
    }

    /// <summary>Removes the budget of a month (the user may not want a budget at all).</summary>
    public static void Delete(int userId, DateTime month)
    {
        using var conn = DbConnection.Open();
        using var cmd = new MySqlCommand("DELETE FROM monthly_budgets WHERE user_id=@u AND budget_month=@m", conn);
        cmd.Parameters.AddWithValue("@u", userId);
        cmd.Parameters.AddWithValue("@m", SessionManager.FirstOfMonth(month));
        cmd.ExecuteNonQuery();
    }
}
