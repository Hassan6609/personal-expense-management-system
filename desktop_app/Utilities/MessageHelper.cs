// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Utilities;

/// <summary>Common message boxes.</summary>
public static class MessageHelper
{
    private const string Title = "Personal Expenses";

    public static void Info(string message) =>
        MessageBox.Show(message, Title, MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static void Warning(string message) =>
        MessageBox.Show(message, Title, MessageBoxButtons.OK, MessageBoxIcon.Warning);

    public static void Error(string message) =>
        MessageBox.Show(message, Title, MessageBoxButtons.OK, MessageBoxIcon.Error);

    public static bool Confirm(string message) =>
        MessageBox.Show(message, Title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    public static void DbError(Exception ex) =>
        Error("Something went wrong while talking to the database.\n" +
              "Please check that MySQL is running and that appsettings.json is correct.\n\nDetails: " + ex.Message);
}
