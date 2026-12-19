// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Utilities;

/// <summary>Remembers the last signed-in email on this PC (no password is ever stored).</summary>
public static class LocalSettings
{
    private static string Folder =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "PersonalExpensesApp");

    private static string FilePath => Path.Combine(Folder, "remember.txt");

    public static string LoadRememberedEmail()
    {
        try { return File.Exists(FilePath) ? File.ReadAllText(FilePath).Trim() : ""; }
        catch { return ""; }
    }

    public static void SaveRememberedEmail(string email)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                if (File.Exists(FilePath)) File.Delete(FilePath);
                return;
            }
            Directory.CreateDirectory(Folder);
            File.WriteAllText(FilePath, email.Trim());
        }
        catch { /* not important */ }
    }

    private static string FlagsPath => Path.Combine(Folder, "flags.txt");

    public static bool GetFlag(string key, bool defaultValue)
    {
        try
        {
            if (!File.Exists(FlagsPath)) return defaultValue;
            foreach (string line in File.ReadAllLines(FlagsPath))
            {
                int i = line.IndexOf('=');
                if (i > 0 && line.Substring(0, i).Trim() == key) return line.Substring(i + 1).Trim() == "1";
            }
        }
        catch { /* use the default */ }
        return defaultValue;
    }

    public static void SetFlag(string key, bool value)
    {
        try
        {
            Directory.CreateDirectory(Folder);
            var lines = File.Exists(FlagsPath)
                ? File.ReadAllLines(FlagsPath).Where(l => !l.StartsWith(key + "=")).ToList()
                : new List<string>();
            lines.Add(key + "=" + (value ? "1" : "0"));
            File.WriteAllLines(FlagsPath, lines);
        }
        catch { /* not important */ }
    }
}
