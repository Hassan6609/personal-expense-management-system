// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Controls;

/// <summary>Simple column chart (last N months). The last bar is the selected month.</summary>
public class BarChart : Control
{
    private List<KeyValuePair<string, decimal>> _data = new();
    private int _hoverIdx = -1;
    private readonly ToolTip _tip = new();
    public string EmptyText { get; set; } = "No expenses recorded yet";

    public BarChart()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Color.White;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _tip.Dispose();
        base.Dispose(disposing);
    }

    public void SetData(IList<KeyValuePair<string, decimal>> data)
    {
        _data = data.ToList();
        _hoverIdx = -1;
        Invalidate();
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (_data.Count == 0) return;
        int side = 8;
        float slot = (Width - 2f * side) / _data.Count;
        int idx = (int)((e.X - side) / slot);
        if (idx < 0 || idx >= _data.Count) idx = -1;
        if (idx != _hoverIdx)
        {
            _hoverIdx = idx;
            Invalidate();
            _tip.SetToolTip(this, idx >= 0 ? $"{_data[idx].Key}: {SessionManager.Money(_data[idx].Value)}" : "");
        }
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        if (_hoverIdx != -1) { _hoverIdx = -1; _tip.SetToolTip(this, ""); Invalidate(); }
        base.OnMouseLeave(e);
    }

    private static string Compact(decimal v)
    {
        if (v >= 1_000_000m) return (v / 1_000_000m).ToString("0.#", CultureInfo.CurrentCulture) + "M";
        if (v >= 1_000m) return (v / 1_000m).ToString("0.#", CultureInfo.CurrentCulture) + "k";
        return v.ToString("0", CultureInfo.CurrentCulture);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

        decimal max = _data.Count == 0 ? 0 : _data.Max(d => d.Value);
        if (max <= 0)
        {
            using var f = Theme.Regular(10.5f);
            using var br = new SolidBrush(Theme.TextMuted);
            var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            g.DrawString(EmptyText, f, br, ClientRectangle, sf);
            return;
        }

        int top = 30, bottom = 28, side = 8;
        int plotH = Height - top - bottom;
        int baseY = top + plotH;
        if (plotH < 20) return;

        using (var grid = new Pen(Theme.Border))
        {
            for (int i = 0; i <= 3; i++)
            {
                int y = top + plotH * i / 3;
                g.DrawLine(grid, side, y, Width - side, y);
            }
        }

        int n = _data.Count;
        float slot = (Width - 2f * side) / n;
        float barW = Math.Min(56f, slot * 0.55f);
        using var lf = Theme.Regular(8.5f);
        using var lfb = Theme.Bold(8.5f);
        using var tb = new SolidBrush(Theme.TextMuted);
        using var vb = new SolidBrush(Theme.Primary);
        var center = new StringFormat { Alignment = StringAlignment.Center };
        Color light = ColorTranslator.FromHtml("#C7D2FE");
        Color lightHover = ColorTranslator.FromHtml("#A5B4FC");

        for (int i = 0; i < n; i++)
        {
            bool hovered = i == _hoverIdx;
            float h = (float)(_data[i].Value / max) * (plotH - 4);
            float x = side + slot * i + (slot - barW) / 2f;
            if (h > 1)
            {
                var barRect = new Rectangle((int)x, (int)(baseY - h), (int)barW, (int)h + 10);
                g.SetClip(new Rectangle(0, 0, Width, baseY));
                using var bp = Theme.RoundedRect(barRect, 7);
                if (i == n - 1)
                {
                    Color c1 = hovered ? ControlPaint.Light(Theme.Accent, 0.12f) : Theme.Accent;
                    Color c2 = hovered ? ControlPaint.Light(Theme.AccentLight, 0.12f) : Theme.AccentLight;
                    using var gb = new LinearGradientBrush(barRect, c1, c2, 90f);
                    g.FillPath(gb, bp);
                }
                else
                {
                    using var fb = new SolidBrush(hovered ? lightHover : light);
                    g.FillPath(fb, bp);
                }
                g.ResetClip();
            }
            if (_data[i].Value > 0)
                g.DrawString(Compact(_data[i].Value), hovered ? lfb : lf, vb, new RectangleF(x - 10, baseY - h - 18, barW + 20, 16), center);
            g.DrawString(_data[i].Key, hovered ? lfb : lf, hovered ? vb : tb, new RectangleF(side + slot * i, baseY + 6, slot, 18), center);
        }
    }
}
