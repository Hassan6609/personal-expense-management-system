// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Forms;

/// <summary>Dialog used for both adding and editing an income / expense.</summary>
public class AddTransactionForm : Form
{
    private readonly TransactionRecord editing;
    private readonly TypeToggle toggle = new();
    private readonly ModernTextBox txtAmount = new() { IconName = "coin", PlaceholderText = "e.g. 500" };
    private readonly ModernSelect cmbCategory = new();
    private readonly ModernDatePicker dtpDate = new();
    private readonly ModernSelect cmbPayment = new();
    private readonly ModernTextBox txtNote = new() { IconName = "edit", PlaceholderText = "e.g. Lunch with friends", MaxLength = 255 };
    private readonly Label lblError = new() { AutoSize = false };

    public AddTransactionForm(TransactionRecord existing = null, string presetType = "Expense")
    {
        editing = existing;
        Text = existing == null ? "Add Transaction" : "Edit Transaction";
        ClientSize = new Size(480, 680);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        BackColor = Color.White;
        Font = Theme.Regular(10f);
        Icon = Icons.AppIcon();

        BuildUi();

        cmbPayment.Items.AddRange(new object[] { "Cash", "Debit Card", "Credit Card", "Bank Transfer", "Mobile Wallet", "Other" });
        cmbPayment.SelectedIndex = 0;
        dtpDate.Value = DateTime.Today;

        toggle.Selected = existing?.Type ?? presetType;
        LoadCategories();

        if (existing != null)
        {
            txtAmount.Text = existing.Amount.ToString("0.##", CultureInfo.CurrentCulture);
            dtpDate.Value = existing.Date;
            int pi = cmbPayment.Items.IndexOf(existing.PaymentMethod);
            if (pi >= 0) cmbPayment.SelectedIndex = pi;
            txtNote.Text = existing.Note;
            foreach (Category c in cmbCategory.Items)
                if (c.CategoryId == existing.CategoryId) { cmbCategory.SelectedItem = c; break; }
        }

        toggle.SelectedChanged += (s, e) => LoadCategories();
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
            IconName = editing == null ? "add" : "edit",
            IconColor = "white",
            TileColor = Color.FromArgb(48, 255, 255, 255),
            Size = new Size(48, 48),
            Location = new Point(40, 26)
        };
        var title = Theme.MakeLabel(editing == null ? "Add transaction" : "Edit transaction", 16, true, Color.White);
        title.Location = new Point(102, 26);
        var sub = Theme.MakeLabel("Record money coming in or going out.", 9.5f, false, Theme.LightText);
        sub.Location = new Point(104, 58);
        header.Controls.AddRange(new Control[] { tile, title, sub });

        toggle.Location = new Point(50, 120);
        toggle.Size = new Size(380, 48);

        int y = 188;
        var lAmount = Theme.MakeLabel("Amount", 9.5f, true, Theme.Primary);
        lAmount.Location = new Point(50, y);
        txtAmount.Location = new Point(50, y + 24); txtAmount.Size = new Size(380, 46);

        y += 82;
        Field("Category", cmbCategory, y);
        y += 78;
        Field("Date", dtpDate, y);
        y += 78;
        Field("Payment method", cmbPayment, y);
        y += 78;

        var lNote = Theme.MakeLabel("Note (optional)", 9.5f, true, Theme.Primary);
        lNote.Location = new Point(50, y);
        txtNote.Location = new Point(50, y + 26);
        txtNote.Size = new Size(380, 46);
        y += 84;

        lblError.Location = new Point(50, y);
        lblError.Size = new Size(380, 34);
        lblError.ForeColor = Theme.Danger;
        lblError.Font = Theme.Regular(9.5f);

        var btnSave = Theme.MakeButton("Save", Theme.Primary, "save", 186, 48);
        btnSave.Location = new Point(50, y + 38);
        btnSave.Click += (s, e) => Save();
        var btnCancel = Theme.MakeButton("Cancel", Theme.TextMuted, "close", 186, 48);
        btnCancel.Location = new Point(244, y + 38);
        btnCancel.Click += (s, e) => DialogResult = DialogResult.Cancel;

        Controls.AddRange(new Control[] { header, toggle, lAmount, txtAmount, lNote, txtNote, lblError, btnSave, btnCancel });
        CancelButton = btnCancel;
        DialogLayout.MakeScrollable(this, header, lblError, btnSave, btnCancel);   // buttons always visible
    }

    private void Field(string caption, Control input, int y)
    {
        var l = Theme.MakeLabel(caption, 9.5f, true, Theme.Primary);
        l.Location = new Point(50, y);
        Theme.StyleInput(input);
        input.Size = new Size(380, 46);
        input.Location = new Point(50, y + 26);
        Controls.Add(l);
        Controls.Add(input);
    }

    private string CurrentType => toggle.Selected;

    private void LoadCategories()
    {
        cmbCategory.Items.Clear();
        try
        {
            foreach (var c in CategoryRepository.GetAll(SessionManager.UserId, CurrentType))
                cmbCategory.Items.Add(c);
            if (cmbCategory.Items.Count > 0) cmbCategory.SelectedIndex = 0;
        }
        catch (Exception ex) { MessageHelper.DbError(ex); }
    }

    private void Save()
    {
        lblError.Text = "";
        if (!ValidationHelper.TryParseAmount(txtAmount.Text, out decimal amount))
        { lblError.Text = "Enter a valid amount greater than zero."; txtAmount.Focus(); return; }
        if (cmbCategory.SelectedItem is not Category cat)
        { lblError.Text = "Please select a category."; return; }

        var rec = new TransactionRecord
        {
            Id = editing?.Id ?? 0,
            UserId = SessionManager.UserId,
            CategoryId = cat.CategoryId,
            Type = CurrentType,
            Amount = amount,
            Date = dtpDate.Value.Date,
            PaymentMethod = cmbPayment.Text,
            Note = txtNote.Text.Trim()
        };

        try
        {
            bool ok = editing == null ? TransactionRepository.Insert(rec) : TransactionRepository.Update(rec);
            if (!ok) { lblError.Text = "Could not save: the category does not match this transaction type."; return; }
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex) { MessageHelper.DbError(ex); }
    }
}
