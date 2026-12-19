// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Controls;

/// <summary>Round gradient avatar showing the user's initials.</summary>
public class AvatarBadge : Control
{
    private string _initials = "U";
    public string Initials { get => _initials; set { _initials = value; Invalidate(); } }

    private Image _photo;
    /// <summary>Optional profile picture. When set it replaces the initials. The badge owns (and disposes) it.</summary>
    public Image Photo
    {
        get => _photo;
        set
        {
            if (_photo != null && !ReferenceEquals(_photo, value)) _photo.Dispose();
            _photo = value;
            Invalidate();
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && _photo != null) { _photo.Dispose(); _photo = null; }
        base.Dispose(disposing);
    }

    public AvatarBadge()
    {
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint |
                 ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        BackColor = Color.Transparent;
        Size = new Size(40, 40);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (Width < 4 || Height < 4) return;
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        if (_photo != null)
        {
            using (var clip = new GraphicsPath())
            {
                clip.AddEllipse(0, 0, Width - 1, Height - 1);
                g.SetClip(clip);
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.DrawImage(_photo, 0, 0, Width, Height);
                g.ResetClip();
            }
            using var ring = new Pen(Color.FromArgb(150, 255, 255, 255), 2f);
            g.DrawEllipse(ring, 1, 1, Width - 3, Height - 3);
            return;
        }
        using (var br = new LinearGradientBrush(new Rectangle(0, 0, Width, Height), Theme.Accent, Theme.AccentLight, 45f))
            g.FillEllipse(br, 0, 0, Width - 1, Height - 1);
        using var f = new Font(Theme.FontSemibold, Height * 0.36f, FontStyle.Regular, GraphicsUnit.Pixel);
        var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        g.DrawString(_initials, f, Brushes.White, new RectangleF(0, 0, Width, Height), sf);
    }
}
