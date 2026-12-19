// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Controls;

/// <summary>Income / Expense segmented switch.</summary>
public class TypeToggle : Control
{
    private string _selected = "Expense";
    public event EventHandler SelectedChanged;

    public string Selected
    {
        get => _selected;
        set
        {
            if (_selected == value) return;
            _selected = value;
            Invalidate();
            SelectedChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public TypeToggle()
    {
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint |
                 ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Color.Transparent;
        Cursor = Cursors.Hand;
        Size = new Size(380, 48);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        Selected = e.X < Width / 2 ? "Income" : "Expense";
        base.OnMouseDown(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (Width < 20 || Height < 20) return;
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using (var outer = Theme.RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), 14))
        using (var ob = new SolidBrush(Theme.Tint))
            g.FillPath(ob, outer);

        int half = Width / 2;
        DrawSegment(g, new Rectangle(4, 4, half - 6, Height - 9), "Income", "income", Theme.SuccessLight, Theme.Success, "green");
        DrawSegment(g, new Rectangle(half + 2, 4, half - 6, Height - 9), "Expense", "expense", Theme.DangerLight, Theme.Danger, "red");
    }

    private void DrawSegment(Graphics g, Rectangle r, string name, string icon, Color c1, Color c2, string iconColor)
    {
        bool on = _selected == name;
        if (on)
        {
            using var path = Theme.RoundedRect(r, 11);
            using var br = new LinearGradientBrush(r, c1, c2, 0f);
            g.FillPath(br, path);
        }
        var img = Icons.Get(icon, on ? "white" : iconColor, 18);
        using var f = Theme.Bold(10.5f);
        Size ts = TextRenderer.MeasureText(g, name, f, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.NoPadding);
        int total = 18 + 8 + ts.Width;
        int x = r.X + (r.Width - total) / 2;
        g.DrawImage(img, x, r.Y + (r.Height - 18) / 2, 18, 18);
        TextRenderer.DrawText(g, name, f, new Rectangle(x + 26, r.Y, ts.Width + 6, r.Height),
            on ? Color.White : Theme.TextMuted,
            TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.Left);
    }
}
