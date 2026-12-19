// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Forms;

/// <summary>Tiny "type a value" dialog (used to rename a category).</summary>
public class InputDialog : Form
{
    private readonly ModernTextBox txt = new() { IconName = "edit", MaxLength = 60 };

    private InputDialog(string title, string prompt, string initial)
    {
        Text = title;
        ClientSize = new Size(440, 230);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        BackColor = Color.White;
        Font = Theme.Regular(10f);
        Icon = Icons.AppIcon();

        var h = Theme.MakeLabel(title, 14, true);
        h.Location = new Point(30, 22);
        var l = Theme.MakeLabel(prompt, 9.5f, true, Theme.TextMuted);
        l.Location = new Point(32, 62);
        txt.Location = new Point(30, 86); txt.Size = new Size(380, 48);
        txt.Text = initial;

        var ok = Theme.MakeButton("OK", Theme.Primary, "save", 182, 44);
        ok.Location = new Point(30, 154);
        ok.DialogResult = DialogResult.OK;
        var cancel = Theme.MakeButton("Cancel", Theme.TextMuted, null, 182, 44);
        cancel.Location = new Point(228, 154);
        cancel.DialogResult = DialogResult.Cancel;

        Controls.AddRange(new Control[] { h, l, txt, ok, cancel });
        AcceptButton = ok;
        CancelButton = cancel;
    }

    /// <summary>Returns the trimmed text, or null if the user cancelled.</summary>
    public static string Show(IWin32Window owner, string title, string prompt, string initial = "")
    {
        using var dlg = new InputDialog(title, prompt, initial);
        return dlg.ShowDialog(owner) == DialogResult.OK ? dlg.txt.Text.Trim() : null;
    }
}
