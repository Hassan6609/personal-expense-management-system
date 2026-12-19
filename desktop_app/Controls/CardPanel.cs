// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Controls;

/// <summary>Rounded card with a soft shadow. Can also be filled with a gradient (hero cards).</summary>
public class CardPanel : Panel
{
    private const int ShadowW = 6;
    private const int ShadowH = 7;

    public int Radius { get; set; } = 14;
    public Color BorderColor { get; set; } = Theme.Border;
    public Color GradientStart { get; set; } = Color.Empty;
    public Color GradientEnd { get; set; } = Color.Empty;
    public bool ShowShadow { get; set; } = true;
    public bool Hoverable { get; set; }

    private bool _hover;
    private bool HasGradient => GradientStart.A != 0;

    public CardPanel()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Color.White;
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        if (Hoverable) { _hover = true; Invalidate(); }
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        if (Hoverable)
        {
            var pt = PointToClient(Cursor.Position);
            if (!ClientRectangle.Contains(pt)) { _hover = false; Invalidate(); }
        }
        base.OnMouseLeave(e);
    }

    // Children dock inside the card body, not over the shadow strip.
    public override Rectangle DisplayRectangle
    {
        get
        {
            var r = base.DisplayRectangle;
            return new Rectangle(r.X, r.Y, Math.Max(0, r.Width - ShadowW), Math.Max(0, r.Height - ShadowH));
        }
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        e.Graphics.Clear(Parent?.BackColor ?? Theme.Background);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        int bw = Width - ShadowW, bh = Height - ShadowH;
        if (bw < 8 || bh < 8) return;
        var body = new Rectangle(0, 0, bw - 1, bh - 1);

        if (ShowShadow)
        {
            for (int k = ShadowW - 1; k >= 1; k--)
            {
                using var sp = Theme.RoundedRect(new Rectangle(k, k + 1, bw - 1, bh - 1), Radius);
                using var sb = new SolidBrush(Color.FromArgb(7, 15, 23, 42));
                g.FillPath(sb, sp);
            }
        }

        using var path = Theme.RoundedRect(body, Radius);
        if (HasGradient)
        {
            using (var gb = new LinearGradientBrush(body, GradientStart, GradientEnd, 25f))
                g.FillPath(gb, path);
            g.SetClip(path);
            using (var c1 = new SolidBrush(Color.FromArgb(32, 255, 255, 255)))
            using (var c2 = new SolidBrush(Color.FromArgb(22, 255, 255, 255)))
            {
                g.FillEllipse(c1, bw - 190, -70, 270, 270);
                g.FillEllipse(c2, bw - 90, bh - 120, 200, 200);
            }
            g.ResetClip();
        }
        else
        {
            using var fill = new SolidBrush(Color.White);
            using var pen = new Pen(_hover ? Theme.HoverBorder : BorderColor, _hover ? 1.4f : 1f);
            g.FillPath(fill, path);
            g.DrawPath(pen, path);
        }
    }
}
