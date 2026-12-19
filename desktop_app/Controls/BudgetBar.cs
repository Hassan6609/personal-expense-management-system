// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Controls;

/// <summary>Horizontal progress bar showing how much of the monthly budget is used.</summary>
public class BudgetBar : Control
{
    private decimal _percent;
    private float _displayPercent;
    private BudgetLevel _level = BudgetLevel.None;
    private readonly System.Windows.Forms.Timer _anim = new() { Interval = 16 };

    public BudgetBar()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        BackColor = Color.White;
        Height = 16;
        _anim.Tick += (s, e) =>
        {
            float target = (float)Math.Clamp(_percent, 0m, 100m);
            float diff = target - _displayPercent;
            if (Math.Abs(diff) < 0.4f) { _displayPercent = target; _anim.Stop(); }
            else _displayPercent += diff * 0.22f;
            Invalidate();
        };
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _anim.Dispose();
        base.Dispose(disposing);
    }

    public void SetValue(decimal percent, BudgetLevel level)
    {
        _percent = percent;
        _level = level;
        if (level == BudgetLevel.None || percent <= 0) { _displayPercent = 0f; _anim.Stop(); Invalidate(); }
        else _anim.Start();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        var track = new Rectangle(0, 0, Width - 1, Height - 1);
        using (var p = Theme.RoundedRect(track, Height / 2))
        using (var b = new SolidBrush(ColorTranslator.FromHtml("#E6ECF3")))
            g.FillPath(b, p);

        int w = (int)(track.Width * Math.Clamp(_displayPercent, 0f, 100f) / 100f);
        if (w > 0 && _level != BudgetLevel.None)
        {
            var fill = new Rectangle(0, 0, Math.Max(w, Height), Height - 1);
            using var p = Theme.RoundedRect(fill, Height / 2);
            Color baseCol = BudgetHelper.ColorFor(_level);
            using var b = new LinearGradientBrush(fill, baseCol, ControlPaint.Light(baseCol, 0.18f), 0f);
            g.FillPath(b, p);
        }
    }
}
