// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Forms;

/// <summary>Dialog to record money borrowed from a friend or lent to a friend.</summary>
public class AddLoanForm : Form
{
    private readonly ModernSelect cmbType = new();
    private readonly ModernTextBox txtPerson = new() { IconName = "user", PlaceholderText = "e.g. Ali", MaxLength = 60 };
    private readonly ModernTextBox txtAmount = new() { IconName = "coin", PlaceholderText = "e.g. 5000" };
    private readonly ModernDatePicker dtpDate = new();
    private readonly CheckBox chkDue = new() { Text = "Set a return date", AutoSize = true };
    private readonly ModernDatePicker dtpDue = new();
    private readonly ModernTextBox txtNote = new() { IconName = "edit", PlaceholderText = "e.g. For fees", MaxLength = 200 };
    private readonly Label lblWho = Theme.MakeLabel("Borrowed from (friend's name)", 9.5f, true, Theme.Primary);
    private readonly Label lblError = new() { AutoSize = false };

    public AddLoanForm()
    {
        Text = "Add Loan";
        ClientSize = new Size(480, 730);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        BackColor = Color.White;
        Font = Theme.Regular(10f);
        Icon = Icons.AppIcon();
        BuildUi();
    }

    private void BuildUi()
    {
        var header = new GradientPanel
        {
            Location = new Point(0, 0),
            Size = new Size(480, 100),
            ColorStart = Theme.Primary,
            ColorEnd = Theme.BrandEnd,
            Angle = 20f,
            Decorations = true
        };
        var tile = new IconTile
        {
            IconName = "loan",
            IconColor = "white",
            TileColor = Color.FromArgb(48, 255, 255, 255),
            Size = new Size(48, 48),
            Location = new Point(40, 26)
        };
        var title = Theme.MakeLabel("Add loan", 16, true, Color.White);
        title.Location = new Point(102, 26);
        var sub = Theme.MakeLabel("Money borrowed from or lent to a friend.", 9.5f, false, Theme.LightText);
        sub.Location = new Point(104, 58);
        header.Controls.AddRange(new Control[] { tile, title, sub });

        AddField("Type", cmbType, 118);
        cmbType.Items.AddRange(new object[] { "I borrowed from a friend", "I lent to a friend" });
        cmbType.SelectedIndex = 0;
        cmbType.SelectedIndexChanged += (s, e) =>
            lblWho.Text = cmbType.SelectedIndex == 1 ? "Lent to (friend's name)" : "Borrowed from (friend's name)";

        lblWho.Location = new Point(50, 204);
        txtPerson.Location = new Point(50, 228); txtPerson.Size = new Size(380, 46);
        Controls.Add(lblWho);
        Controls.Add(txtPerson);

        AddField("Amount (" + SessionManager.CurrentUser.CurrencyLabel + ")", txtAmount, 290);
        AddField("Date", dtpDate, 376);

        chkDue.Location = new Point(50, 462);
        chkDue.Font = Theme.Regular(10f);
        chkDue.ForeColor = Theme.Primary;
        dtpDue.Location = new Point(50, 490); dtpDue.Size = new Size(380, 46);
        dtpDue.Value = DateTime.Today.AddDays(30);
        dtpDue.Visible = false;
        chkDue.CheckedChanged += (s, e) => dtpDue.Visible = chkDue.Checked;
        Controls.Add(chkDue);
        Controls.Add(dtpDue);

        AddField("Note (optional)", txtNote, 548);

        lblError.Location = new Point(50, 626);
        lblError.Size = new Size(380, 30);
        lblError.ForeColor = Theme.Danger;
        lblError.Font = Theme.Regular(9.5f);

        var btnSave = Theme.MakeButton("Save Loan", Theme.Primary, "save", 186, 48);
        btnSave.Location = new Point(50, 666);
        btnSave.Click += (s, e) => Save();
        var btnCancel = Theme.MakeButton("Cancel", Theme.TextMuted, "close", 186, 48);
        btnCancel.Location = new Point(244, 666);
        btnCancel.Click += (s, e) => DialogResult = DialogResult.Cancel;

        Controls.AddRange(new Control[] { header, lblError, btnSave, btnCancel });
        CancelButton = btnCancel;
        DialogLayout.MakeScrollable(this, header, lblError, btnSave, btnCancel);   // buttons always visible
    }

    private void AddField(string caption, Control input, int y)
    {
        var l = Theme.MakeLabel(caption, 9.5f, true, Theme.Primary);
        l.Location = new Point(50, y);
        input.Location = new Point(50, y + 24);
        input.Size = new Size(380, 46);
        Controls.Add(l);
        Controls.Add(input);
    }

    private void Save()
    {
        lblError.Text = "";
        string person = txtPerson.Text.Trim();
        if (person.Length == 0) { lblError.Text = "Please enter your friend's name."; txtPerson.Focus(); return; }
        if (!ValidationHelper.TryParseAmount(txtAmount.Text, out decimal amount))
        { lblError.Text = "Enter a valid amount greater than zero."; txtAmount.Focus(); return; }

        DateTime date = dtpDate.Value.Date;
        DateTime? due = chkDue.Checked ? dtpDue.Value.Date : (DateTime?)null;
        if (due.HasValue && due.Value < date) { lblError.Text = "The return date cannot be before the loan date."; return; }

        try
        {
            string type = cmbType.SelectedIndex == 1 ? "Lent" : "Borrowed";
            LoanRepository.Add(SessionManager.UserId, person, type, amount, date, due, txtNote.Text.Trim());
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex) { MessageHelper.DbError(ex); }
    }
}
