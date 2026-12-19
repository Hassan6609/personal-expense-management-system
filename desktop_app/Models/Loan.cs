// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Models;

/// <summary>Money borrowed from a friend ("Borrowed") or lent to a friend ("Lent").</summary>
public class Loan
{
    public int LoanId { get; set; }
    public int UserId { get; set; }
    public string Person { get; set; }
    public string Type { get; set; }          // "Borrowed" or "Lent"
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public DateTime? DueDate { get; set; }
    public string Note { get; set; } = "";
    public decimal Paid { get; set; }

    public decimal Outstanding => Math.Max(0m, Amount - Paid);
    public bool IsSettled => Outstanding <= 0m;
    public bool IsOverdue => !IsSettled && DueDate.HasValue && DueDate.Value.Date < DateTime.Today;
    public string Status => IsSettled ? "Settled" : IsOverdue ? "Overdue" : "Open";
}
