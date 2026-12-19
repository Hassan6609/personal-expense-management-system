// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Models;

/// <summary>A pending password reset request.</summary>
public class ResetRecord
{
    public int UserId { get; set; }
    public string CodeHash { get; set; }
    public DateTime ExpiresUtc { get; set; }
    public DateTime SentUtc { get; set; }
    public int Attempts { get; set; }
}
