// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Controls;

/// <summary>Panel with a smooth gradient background and optional soft decorative circles.</summary>
public class GradientPanel : Panel
{
    public Color ColorStart { get; set; } = Theme.AccentDark;
    public Color ColorEnd { get; set; } = Theme.AccentLight;
    public float Angle { get; set; } = 45f;
    public bool Decorations { get; set; }

    public GradientPanel()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    protected override void OnPaintBackground(PaintEventArgs e) { /* painted in OnPaint */ }

    protected override void OnPaint(PaintEventArgs e)
    {
        if (Width < 2 || Height < 2) return;
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using (var br = new LinearGradientBrush(new Rectangle(0, 0, Width, Height), ColorStart, ColorEnd, Angle))
            g.FillRectangle(br, 0, 0, Width, Height);

        if (Decorations)
        {
            using var b1 = new SolidBrush(Color.FromArgb(26, 255, 255, 255));
            using var b2 = new SolidBrush(Color.FromArgb(18, 255, 255, 255));
            using var b3 = new SolidBrush(Color.FromArgb(14, 255, 255, 255));
            g.FillEllipse(b1, Width - 230, -110, 360, 360);
            g.FillEllipse(b2, -120, Height - 250, 340, 340);
            g.FillEllipse(b3, Width - 150, Height / 2 + 40, 220, 220);
        }
    }
}
