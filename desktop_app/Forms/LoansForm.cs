// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Forms;

/// <summary>Loans page: money you borrowed from friends and money you lent to friends.</summary>
public class LoansForm : Form
{
    private readonly ModernSelect cmbFilter = new();
    private readonly DataGridView grid = new() { Dock = DockStyle.Fill };
    private readonly StatCard cardOwe = new("You owe", "expense", "red", Theme.Danger);
    private readonly StatCard cardOwed = new("Owed to you", "income", "green", Theme.Success);
    private readonly StatCard cardNet = new("Net position", "wallet", "teal", Theme.Accent);
    private readonly StatCard cardLate = new("Overdue loans", "clock", "amber", Theme.Warning);
    private readonly Label lblEmpty = Theme.MakeLabel("No loans match this filter.\nClick 'Add Loan' above to record money borrowed or lent.", 10.5f, false, Theme.TextMuted);

    public LoansForm()
    {
        BackColor = Theme.Background;
        Font = Theme.Regular(10f);
        Padding = new Padding(20, 12, 14, 12);
        BuildUi();
        Load += (s, e) => RefreshData();
    }

    private void BuildUi()
    {
        // ----- summary cards -----
        var chipsWrap = new Panel { Dock = DockStyle.Top, Height = 112 };
        var chips = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1 };
        for (int i = 0; i < 4; i++) chips.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));
        chips.Controls.Add(cardOwe, 0, 0);
        chips.Controls.Add(cardOwed, 1, 0);
        chips.Controls.Add(cardNet, 2, 0);
        chips.Controls.Add(cardLate, 3, 0);
        chipsWrap.Controls.Add(chips);

        // ----- toolbar -----
        var topWrap = new Panel { Dock = DockStyle.Top, Height = 92 };
        var card = new CardPanel { Dock = DockStyle.Fill, Margin = new Padding(8) };
        var bar = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 1,
            Padding = new Padding(14, 0, 8, 0),
            BackColor = Color.Transparent
        };
        bar.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 240));
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        cmbFilter.Items.AddRange(new object[] { "Open loans", "All loans", "I borrowed", "I lent", "Settled" });
        cmbFilter.SelectedIndex = 0;
        cmbFilter.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cmbFilter.Margin = new Padding(0, 0, 12, 0);
        cmbFilter.SelectedIndexChanged += (s, e) => RefreshData();

        var btnAdd = Theme.MakeButton("Add Loan", Theme.Primary, "add", 136, 44);
        var btnPay = Theme.MakeOutlineButton("Payments", "coin", 138, 44);
        var btnDelete = Theme.MakeButton("Delete", Theme.Danger, "delete", 112, 44);
        btnAdd.Margin = new Padding(0, 0, 8, 0);
        btnPay.Margin = new Padding(0, 0, 8, 0);
        btnDelete.Margin = new Padding(0);
        btnAdd.Click += (s, e) => AddLoan();
        btnPay.Click += (s, e) => OpenSelected();
        btnDelete.Click += (s, e) => DeleteSelected();
        var buttons = new FlowLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = false,
            FlowDirection = FlowDirection.LeftToRight,
            Anchor = AnchorStyles.None,
            BackColor = Color.Transparent,
            Margin = new Padding(0)
        };
        buttons.Controls.AddRange(new Control[] { btnAdd, btnPay, btnDelete });

        bar.Controls.Add(cmbFilter, 0, 0);
        bar.Controls.Add(new Panel { BackColor = Color.Transparent, Dock = DockStyle.Fill }, 1, 0);
        bar.Controls.Add(buttons, 2, 0);
        card.Controls.Add(bar);
        topWrap.Controls.Add(card);

        // ----- grid -----
        var gridWrap = new Panel { Dock = DockStyle.Fill };
        var gridCard = new CardPanel { Dock = DockStyle.Fill, Margin = new Padding(8), Padding = new Padding(8) };
        Theme.StyleGrid(grid);
        Theme.AddIconColumn(grid, "icon");
        Theme.AddColumn(grid, "person", "Friend", 100);
        Theme.AddColumn(grid, "type", "Type", 80);
        Theme.AddColumn(grid, "date", "Date", 78);
        Theme.AddColumn(grid, "due", "Return by", 78);
        Theme.AddColumn(grid, "amount", "Amount", 90, true);
        Theme.AddColumn(grid, "paid", "Paid", 90, true);
        Theme.AddColumn(grid, "left", "Left", 90, true);
        Theme.AddColumn(grid, "status", "Status", 70);
        grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) OpenSelected(); };
        lblEmpty.AutoSize = false;
        lblEmpty.Dock = DockStyle.Fill;
        lblEmpty.TextAlign = ContentAlignment.MiddleCenter;
        lblEmpty.BackColor = Color.White;
        lblEmpty.Visible = false;
        gridCard.Controls.Add(lblEmpty);
        gridCard.Controls.Add(grid);
        lblEmpty.BringToFront();
        gridWrap.Controls.Add(gridCard);

        var note = Theme.MakeLabel("Loans are not income or expenses. Borrowed money adds to the cash you hold; paying it back reduces it. Lending does the opposite.", 8.5f, false, Theme.TextMuted);
        note.AutoSize = false;
        note.Dock = DockStyle.Bottom;
        note.Height = 30;
        note.TextAlign = ContentAlignment.MiddleCenter;

        // Docking order: Fill first, then Bottom, then Top panels (last added = top-most).
        Controls.Add(gridWrap);
        Controls.Add(note);
        Controls.Add(chipsWrap);
        Controls.Add(topWrap);
    }

    private Loan Selected() => grid.CurrentRow?.Tag as Loan;

    private void AddLoan()
    {
        using var dlg = new AddLoanForm();
        if (dlg.ShowDialog(this) == DialogResult.OK) RefreshData();
    }

    private void OpenSelected()
    {
        var l = Selected();
        if (l == null) { MessageHelper.Info("Select a loan first."); return; }
        using var dlg = new LoanPaymentForm(l.LoanId);
        dlg.ShowDialog(this);
        RefreshData();
    }

    private void DeleteSelected()
    {
        var l = Selected();
        if (l == null) { MessageHelper.Info("Select a loan first."); return; }
        if (!MessageHelper.Confirm($"Delete the loan with {l.Person} ({SessionManager.Money(l.Amount)}) and all its payments?")) return;
        try
        {
            LoanRepository.Delete(l.LoanId, SessionManager.UserId);
            RefreshData();
        }
        catch (Exception ex) { MessageHelper.DbError(ex); }
    }

    private void RefreshData()
    {
        try
        {
            int uid = SessionManager.UserId;
            var all = LoanRepository.GetAll(uid);
            var t = LoanRepository.GetTotals(uid);

            cardOwe.Value = SessionManager.Money(t.Owe);
            cardOwe.Note = t.OweCount + " open loan(s)";
            cardOwed.Value = SessionManager.Money(t.Owed);
            cardOwed.Note = t.OwedCount + " open loan(s)";
            decimal net = t.Owed - t.Owe;
            cardNet.Value = SessionManager.Money(net);
            cardNet.ValueColor = net >= 0 ? Theme.Success : Theme.Danger;
            cardNet.Note = net >= 0 ? "Friends owe you more" : "You owe more";
            cardLate.Value = t.OverdueCount.ToString();
            cardLate.ValueColor = t.OverdueCount > 0 ? Theme.Danger : Theme.TextMuted;
            cardLate.Note = t.OverdueCount > 0 ? "Needs attention" : "All on time";

            IEnumerable<Loan> q = all;
            switch (cmbFilter.SelectedIndex)
            {
                case 0: q = all.Where(l => !l.IsSettled); break;
                case 2: q = all.Where(l => l.Type == "Borrowed"); break;
                case 3: q = all.Where(l => l.Type == "Lent"); break;
                case 4: q = all.Where(l => l.IsSettled); break;
            }

            grid.Rows.Clear();
            foreach (var l in q.OrderBy(x => x.IsSettled).ThenBy(x => x.DueDate ?? DateTime.MaxValue).ThenByDescending(x => x.Date))
            {
                bool borrowed = l.Type == "Borrowed";
                int i = grid.Rows.Add(Icons.Get("loan", borrowed ? "amber" : "green", 22), l.Person,
                    borrowed ? "I borrowed" : "I lent",
                    l.Date.ToString("dd MMM yyyy", CultureInfo.CurrentCulture),
                    l.DueDate.HasValue ? l.DueDate.Value.ToString("dd MMM yyyy", CultureInfo.CurrentCulture) : "-",
                    SessionManager.Money(l.Amount), SessionManager.Money(l.Paid), SessionManager.Money(l.Outstanding), l.Status);
                grid.Rows[i].Tag = l;
                grid.Rows[i].Cells[2].Style.ForeColor = borrowed ? Theme.Danger : Theme.Success;
                grid.Rows[i].Cells[7].Style.ForeColor = l.IsSettled ? Theme.TextMuted : (borrowed ? Theme.Danger : Theme.Success);
                grid.Rows[i].Cells[8].Style.ForeColor = l.IsOverdue ? Theme.Danger : l.IsSettled ? Theme.TextMuted : Theme.Success;
            }
            grid.ClearSelection();
            lblEmpty.Visible = grid.Rows.Count == 0;
        }
        catch (Exception ex) { MessageHelper.DbError(ex); }
    }
}
