// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Controls;

/// <summary>Rounded coloured square with an icon in the middle.</summary>
public class IconTile : Control
{
    public string IconName { get; set; } = "wallet";
    public string IconColor { get; set; } = "white";
    public Color TileColor { get; set; } = Theme.Accent;
    public int IconSize { get; set; } = 24;
    public int Radius { get; set; } = 12;

    public IconTile()
    {
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint |
                 ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Color.Transparent;
        Size = new Size(44, 44);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using (var path = Theme.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), Radius))
        using (var br = new SolidBrush(TileColor))
            g.FillPath(br, path);
        var img = Icons.Get(IconName, IconColor, IconSize);
        g.DrawImage(img, (Width - IconSize) / 2, (Height - IconSize) / 2, IconSize, IconSize);
    }
}
