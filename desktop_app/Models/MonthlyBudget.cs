// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Models;

/// <summary>The spending limit set for one month.</summary>
public class MonthlyBudget
{
    public int BudgetId { get; set; }
    public int UserId { get; set; }
    public DateTime Month { get; set; }   // always the first day of the month
    public decimal Amount { get; set; }
}
