// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Controls;

/// <summary>Doughnut chart with a legend (drawn with GDI+, no extra packages needed).</summary>
public class DoughnutChart : Control
{
    public static readonly Color[] Palette =
        new[] { "#6366F1", "#F59E0B", "#F43F5E", "#06B6D4", "#8B5CF6", "#EC4899", "#10B981", "#94A3B8" }
        .Select(ColorTranslator.FromHtml).ToArray();

    private List<KeyValuePair<string, decimal>> _data = new();
    private string _centerText = "";
    public string EmptyText { get; set; } = "No expenses recorded this month";

    public DoughnutChart()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Color.White;
    }

    public void SetData(IList<KeyValuePair<string, decimal>> data, string centerText)
    {
        _data = data.Where(d => d.Value > 0).ToList();
        if (_data.Count > Palette.Length)
        {
            decimal rest = _data.Skip(Palette.Length - 1).Sum(d => d.Value);
            _data = _data.Take(Palette.Length - 1).ToList();
            _data.Add(new KeyValuePair<string, decimal>("Others", rest));
        }
        _centerText = centerText ?? "";
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        decimal total = _data.Sum(d => d.Value);
        if (total <= 0)
        {
            using var f = Theme.Regular(10.5f);
            using var br = new SolidBrush(Theme.TextMuted);
            var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString(EmptyText, f, br, ClientRectangle, sf);
            return;
        }

        int size = Math.Min(Height - 16, Math.Max(80, Width / 2 - 10));
        if (size < 60) return;
        var rect = new Rectangle(8, (Height - size) / 2, size, size);

        float start = -90f;
        for (int i = 0; i < _data.Count; i++)
        {
            float sweep = (float)(_data[i].Value / total * 360m);
            using var br = new SolidBrush(Palette[i % Palette.Length]);
            g.FillPie(br, rect, start, sweep);
            start += sweep;
        }
        // thin white separators
        start = -90f;
        using (var sep = new Pen(Color.White, 2f))
        {
            foreach (var d in _data)
            {
                double a = start * Math.PI / 180.0;
                var c = new PointF(rect.X + size / 2f, rect.Y + size / 2f);
                g.DrawLine(sep, c, new PointF(c.X + (float)Math.Cos(a) * size / 2f, c.Y + (float)Math.Sin(a) * size / 2f));
                start += (float)(d.Value / total * 360m);
            }
        }

        int hs = (int)(size * 0.60);
        var hole = new Rectangle(rect.X + (size - hs) / 2, rect.Y + (size - hs) / 2, hs, hs);
        g.FillEllipse(Brushes.White, hole);

        // centre text (shrinks to fit)
        float fs = 11f;
        Font cf = Theme.Bold(fs);
        while (fs > 7f && g.MeasureString(_centerText, cf).Width > hs - 8) { cf.Dispose(); fs -= 0.5f; cf = Theme.Bold(fs); }
        using (cf)
        using (var small = Theme.Regular(8.5f))
        using (var dark = new SolidBrush(Theme.Primary))
        using (var muted = new SolidBrush(Theme.TextMuted))
        {
            var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString("Total", small, muted, new RectangleF(hole.X, hole.Y + hs / 2f - 20, hs, 18), sf);
            g.DrawString(_centerText, cf, dark, new RectangleF(hole.X, hole.Y + hs / 2f - 2, hs, 22), sf);
        }

        // legend
        int x0 = rect.Right + 28;
        int avail = Width - x0 - 8;
        if (avail < 90) return;
        int rowH = 26;
        int y = Math.Max(4, (Height - _data.Count * rowH) / 2);
        using var lf = Theme.Regular(9.5f);
        using var lb = new SolidBrush(Theme.Primary);
        var left = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap, LineAlignment = StringAlignment.Center };
        var right = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };
        for (int i = 0; i < _data.Count; i++)
        {
            using var sw = new SolidBrush(Palette[i % Palette.Length]);
            g.FillRectangle(sw, x0, y + 8, 10, 10);
            g.DrawString(_data[i].Key, lf, lb, new RectangleF(x0 + 18, y, avail - 70, rowH), left);
            decimal pct = _data[i].Value / total * 100m;
            g.DrawString($"{pct:0.#}%", lf, lb, new RectangleF(x0 + avail - 50, y, 50, rowH), right);
            y += rowH;
        }
    }
}
