// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Controls;

/// <summary>Rounded drop-down list (replaces the old-looking Windows ComboBox).</summary>
public class ModernSelect : Control
{
    private int _index = -1;
    private bool _hover, _open;

    public List<object> Items { get; } = new();
    public event EventHandler SelectedIndexChanged;

    public ModernSelect()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Size = new Size(200, 46);
        Cursor = Cursors.Hand;
        Font = Theme.Regular(10.5f);
        ForeColor = Theme.Primary;
    }

    public int SelectedIndex
    {
        get => _index;
        set
        {
            if (value < -1 || value >= Items.Count) value = -1;
            bool changed = _index != value;
            _index = value;
            Invalidate();
            if (changed) SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    public object SelectedItem
    {
        get => _index >= 0 && _index < Items.Count ? Items[_index] : null;
        set => SelectedIndex = value == null ? -1 : Items.IndexOf(value);
    }

    public override string Text
    {
        get => SelectedItem?.ToString() ?? "";
        set { }
    }

    protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left) ShowMenu();
        base.OnMouseDown(e);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Down || e.KeyCode == Keys.F4) { ShowMenu(); e.Handled = true; }
        base.OnKeyDown(e);
    }

    private void ShowMenu()
    {
        if (Items.Count == 0) return;
        var menu = new ContextMenuStrip { Font = Theme.Regular(10.5f), ShowImageMargin = false, MinimumSize = new Size(Width, 0) };
        for (int i = 0; i < Items.Count; i++)
        {
            var item = new ToolStripMenuItem(Items[i]?.ToString() ?? "") { Tag = i };
            if (i == _index) item.Font = Theme.Bold(10.5f);
            item.Click += (s, e) => SelectedIndex = (int)((ToolStripMenuItem)s).Tag;
            menu.Items.Add(item);
        }
        menu.Closed += (s, e) => { _open = false; Invalidate(); BeginInvoke(new Action(menu.Dispose)); };
        _open = true;
        Invalidate();
        menu.Show(this, new Point(0, Height + 2));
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

        string txt = Text;
        TextRenderer.DrawText(g, txt.Length > 0 ? txt : "Select...", Font, new Rectangle(16, 0, Width - 56, Height),
            txt.Length > 0 ? ForeColor : Theme.TextMuted,
            TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.SingleLine |
            TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);

        // chevron
        int cx = Width - 28, cy = Height / 2;
        using var cp = new Pen(Theme.TextMuted, 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
        g.DrawLines(cp, new[] { new Point(cx - 5, cy - 2), new Point(cx, cy + 3), new Point(cx + 5, cy - 2) });
    }
}
