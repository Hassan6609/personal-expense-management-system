// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Forms;

/// <summary>Shows one loan with its payments and lets the user record a repayment (or a payment received).</summary>
public class LoanPaymentForm : Form
{
    private readonly int loanId;
    private Loan loan;
    private bool changed;

    private readonly Label lblTitle = Theme.MakeLabel("", 16, true, Color.White);
    private readonly Label lblSub = Theme.MakeLabel("", 9.5f, false, Theme.LightText);
    private readonly Label lblTotal = Theme.MakeLabel("-", 13, true, Theme.Primary);
    private readonly Label lblPaid = Theme.MakeLabel("-", 13, true, Theme.Success);
    private readonly Label lblLeft = Theme.MakeLabel("-", 13, true, Theme.Danger);
    private readonly Label lblPaidCaption = Theme.MakeLabel("Paid", 9, false, Theme.TextMuted);
    private readonly Label lblAmountCaption = Theme.MakeLabel("Amount", 9.5f, true, Theme.Primary);
    private readonly DataGridView grid = new();
    private readonly Panel addPanel = new() { BackColor = Color.White };
    private readonly Panel settledPanel = new() { BackColor = Color.White };
    private readonly ModernTextBox txtAmount = new() { IconName = "coin", PlaceholderText = "Amount" };
    private readonly ModernDatePicker dtpDate = new();
    private readonly ModernTextBox txtNote = new() { IconName = "edit", PlaceholderText = "Note (optional)", MaxLength = 200 };
    private readonly Label lblError = new() { AutoSize = false };

    public LoanPaymentForm(int loanId)
    {
        this.loanId = loanId;
        Text = "Loan";
        ClientSize = new Size(540, 760);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        BackColor = Color.White;
        Font = Theme.Regular(10f);
        Icon = Icons.AppIcon();
        BuildUi();
        Load += (s, e) => { LoadData(); if (loan == null) Close(); };
    }

    private void BuildUi()
    {
        var header = new GradientPanel
        {
            Location = new Point(0, 0),
            Size = new Size(540, 96),
            ColorStart = Theme.Primary,
            ColorEnd = Theme.BrandEnd,
            Angle = 20f,
            Decorations = true
        };
        lblTitle.Location = new Point(30, 20);
        lblSub.Location = new Point(32, 56);
        header.Controls.AddRange(new Control[] { lblTitle, lblSub });

        AddSummary("Total", lblTotal, 30);
        lblPaidCaption.Location = new Point(200, 112); lblPaid.Location = new Point(200, 132);
        AddSummary("Left", lblLeft, 370);
        Controls.Add(lblPaidCaption); Controls.Add(lblPaid);

        var gTitle = Theme.MakeLabel("Payments", 11, true, Theme.Primary);
        gTitle.Location = new Point(30, 178);
        Theme.StyleGrid(grid);
        grid.RowTemplate.Height = 38;
        grid.ColumnHeadersHeight = 34;
        Theme.AddColumn(grid, "date", "Date", 80);
        Theme.AddColumn(grid, "amount", "Amount", 80, true);
        Theme.AddColumn(grid, "note", "Note", 120);
        grid.Location = new Point(30, 204);
        grid.Size = new Size(480, 150);

        // --- add a payment ---
        addPanel.Location = new Point(0, 366);
        addPanel.Size = new Size(540, 300);
        lblAmountCaption.Location = new Point(30, 0);
        txtAmount.Location = new Point(30, 24); txtAmount.Size = new Size(480, 46);
        var lDate = Theme.MakeLabel("Date", 9.5f, true, Theme.Primary);
        lDate.Location = new Point(30, 82);
        dtpDate.Location = new Point(30, 106); dtpDate.Size = new Size(480, 46);
        var lNote = Theme.MakeLabel("Note (optional)", 9.5f, true, Theme.Primary);
        lNote.Location = new Point(30, 164);
        txtNote.Location = new Point(30, 188); txtNote.Size = new Size(480, 46);
        lblError.Location = new Point(30, 238); lblError.Size = new Size(480, 22);
        lblError.ForeColor = Theme.Danger; lblError.Font = Theme.Regular(9.5f);
        var btnRecord = Theme.MakeButton("Record Payment", Theme.Primary, "check_circle", 480, 46);
        btnRecord.Location = new Point(30, 254);
        btnRecord.Click += (s, e) => Record();
        addPanel.Controls.AddRange(new Control[] { lblAmountCaption, txtAmount, lDate, dtpDate, lNote, txtNote, lblError, btnRecord });

        // --- shown instead when the loan is fully settled ---
        settledPanel.Location = new Point(0, 380);
        settledPanel.Size = new Size(540, 90);
        var okIcon = new PictureBox { Image = Icons.Get("check_circle", "green", 36), SizeMode = PictureBoxSizeMode.CenterImage, Size = new Size(44, 44), Location = new Point(30, 8) };
        var okText = Theme.MakeLabel("This loan is fully settled.", 12, true, Theme.Success);
        okText.Location = new Point(84, 18);
        settledPanel.Controls.AddRange(new Control[] { okIcon, okText });

        var btnDeletePay = Theme.MakeButton("Delete selected payment", Theme.Danger, "delete", 250, 44);
        btnDeletePay.Location = new Point(30, 700);
        btnDeletePay.Click += (s, e) => DeleteSelectedPayment();
        var btnClose = Theme.MakeButton("Close", Theme.TextMuted, "close", 220, 44);
        btnClose.Location = new Point(290, 700);
        btnClose.Click += (s, e) => DialogResult = changed ? DialogResult.OK : DialogResult.Cancel;

        Controls.AddRange(new Control[] { header, gTitle, grid, addPanel, settledPanel, btnDeletePay, btnClose });
        CancelButton = btnClose;
        DialogLayout.ClampToScreen(this);
    }

    private void AddSummary(string caption, Label value, int x)
    {
        var c = Theme.MakeLabel(caption, 9, false, Theme.TextMuted);
        c.Location = new Point(x, 112);
        value.Location = new Point(x, 132);
        Controls.Add(c);
        Controls.Add(value);
    }

    private void LoadData()
    {
        loan = LoanRepository.Get(loanId, SessionManager.UserId);
        if (loan == null) return;
        bool borrowed = loan.Type == "Borrowed";

        lblTitle.Text = loan.Person;
        lblSub.Text = (borrowed ? "You borrowed " : "You lent ") + SessionManager.Money(loan.Amount) + " on " +
                      loan.Date.ToString("dd MMM yyyy", CultureInfo.CurrentCulture) +
                      (loan.DueDate.HasValue ? "   |   return by " + loan.DueDate.Value.ToString("dd MMM yyyy", CultureInfo.CurrentCulture) : "");
        lblTotal.Text = SessionManager.Money(loan.Amount);
        lblPaidCaption.Text = borrowed ? "Repaid" : "Received";
        lblPaid.Text = SessionManager.Money(loan.Paid);
        lblLeft.Text = SessionManager.Money(loan.Outstanding);
        lblLeft.ForeColor = loan.IsSettled ? Theme.TextMuted : (borrowed ? Theme.Danger : Theme.Success);
        lblAmountCaption.Text = borrowed ? "Amount you repay (" + SessionManager.CurrentUser.CurrencyLabel + ")"
                                         : "Amount you receive (" + SessionManager.CurrentUser.CurrencyLabel + ")";

        grid.Rows.Clear();
        foreach (var p in LoanRepository.GetPayments(loanId, SessionManager.UserId))
        {
            int i = grid.Rows.Add(p.Date.ToString("dd MMM yyyy", CultureInfo.CurrentCulture), SessionManager.Money(p.Amount), p.Note);
            grid.Rows[i].Tag = p;
        }
        grid.ClearSelection();

        addPanel.Visible = !loan.IsSettled;
        settledPanel.Visible = loan.IsSettled;
        txtAmount.Text = loan.Outstanding.ToString("0.##", CultureInfo.CurrentCulture);
        lblError.Text = "";
    }

    private void Record()
    {
        lblError.Text = "";
        if (loan == null) return;
        if (!ValidationHelper.TryParseAmount(txtAmount.Text, out decimal amount))
        { lblError.Text = "Enter a valid amount greater than zero."; return; }
        if (amount > loan.Outstanding)
        { lblError.Text = $"That is more than the {SessionManager.Money(loan.Outstanding)} still left."; return; }
        if (dtpDate.Value.Date < loan.Date.Date)
        { lblError.Text = "The payment date cannot be before the loan date."; return; }

        try
        {
            if (!LoanRepository.AddPayment(loanId, SessionManager.UserId, amount, dtpDate.Value.Date, txtNote.Text.Trim()))
            {
                LoadData();
                lblError.Text = "Could not save - the amount is more than what is left.";
                return;
            }
            changed = true;
            txtNote.Clear();
            LoadData();
        }
        catch (Exception ex) { MessageHelper.DbError(ex); }
    }

    private void DeleteSelectedPayment()
    {
        var p = grid.CurrentRow?.Tag as LoanPayment;
        if (p == null) { MessageHelper.Info("Select a payment in the list first."); return; }
        if (!MessageHelper.Confirm("Delete this payment? The loan balance will go back up.")) return;
        try
        {
            LoanRepository.DeletePayment(p.PaymentId, SessionManager.UserId);
            changed = true;
            LoadData();
        }
        catch (Exception ex) { MessageHelper.DbError(ex); }
    }
}
