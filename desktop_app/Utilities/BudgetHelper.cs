// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Utilities;

public enum BudgetLevel { None, Ok, Warning, Over }

/// <summary>Budget percentage and warning levels (warning at 90%, over budget at 100%).</summary>
public static class BudgetHelper
{
    public const decimal WarningPercent = 90m;

    public static decimal Percent(decimal budget, decimal spent) =>
        budget <= 0 ? 0 : spent / budget * 100m;

    public static BudgetLevel GetLevel(decimal budget, decimal spent)
    {
        if (budget <= 0) return BudgetLevel.None;
        decimal pct = Percent(budget, spent);
        if (pct >= 100m) return BudgetLevel.Over;
        if (pct >= WarningPercent) return BudgetLevel.Warning;
        return BudgetLevel.Ok;
    }

    public static string Message(BudgetLevel level, decimal pct) => level switch
    {
        BudgetLevel.Over => $"You are over budget: {pct:0}% of this month's budget has been spent.",
        BudgetLevel.Warning => $"Warning: {pct:0}% of this month's budget is already used.",
        BudgetLevel.Ok => $"You are on track: {pct:0}% of the budget used.",
        _ => "No budget set for this month."
    };

    public static Color ColorFor(BudgetLevel level) => level switch
    {
        BudgetLevel.Over => Theme.Danger,
        BudgetLevel.Warning => Theme.Warning,
        BudgetLevel.Ok => Theme.Success,
        _ => Theme.TextMuted
    };
}
