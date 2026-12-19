// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Utilities;

/// <summary>Picks a nice icon for a category (by its name).</summary>
public static class CategoryIcons
{
    public static string NameFor(string categoryName, string type)
    {
        switch ((categoryName ?? "").Trim().ToLowerInvariant())
        {
            case "food": return "food";
            case "transport": return "transport";
            case "bills": return "bills";
            case "shopping": return "shopping";
            case "education": return "education";
            case "health": return "health";
            case "entertainment": return "entertainment";
            case "salary": return "salary";
            case "allowance": return "coin";
            case "freelance": return "laptop";
            case "other": return "dots";
            default: return type == "Income" ? "banknote" : "categories";
        }
    }

    public static Image Get(string categoryName, string type, int size = 24) =>
        Icons.Get(NameFor(categoryName, type), type == "Income" ? "green" : "teal", size);
}
