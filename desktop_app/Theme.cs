// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp;

/// <summary>All colours, fonts and small styling helpers live here.</summary>
public static class Theme
{
    private static Color H(string hex) => ColorTranslator.FromHtml(hex);

    // ---- Brand palette ----
    public static readonly Color Primary = H("#0F172A"); // deep slate-navy - headings, sidebar
    public static readonly Color PrimaryMid = H("#1E293B");
    public static readonly Color Accent = H("#4F46E5"); // indigo - buttons, highlights
    public static readonly Color AccentDark = H("#3730A3"); // deeper indigo for contrast
    public static readonly Color AccentLight = H("#6366F1"); // clean soft indigo gradient end
    public static readonly Color BrandEnd = H("#1E1B4B"); // deep indigo brand panel
    public static readonly Color SidebarText = H("#94A3B8");
    public static readonly Color Background = H("#F3F5FA");
    public static readonly Color Success = H("#16A34A"); // green - income
    public static readonly Color SuccessLight = H("#22C55E");
    public static readonly Color Warning = H("#D97706"); // warm amber
    public static readonly Color Danger = H("#E11D48"); // rose - expenses
    public static readonly Color DangerLight = H("#F43F5E");

    // ---- Supporting colours ----
    public static readonly Color TextMuted = H("#64748B");
    public static readonly Color Border = H("#E2E8F0");
    public static readonly Color HoverBorder = H("#C7D2FE");
    public static readonly Color InputFill = H("#F8FAFC");
    public static readonly Color InputBorder = H("#CBD5E1");
    public static readonly Color ReadOnlyFill = H("#F1F5F9");
    public static readonly Color Tint = H("#EEF2FF");
    public static readonly Color LightText = H("#C7D2FE");
    public static readonly Color WarningBack = H("#FEF3C7");
    public static readonly Color WarningText = H("#92400E");
    public static readonly Color DangerBack = H("#FFE4E6");
    public static readonly Color DangerText = H("#9F1239");

    public const string FontName = "Segoe UI";
    public const string FontSemibold = "Segoe UI Semibold";

    /// <summary>Makes ALL text in the app bigger or smaller: 1.0 = normal, 0.9 = 10% smaller, 0.85 = even smaller.</summary>
    public const float FontScale = 1.0f;

    public static Font Regular(float size = 10f) => new Font(FontName, size * FontScale, FontStyle.Regular);
    public static Font Bold(float size = 10f) => new Font(FontSemibold, size * FontScale, FontStyle.Regular);

    public static Label MakeLabel(string text, float size = 10f, bool bold = false, Color? color = null)
    {
        return new Label
        {
            Text = text,
            AutoSize = true,
            Font = bold ? Bold(size) : Regular(size),
            ForeColor = color ?? Primary,
            BackColor = Color.Transparent
        };
    }

    /// <summary>First opaque background colour found going up the parents (used to paint rounded corners).</summary>
    public static Color EffectiveBack(Control c)
    {
        for (var p = c.Parent; p != null; p = p.Parent)
            if (p.BackColor.A == 255) return p.BackColor;
        return Color.White;
    }

    /// <summary>Time-of-day greeting: morning 5-12, afternoon 12-17, evening 17-21, otherwise night.</summary>

    public static string Greeting(DateTime time)
    {
        int h = time.Hour;
        return h < 5 ? "Good night" : h < 12 ? "Good morning" : h < 17 ? "Good afternoon" : h < 21 ? "Good evening" : "Good night";
    }

    public static string Initials(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return "U";
        var parts = name.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        string s = parts[0].Substring(0, 1);
        if (parts.Length > 1) s += parts[^1].Substring(0, 1);
        return s.ToUpperInvariant();
    }

    // ---- Buttons ----
    /// <summary>Gradient button. Pass Theme.Primary/Accent for the main action, Success / Danger for green / red, TextMuted for a quiet outline (cancel).</summary>
    public static RoundedButton MakeButton(string text, Color back, string icon = null, int width = 140, int height = 40)
    {
        var b = new RoundedButton { Text = text, Size = new Size(width, height) };
        int argb = back.ToArgb();
        bool outline = false;
        if (argb == Primary.ToArgb() || argb == Accent.ToArgb()) { b.ColorTop = Accent; b.ColorBottom = AccentLight; }
        else if (argb == Success.ToArgb()) { b.ColorTop = SuccessLight; b.ColorBottom = Success; }
        else if (argb == Danger.ToArgb()) { b.ColorTop = DangerLight; b.ColorBottom = Danger; }
        else if (argb == TextMuted.ToArgb())
        {
            outline = true; b.Outline = true; b.OutlineColor = InputBorder; b.TextColor = TextMuted;
        }
        else { b.ColorTop = back; b.ColorBottom = ControlPaint.Dark(back, 0.08f); }

        if (icon != null) b.Image = Icons.Get(icon, outline ? "muted" : "white", 18);
        return b;
    }

    public static RoundedButton MakeOutlineButton(string text, string icon = null, int width = 140, int height = 40)
    {
        var b = new RoundedButton { Text = text, Size = new Size(width, height), Outline = true, OutlineColor = Accent, TextColor = Accent };
        if (icon != null) b.Image = Icons.Get(icon, "teal", 18);
        return b;
    }

    // ---- Inputs ----
    public static void StyleInput(Control c)
    {
        c.Font = Regular(10.5f);
        c.ForeColor = Primary;
        if (c is TextBox t) { t.BorderStyle = BorderStyle.FixedSingle; t.BackColor = InputFill; }
        else if (c is ComboBox cb) { cb.FlatStyle = FlatStyle.Flat; cb.BackColor = InputFill; }
    }

    // ---- Grid ----
    public static void StyleGrid(DataGridView g)
    {
        g.BorderStyle = BorderStyle.None;
        g.BackgroundColor = Color.White;
        g.EnableHeadersVisualStyles = false;
        g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        g.ColumnHeadersHeight = 42;
        g.ColumnHeadersDefaultCellStyle.BackColor = H("#EEF1FA");
        g.ColumnHeadersDefaultCellStyle.ForeColor = TextMuted;
        g.ColumnHeadersDefaultCellStyle.Font = Bold(9f);
        g.ColumnHeadersDefaultCellStyle.SelectionBackColor = H("#EEF1FA");
        g.ColumnHeadersDefaultCellStyle.SelectionForeColor = TextMuted;
        g.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
        g.DefaultCellStyle.Font = Regular(10f);
        g.DefaultCellStyle.ForeColor = Primary;
        g.DefaultCellStyle.BackColor = Color.White;
        g.DefaultCellStyle.SelectionBackColor = Tint;
        g.DefaultCellStyle.SelectionForeColor = Primary;
        g.DefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
        g.GridColor = H("#EFF3FA");
        g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        g.RowTemplate.Height = 46;
        g.ReadOnly = true;
        g.AllowUserToAddRows = false;
        g.AllowUserToDeleteRows = false;
        g.AllowUserToResizeRows = false;
        g.RowHeadersVisible = false;
        g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        g.MultiSelect = false;
        g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        // Subtle row hover highlight for better table readability
        int hoveredRow = -1;
        g.CellMouseEnter += (s, e) =>
        {
            if (e.RowIndex < 0 || e.RowIndex == hoveredRow || e.RowIndex >= g.Rows.Count) return;
            if (hoveredRow >= 0 && hoveredRow < g.Rows.Count)
                g.Rows[hoveredRow].DefaultCellStyle.BackColor = Color.White;
            hoveredRow = e.RowIndex;
            g.Rows[hoveredRow].DefaultCellStyle.BackColor = H("#F8FAFC");
        };
        g.MouseLeave += (s, e) =>
        {
            if (hoveredRow >= 0 && hoveredRow < g.Rows.Count)
                g.Rows[hoveredRow].DefaultCellStyle.BackColor = Color.White;
            hoveredRow = -1;
        };
    }

    public static Color Lerp(Color from, Color to, float t)
    {
        t = Math.Clamp(t, 0f, 1f);
        return Color.FromArgb(
            (int)(from.A + (to.A - from.A) * t),
            (int)(from.R + (to.R - from.R) * t),
            (int)(from.G + (to.G - from.G) * t),
            (int)(from.B + (to.B - from.B) * t));
    }

    public static void AddColumn(DataGridView g, string name, string header, float weight = 100f, bool right = false)
    {
        int i = g.Columns.Add(name, header);
        g.Columns[i].FillWeight = weight;
        if (right)
        {
            g.Columns[i].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            g.Columns[i].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
        }
    }

    public static void AddIconColumn(DataGridView g, string name)
    {
        var col = new DataGridViewImageColumn
        {
            Name = name,
            HeaderText = "",
            ImageLayout = DataGridViewImageCellLayout.Normal,
            AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
            Width = 58,
            MinimumWidth = 58,
            Resizable = DataGridViewTriState.False
        };
        col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        col.DefaultCellStyle.Padding = new Padding(0);
        g.Columns.Add(col);
    }

    public static GraphicsPath RoundedRect(Rectangle r, int radius)
    {
        int d = Math.Max(1, Math.Min(radius * 2, Math.Min(r.Width, r.Height)));
        var p = new GraphicsPath();
        p.AddArc(r.X, r.Y, d, d, 180, 90);
        p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        p.CloseFigure();
        return p;
    }
}
