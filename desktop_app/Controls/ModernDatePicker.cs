// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Controls;

/// <summary>Rounded date field that opens a calendar when clicked.</summary>
public class ModernDatePicker : Control
{
    private DateTime _value = DateTime.Today;
    private bool _hover, _open;

    public event EventHandler ValueChanged;
    public string DateFormat { get; set; } = "dd MMM yyyy";

    public ModernDatePicker()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Size = new Size(200, 46);
        Cursor = Cursors.Hand;
        Font = Theme.Regular(10.5f);
        ForeColor = Theme.Primary;
    }

    public DateTime Value
    {
        get => _value;
        set
        {
            var v = value.Date;
            bool changed = v != _value;
            _value = v;
            Invalidate();
            if (changed) ValueChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left) ShowCalendar();
        base.OnMouseDown(e);
    }

    private void ShowCalendar()
    {
        var cal = new MonthCalendar { MaxSelectionCount = 1, ShowTodayCircle = true };
        cal.SetDate(_value);
        var host = new ToolStripControlHost(cal) { Margin = Padding.Empty, Padding = Padding.Empty };
        var dd = new ToolStripDropDown { AutoClose = true, Padding = Padding.Empty };
        dd.Items.Add(host);
        cal.DateSelected += (s, e) => { Value = e.Start; dd.Close(); };
        dd.Closed += (s, e) => { _open = false; Invalidate(); BeginInvoke(new Action(dd.Dispose)); };
        _open = true;
        Invalidate();
        dd.Show(this, new Point(0, Height + 2));
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Theme.EffectiveBack(this));
        if (Width < 30 || Height < 20) return;

        using var path = Theme.RoundedRect(new Rectangle(2, 2, Width - 5, Height - 5), 12);
        using (var fill = new SolidBrush(_hover || _open ? Color.White : Theme.InputFill)) g.FillPath(fill, path);
        if (_open)
        {
            using var glow = new Pen(Color.FromArgb(55, Theme.Accent), 4f);
            g.DrawPath(glow, path);
        }
        using (var pen = new Pen(_open ? Theme.Accent : Theme.InputBorder, _open ? 1.8f : 1f)) g.DrawPath(pen, path);

        g.DrawImage(Icons.Get("calendar", _open ? "teal" : "muted", 20), 16, (Height - 20) / 2, 20, 20);
        TextRenderer.DrawText(g, _value.ToString(DateFormat, CultureInfo.CurrentCulture), Font,
            new Rectangle(48, 0, Width - 56, Height), ForeColor,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
    }
}
