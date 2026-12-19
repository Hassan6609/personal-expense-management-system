// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Models;

/// <summary>An income or expense category.</summary>
public class Category
{
    public int CategoryId { get; set; }
    public int UserId { get; set; }
    public string Name { get; set; }
    public string Type { get; set; }      // "Income" or "Expense"
    public bool IsDefault { get; set; }

    public override string ToString() => Name;
}
