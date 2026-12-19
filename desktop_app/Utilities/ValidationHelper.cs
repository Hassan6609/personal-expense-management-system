// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

using System.Net.Mail;

namespace PersonalExpensesApp.Utilities;

/// <summary>Checks e-mail, amount and password input.</summary>
public static class ValidationHelper
{
    public const decimal MaxAmount = 9999999999.99m;

    public static bool IsValidEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email)) return false;
        try
        {
            var addr = new MailAddress(email.Trim());
            return addr.Address == email.Trim() && addr.Host.Contains('.');
        }
        catch { return false; }
    }

    public static bool TryParseAmount(string text, out decimal amount)
    {
        amount = 0;
        if (string.IsNullOrWhiteSpace(text)) return false;
        if (!decimal.TryParse(text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out amount)) return false;
        amount = Math.Round(amount, 2);
        return amount > 0 && amount <= MaxAmount;
    }

    /// <summary>At least 8 characters with an upper-case letter, a digit and a symbol.</summary>
    public static bool IsStrongPassword(string password, out string message)
    {
        message = "";
        if (string.IsNullOrEmpty(password) || password.Length < 8) { message = "Password must be at least 8 characters."; return false; }
        if (!password.Any(char.IsUpper)) { message = "Password needs at least one upper-case letter (A-Z)."; return false; }
        if (!password.Any(char.IsDigit)) { message = "Password needs at least one number (0-9)."; return false; }
        if (!password.Any(c => !char.IsLetterOrDigit(c))) { message = "Password needs at least one symbol, for example ! @ # $ %."; return false; }
        return true;
    }
}
