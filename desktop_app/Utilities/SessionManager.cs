// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Utilities;

/// <summary>Keeps the signed-in user and the selected month.</summary>
public static class SessionManager
{
    public static User CurrentUser { get; private set; }
    public static int UserId => CurrentUser.UserId;

    /// <summary>First day of the month chosen in the top bar.</summary>
    public static DateTime SelectedMonth { get; set; } = FirstOfMonth(DateTime.Today);
    public static DateTime MonthEnd => SelectedMonth.AddMonths(1);

    public static event Action ProfileChanged;

    public static DateTime FirstOfMonth(DateTime d) => new DateTime(d.Year, d.Month, 1);

    public static void Login(User user)
    {
        ClearSession();                       // nothing from a previous user can survive
        CurrentUser = user;
        SelectedMonth = FirstOfMonth(DateTime.Today);
    }

    public static void Logout() => ClearSession();

    /// <summary>
    /// Destructive clean-up: wipes the secret, drops the user reference, resets every static value
    /// and detaches old listeners. (There is no balance cache: every number is read from the database.)
    /// </summary>
    private static void ClearSession()
    {
        if (CurrentUser != null) CurrentUser.PasswordHash = null;
        CurrentUser = null;
        SelectedMonth = FirstOfMonth(DateTime.Today);
        ProfileChanged = null;
    }

    /// <summary>Whether this user wants to use monthly budgets (stored on this PC).</summary>
    public static bool BudgetsEnabled => CurrentUser == null || LocalSettings.GetFlag("budgets_" + CurrentUser.UserId, true);

    public static void SetBudgetsEnabled(bool enabled)
    {
        if (CurrentUser == null) return;
        LocalSettings.SetFlag("budgets_" + CurrentUser.UserId, enabled);
        ProfileChanged?.Invoke();
    }

    /// <summary>Tells the sidebar (and other listeners) that the profile picture or name changed.</summary>
    public static void NotifyProfileChanged() => ProfileChanged?.Invoke();

    public static void UpdateProfile(string fullName, string currencyLabel)
    {
        CurrentUser.FullName = fullName;
        CurrentUser.CurrencyLabel = currencyLabel;
        ProfileChanged?.Invoke();
    }

    public static string Money(decimal amount) =>
        $"{CurrentUser?.CurrencyLabel ?? "Rs"} {amount.ToString("N2", CultureInfo.CurrentCulture)}";
}
