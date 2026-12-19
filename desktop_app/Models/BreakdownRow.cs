// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Models;

/// <summary>One line of the report: a category with its number of entries and total.</summary>
public class BreakdownRow
{
    public string Category { get; set; }
    public string Type { get; set; }
    public int Count { get; set; }
    public decimal Total { get; set; }
}
