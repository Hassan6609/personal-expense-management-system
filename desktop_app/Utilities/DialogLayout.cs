// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Utilities;

/// <summary>
/// Makes a fixed-size dialog fit on small screens (for example a laptop at 150 % scaling):
/// the header stays at the top, the buttons stay at the bottom and are ALWAYS visible,
/// and the fields in the middle scroll if the window is not tall enough.
/// </summary>
public static class DialogLayout
{
    public static void MakeScrollable(Form form, Control header, params Control[] footerControls)
    {
        int headerHeight = header.Height;
        var footerSet = new HashSet<Control>(footerControls);

        var moving = new List<Control>();
        foreach (Control c in form.Controls)
            if (c != header && !footerSet.Contains(c)) moving.Add(c);

        var body = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Color.White };
        body.AutoScrollMargin = new Size(0, 16);

        var footer = new Panel { Dock = DockStyle.Bottom, BackColor = Color.White };
        int footerTop = 0, footerBottom = 0;
        if (footerControls.Length > 0)
        {
            footerTop = int.MaxValue;
            foreach (Control c in footerControls)
            {
                footerTop = Math.Min(footerTop, c.Top);
                footerBottom = Math.Max(footerBottom, c.Bottom);
            }
            footer.Height = (footerBottom - footerTop) + 26;
            footer.Paint += (s, e) =>
            {
                using var pen = new Pen(Theme.Border);
                e.Graphics.DrawLine(pen, 0, 0, footer.Width, 0);
            };
        }

        foreach (Control c in moving)
        {
            c.Location = new Point(c.Left, c.Top - headerHeight);
            body.Controls.Add(c);
        }
        foreach (Control c in footerControls)
        {
            c.Location = new Point(c.Left, c.Top - footerTop + 13);
            footer.Controls.Add(c);
        }

        form.Controls.Remove(header);
        header.Dock = DockStyle.Top;

        // Docking order: the control added LAST is docked first -> Fill, then Bottom, then Top.
        form.Controls.Add(body);
        if (footerControls.Length > 0) form.Controls.Add(footer);
        form.Controls.Add(header);

        form.Load += (s, e) =>
        {
            int contentBottom = 0;
            foreach (Control c in body.Controls) contentBottom = Math.Max(contentBottom, c.Bottom);
            int needed = headerHeight + contentBottom + 16 + (footerControls.Length > 0 ? footer.Height : 0);
            FitToScreen(form, needed);
        };
    }

    /// <summary>For dialogs that keep their own layout: only make sure they never grow taller than the screen.</summary>
    public static void ClampToScreen(Form form)
    {
        form.AutoScroll = true;
        form.Load += (s, e) => FitToScreen(form, form.ClientSize.Height);
    }

    private static void FitToScreen(Form form, int neededClientHeight)
    {
        var area = Screen.FromControl(form).WorkingArea;
        int chrome = form.Height - form.ClientSize.Height;
        int maxClient = area.Height - chrome - 16;
        int target = Math.Min(neededClientHeight, maxClient);
        if (target == form.ClientSize.Height) return;

        form.ClientSize = new Size(form.ClientSize.Width, target);
        Rectangle around = form.Owner != null ? form.Owner.Bounds : area;
        int x = around.Left + (around.Width - form.Width) / 2;
        int y = around.Top + (around.Height - form.Height) / 2;
        x = Math.Max(area.Left, Math.Min(x, area.Right - form.Width));
        y = Math.Max(area.Top, Math.Min(y, area.Bottom - form.Height));
        form.Location = new Point(x, y);
    }
}
