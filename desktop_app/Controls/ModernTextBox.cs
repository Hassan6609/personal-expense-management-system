// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Controls;

/// <summary>Rounded text box with a left icon, focus glow and an eye button for passwords.</summary>
public class ModernTextBox : Control
{
    private readonly TextBox inner = new() { BorderStyle = BorderStyle.None };
    private bool _focused, _eye;
    private string _icon;

    public ModernTextBox()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        SetStyle(ControlStyles.Selectable, false);
        TabStop = false;
        Size = new Size(300, 46);

        inner.Font = Theme.Regular(11f);
        inner.ForeColor = Theme.Primary;
        inner.BackColor = Theme.InputFill;
        Controls.Add(inner);

        inner.Enter += (s, e) => { _focused = true; ApplyFill(); Invalidate(); };
        inner.Leave += (s, e) => { _focused = false; ApplyFill(); Invalidate(); };
        inner.TextChanged += (s, e) => OnTextChanged(EventArgs.Empty);
        inner.KeyPress += (s, e) => OnKeyPress(e);
        LayoutInner();
    }

    public string IconName { get => _icon; set { _icon = value; LayoutInner(); Invalidate(); } }
    public string PlaceholderText { get => inner.PlaceholderText; set => inner.PlaceholderText = value; }
    public int MaxLength { get => inner.MaxLength; set => inner.MaxLength = value; }
    public bool ReadOnly { get => inner.ReadOnly; set { inner.ReadOnly = value; ApplyFill(); Invalidate(); } }

    public bool UseSystemPasswordChar
    {
        get => inner.UseSystemPasswordChar;
        set { inner.UseSystemPasswordChar = value; if (value) _eye = true; LayoutInner(); Invalidate(); }
    }

    public override string Text { get => inner.Text; set => inner.Text = value; }
    public void Clear() => inner.Clear();
    public new bool Focus() => inner.Focus();

    private Color Fill => ReadOnly ? Theme.ReadOnlyFill : (_focused ? Color.White : Theme.InputFill);
    private void ApplyFill() => inner.BackColor = Fill;

    private void LayoutInner()
    {
        int left = _icon != null ? 48 : 16;
        int right = _eye ? 48 : 14;
        inner.Location = new Point(left, Math.Max(0, (Height - inner.Height) / 2));
        inner.Width = Math.Max(20, Width - left - right);
    }

    protected override void OnResize(EventArgs e) { base.OnResize(e); LayoutInner(); }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (_eye && e.X >= Width - 46)
        {
            inner.UseSystemPasswordChar = !inner.UseSystemPasswordChar;
            Invalidate();
            return;
        }
        inner.Focus();
        base.OnMouseDown(e);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        Cursor = _eye && e.X >= Width - 46 ? Cursors.Hand : Cursors.IBeam;
        base.OnMouseMove(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(Theme.EffectiveBack(this));
        if (Width < 20 || Height < 20) return;

        using var path = Theme.RoundedRect(new Rectangle(2, 2, Width - 5, Height - 5), 12);
        using (var fill = new SolidBrush(Fill)) g.FillPath(fill, path);
        if (_focused)
        {
            using var glow = new Pen(Color.FromArgb(55, Theme.Accent), 4f);
            g.DrawPath(glow, path);
        }
        using (var pen = new Pen(_focused ? Theme.Accent : Theme.InputBorder, _focused ? 1.8f : 1f))
            g.DrawPath(pen, path);

        if (_icon != null)
            g.DrawImage(Icons.Get(_icon, _focused ? "teal" : "muted", 20), 18, (Height - 20) / 2, 20, 20);
        if (_eye)
            g.DrawImage(Icons.Get(inner.UseSystemPasswordChar ? "eye" : "eye_off", "muted", 20), Width - 38, (Height - 20) / 2, 20, 20);
    }
}
