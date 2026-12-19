// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp;

/// <summary>Loads PNG icons from Assets/Icons (file name pattern: name_colour.png).</summary>
public static class Icons
{
    private static readonly Dictionary<string, Image> Cache = new();

    /// <param name="name">any file in Assets/Icons, e.g. wallet, coin, banknote, card, piggy, bank, receipt, trend_up, trend_down, food, transport, bills, shopping, education, health, entertainment, salary, laptop, bell, shield, eye, filter, gift ...</param>
    /// <param name="color">white, ink, teal, green, red, amber, muted</param>
    public static Image Get(string name, string color = "white", int size = 20)
    {
        string key = $"{name}_{color}_{size}";
        if (Cache.TryGetValue(key, out var cached)) return cached;

        var bmp = new Bitmap(size, size);
        string path = Path.Combine(AppContext.BaseDirectory, "Assets", "Icons", $"{name}_{color}.png");
        if (File.Exists(path))
        {
            using var src = Image.FromFile(path);
            using var g = Graphics.FromImage(bmp);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.SmoothingMode = SmoothingMode.HighQuality;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.DrawImage(src, 0, 0, size, size);
        }
        Cache[key] = bmp;
        return bmp;
    }

    public static Image Logo(int size)
    {
        string key = $"logo_{size}";
        if (Cache.TryGetValue(key, out var cached)) return cached;

        var bmp = new Bitmap(size, size);
        string path = Path.Combine(AppContext.BaseDirectory, "Assets", "logo.png");
        if (File.Exists(path))
        {
            using var src = Image.FromFile(path);
            using var g = Graphics.FromImage(bmp);
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.SmoothingMode = SmoothingMode.HighQuality;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.DrawImage(src, 0, 0, size, size);
        }
        Cache[key] = bmp;
        return bmp;
    }

    public static Icon AppIcon()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "Assets", "app.ico");
        try { return File.Exists(path) ? new Icon(path) : null; }
        catch { return null; }
    }
}
