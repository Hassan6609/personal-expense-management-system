// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Controls;

/// <summary>Card with a coloured icon tile, a title, a big value and a small note.</summary>
public class StatCard : CardPanel
{
    private readonly IconTile tile = new();
    private readonly Label lblTitle;
    private readonly Label lblValue;
    private readonly Label lblNote;

    public StatCard(string title, string icon, string iconColor, Color accent, bool big = false, string note = "")
    {
        Dock = DockStyle.Fill;
        Margin = new Padding(8);
        Hoverable = true;

        tile.IconName = icon;
        tile.IconColor = iconColor;
        tile.TileColor = Color.FromArgb(32, accent.R, accent.G, accent.B);
        tile.Size = new Size(44, 44);
        tile.Location = new Point(18, 18);

        lblTitle = Theme.MakeLabel(title, 9.5f, false, Theme.TextMuted);
        lblTitle.AutoSize = false;
        lblTitle.AutoEllipsis = true;
        lblTitle.Size = new Size(150, 22);

        lblValue = Theme.MakeLabel("-", big ? 21 : 16.5f, true, accent);
        lblValue.AutoSize = false;
        lblValue.AutoEllipsis = true;
        lblValue.Size = new Size(180, big ? 36 : 30);

        lblNote = Theme.MakeLabel(note, 8.8f, false, Theme.TextMuted);
        lblNote.AutoSize = false;
        lblNote.AutoEllipsis = true;
        lblNote.Size = new Size(180, 20);

        if (big)
        {
            lblTitle.Location = new Point(72, 29);
            lblValue.Location = new Point(18, 78);
            lblNote.Location = new Point(20, 124);
        }
        else
        {
            lblTitle.Location = new Point(72, 16);
            lblValue.Location = new Point(70, 38);
            lblNote.Location = new Point(72, 72);
        }
        Controls.AddRange(new Control[] { tile, lblTitle, lblValue, lblNote });
        Resize += (s, e) =>
        {
            int right = DisplayRectangle.Width - 14;
            lblTitle.Width = Math.Max(40, right - lblTitle.Left);
            lblValue.Width = Math.Max(40, right - lblValue.Left);
            lblNote.Width = Math.Max(40, right - lblNote.Left);
        };
    }

    public string Value { get => lblValue.Text; set => lblValue.Text = value; }
    public Color ValueColor { set => lblValue.ForeColor = value; }
    public string Note { set => lblNote.Text = value; }

    public void SetIcon(string icon, string iconColor)
    {
        tile.IconName = icon;
        tile.IconColor = iconColor;
        tile.Invalidate();
    }
}
