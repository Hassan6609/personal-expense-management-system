// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Models;

/// <summary>One income or expense entry.</summary>
public class TransactionRecord
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; }
    public string Type { get; set; }      // "Income" or "Expense"
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public string PaymentMethod { get; set; } = "Cash";
    public string Note { get; set; } = "";
}
