// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Controls;

/// <summary>Modern rounded button with gradient, hover / pressed colours and an optional icon.</summary>
public class RoundedButton : Button
{
    public Color ColorTop { get; set; } = Theme.AccentDark;
    public Color ColorBottom { get; set; } = Theme.AccentLight;
    public Color? TextColor { get; set; }
    public bool Outline { get; set; }
    public Color OutlineColor { get; set; } = Theme.Accent;
    public int Radius { get; set; } = 12;
    public bool IconRight { get; set; }

    private bool _hover, _down;
    private float _hoverT;
    private readonly System.Windows.Forms.Timer _anim = new() { Interval = 16 };

    public RoundedButton()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Cursor = Cursors.Hand;
        Font = Theme.Bold(10f);
        Size = new Size(140, 40);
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
    protected override void OnMouseLeave(EventArgs e) { _hover = false; _down = false; _anim.Start(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { _down = true; Invalidate(); base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { _down = false; Invalidate(); base.OnMouseUp(e); }
    protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); Invalidate(); }
    protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); Invalidate(); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
        g.Clear(Theme.EffectiveBack(this));
        if (Width < 6 || Height < 6) return;

        var rect = new Rectangle(0, 0, Width - 1, Height - 1);
        using var path = Theme.RoundedRect(rect, Radius);
        Color textColor;

        if (Outline)
        {
            Color fill = !Enabled ? Theme.InputFill : Theme.Lerp(Color.White, Theme.Tint, _hoverT);
            using (var b = new SolidBrush(fill)) g.FillPath(b, path);
            using (var p = new Pen(Enabled ? OutlineColor : Theme.Border, 1.5f)) g.DrawPath(p, path);
            textColor = Enabled ? (TextColor ?? Theme.Accent) : Color.FromArgb(148, 163, 184);
        }
        else
        {
            Color top = ColorTop, bottom = ColorBottom;
            if (!Enabled) { top = bottom = Color.FromArgb(203, 213, 225); }
            else if (_down) { top = ControlPaint.Dark(top, 0.1f); bottom = ControlPaint.Dark(bottom, 0.1f); }
            else if (_hoverT > 0.01f)
            {
                top = Theme.Lerp(top, ControlPaint.Light(top, 0.16f), _hoverT);
                bottom = Theme.Lerp(bottom, ControlPaint.Light(bottom, 0.16f), _hoverT);
            }
            using (var br = new LinearGradientBrush(rect, top, bottom, 0f)) g.FillPath(br, path);
            textColor = TextColor ?? Color.White;
        }

        string txt = Text ?? "";
        Image img = Image;
        const TextFormatFlags flags = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix;
        Size ts = txt.Length == 0 ? Size.Empty : TextRenderer.MeasureText(g, txt, Font, new Size(int.MaxValue, int.MaxValue), flags);
        int iw = img?.Width ?? 0;
        int gap = iw > 0 && ts.Width > 0 ? 9 : 0;
        int total = iw + gap + ts.Width;
        int x = Math.Max(4, (Width - total) / 2);

        int textX = IconRight ? x : x + iw + gap;
        int imgX = IconRight ? x + ts.Width + gap : x;

        if (img != null) g.DrawImage(img, imgX, (Height - img.Height) / 2, img.Width, img.Height);
        if (ts.Width > 0)
            TextRenderer.DrawText(g, txt, Font, new Rectangle(textX, 0, ts.Width + 6, Height), textColor,
                flags | TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
    }
}
