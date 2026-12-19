// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Models;

/// <summary>One repayment of a loan.</summary>
public class LoanPayment
{
    public int PaymentId { get; set; }
    public int LoanId { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public string Note { get; set; } = "";
}
