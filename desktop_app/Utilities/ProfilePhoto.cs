// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Utilities;

/// <summary>Stores one square profile picture per user on this PC (no database change needed).</summary>
public static class ProfilePhoto
{
    private static string Folder =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                     "PersonalExpensesApp", "photos");

    private static string PathFor(int userId) => Path.Combine(Folder, "user_" + userId + ".png");

    /// <summary>Returns a fresh copy of the saved picture, or null when the user has none.</summary>
    public static Image Load(int userId)
    {
        try
        {
            string file = PathFor(userId);
            if (!File.Exists(file)) return null;
            using var stream = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.Read);
            using var image = Image.FromStream(stream);
            return new Bitmap(image);
        }
        catch
        {
            return null;
        }
    }

    /// <summary>Crops the chosen picture to a centred square, resizes it to 256 px and saves it.</summary>
    public static void Save(int userId, string sourceFile)
    {
        Directory.CreateDirectory(Folder);
        const int size = 256;
        using var stream = new FileStream(sourceFile, FileMode.Open, FileAccess.Read, FileShare.Read);
        using var source = Image.FromStream(stream);
        using var square = new Bitmap(size, size);
        using (var g = Graphics.FromImage(square))
        {
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.SmoothingMode = SmoothingMode.HighQuality;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            int side = Math.Min(source.Width, source.Height);
            var crop = new Rectangle((source.Width - side) / 2, (source.Height - side) / 2, side, side);
            g.DrawImage(source, new Rectangle(0, 0, size, size), crop, GraphicsUnit.Pixel);
        }
        square.Save(PathFor(userId), System.Drawing.Imaging.ImageFormat.Png);
    }

    public static void Remove(int userId)
    {
        try { File.Delete(PathFor(userId)); } catch { /* nothing to remove */ }
    }
}
