// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Controls;

/// <summary>Menu item for the dark sidebar (icon + text, soft highlight when active / hovered).</summary>
public class SidebarButton : Control
{
    private bool _active, _hover;
    private float _hoverT;
    private readonly System.Windows.Forms.Timer _anim = new() { Interval = 16 };
    public string IconName { get; set; } = "dashboard";
    public bool Active { get => _active; set { _active = value; Invalidate(); } }

    public SidebarButton()
    {
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint |
                 ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        SetStyle(ControlStyles.Selectable, false);
        TabStop = false;
        BackColor = Color.Transparent;
        Cursor = Cursors.Hand;
        Size = new Size(250, 48);
        _anim.Tick += (s, e) =>
        {
            float target = _hover ? 1f : 0f;
            float diff = target - _hoverT;
            if (Math.Abs(diff) < 0.08f) { _hoverT = target; _anim.Stop(); }
            else _hoverT += diff * 0.28f;
            Invalidate();
        };
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _anim.Dispose();
        base.Dispose(disposing);
    }

    protected override void OnMouseEnter(EventArgs e) { _hover = true; _anim.Start(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hover = false; _anim.Start(); base.OnMouseLeave(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        var pill = new Rectangle(14, 3, Width - 29, Height - 7);
        if (_active)
        {
            using var path = Theme.RoundedRect(pill, 11);
            using var br = new LinearGradientBrush(pill, Theme.Accent, Theme.AccentLight, 0f);
            g.FillPath(br, path);

            // Subtle white indicator bar on the left of active item
            using var bar = Theme.RoundedRect(new Rectangle(4, 10, 4, Height - 21), 2);
            using var wb = new SolidBrush(Color.White);
            g.FillPath(wb, bar);
        }
        else if (_hoverT > 0.01f)
        {
            using var path = Theme.RoundedRect(pill, 11);
            using var br = new SolidBrush(Color.FromArgb((int)(28 * _hoverT), 255, 255, 255));
            g.FillPath(br, path);
        }

        g.DrawImage(Icons.Get(IconName, _active || _hover ? "white" : "muted", 22), 34, (Height - 22) / 2, 22, 22);
        using var f = _active ? Theme.Bold(10.5f) : Theme.Regular(10.5f);
        TextRenderer.DrawText(g, Text, f, new Rectangle(70, 0, Width - 80, Height),
            _active ? Color.White : Theme.Lerp(Theme.SidebarText, Color.White, _hoverT),
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.SingleLine |
            TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
    }
}
