// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Forms;

/// <summary>Home page: balance, monthly totals, budget, charts and recent transactions.</summary>
public class DashboardForm : Form
{
    private readonly Action<string> navigate;
    private TableLayoutPanel table;

    private readonly System.Windows.Forms.Timer clockTimer = new() { Interval = 15000 };
    private string firstName = "there";
    private string monthText = "";
    private readonly Label lblGreeting = Theme.MakeLabel("", 20, true);
    private readonly Label lblGreetingSub = Theme.MakeLabel("", 10, false, Theme.TextMuted);
    private readonly Label lblBanner = new() { Dock = DockStyle.Fill, AutoSize = false, Height = 46, Visible = false };

    // hero card
    private readonly CardPanel hero = new() { GradientStart = Theme.AccentDark, GradientEnd = Theme.AccentLight, Dock = DockStyle.Fill, Margin = new Padding(8) };
    private readonly Label lblHeroAmount = Theme.MakeLabel("-", 28, true, Color.White);
    private readonly Label lblHeroChip = Theme.MakeLabel("", 10, true, Color.White);
    private readonly Label lblHeroNote = Theme.MakeLabel("", 9, false, Theme.LightText);

    private readonly StatCard cardIncome = new("Income (this month)", "income", "green", Theme.Success, true);
    private readonly StatCard cardExpense = new("Expenses (this month)", "expense", "red", Theme.Danger, true);

    // budget card
    private readonly CardPanel budgetCard = new() { Dock = DockStyle.Fill, Margin = new Padding(8) };
    private readonly Label lblBudgetLeft = Theme.MakeLabel("-", 16, true, Theme.Accent);
    private readonly Label lblBudgetNote = Theme.MakeLabel("", 9, false, Theme.TextMuted);
    private readonly BudgetBar budgetBar = new();

    private readonly StatCard cardSavings = new("Monthly savings", "piggy", "teal", Theme.Accent);
    private readonly StatCard cardTop = new("Top spending", "categories", "teal", Theme.Accent);

    private readonly DoughnutChart doughnut = new() { Dock = DockStyle.Fill };
    private readonly BarChart bar = new() { Dock = DockStyle.Fill };
    private readonly DataGridView grid = new() { Dock = DockStyle.Fill };
    private readonly Label lblEmptyRecent = Theme.MakeLabel("No transactions recorded for this month yet.\nClick 'Add Income' or 'Add Expense' above to get started.", 10f, false, Theme.TextMuted);

    public DashboardForm(Action<string> navigate)
    {
        this.navigate = navigate;
        BackColor = Theme.Background;
        Font = Theme.Regular(10f);
        BuildUi();
        Load += (s, e) => RefreshData();
        ApplyBudgetVisibility();
        SessionManager.ProfileChanged += OnBudgetSettingChanged;      // listens to the global budget switch
        Disposed += (s, e) => SessionManager.ProfileChanged -= OnBudgetSettingChanged;
        clockTimer.Tick += (s, e) => UpdateClock();
        clockTimer.Start();
        Disposed += (s, e) => clockTimer.Dispose();
        UpdateClock();
    }

    private void BuildUi()
    {
        var scroll = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Theme.Background };
        table = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 4,
            RowCount = 6,
            Padding = new Padding(20, 12, 20, 24),
            BackColor = Theme.Background
        };
        for (int i = 0; i < 4; i++) table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
        table.RowStyles.Add(new RowStyle(SizeType.AutoSize));          // 0 banner
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));      // 1 greeting
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 176));     // 2 hero + income + expense
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 152));     // 3 budget + savings + top
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 330));     // 4 charts
        table.RowStyles.Add(new RowStyle(SizeType.Absolute, 420));     // 5 recent

        // ----- banner -----
        lblBanner.Font = Theme.Bold(10);
        lblBanner.TextAlign = ContentAlignment.MiddleLeft;
        lblBanner.Padding = new Padding(16, 0, 0, 0);
        lblBanner.Margin = new Padding(8, 0, 8, 8);
        table.Controls.Add(lblBanner, 0, 0);
        table.SetColumnSpan(lblBanner, 4);

        // ----- greeting + quick actions -----
        var greet = new Panel { Dock = DockStyle.Fill, Margin = new Padding(8, 0, 8, 0), BackColor = Theme.Background };
        lblGreeting.Location = new Point(0, 8);
        lblGreetingSub.Location = new Point(2, 44);
        var btnIncome = Theme.MakeButton("Add Income", Theme.Success, "income", 150, 42);
        var btnExpense = Theme.MakeButton("Add Expense", Theme.Danger, "expense", 156, 42);
        btnIncome.Click += (s, e) => AddTransaction("Income");
        btnExpense.Click += (s, e) => AddTransaction("Expense");
        var btnLoan = Theme.MakeOutlineButton("Loan", "loan", 112, 42);
        btnLoan.Click += (s, e) => AddLoan();
        greet.Resize += (s, e) =>
        {
            btnExpense.Location = new Point(greet.Width - btnExpense.Width, 12);
            btnIncome.Location = new Point(btnExpense.Left - btnIncome.Width - 12, 12);
            btnLoan.Location = new Point(btnIncome.Left - btnLoan.Width - 12, 12);
        };
        greet.Controls.AddRange(new Control[] { lblGreeting, lblGreetingSub, btnLoan, btnIncome, btnExpense });
        table.Controls.Add(greet, 0, 1);
        table.SetColumnSpan(greet, 4);

        // ----- hero balance card -----
        var heroTitle = Theme.MakeLabel("Current balance (cash in hand)", 10.5f, false, Theme.LightText);
        heroTitle.Location = new Point(26, 22);
        var heroTile = new IconTile
        {
            IconName = "wallet",
            IconColor = "white",
            TileColor = Color.FromArgb(52, 255, 255, 255),
            Size = new Size(50, 50),
            IconSize = 26
        };
        lblHeroAmount.AutoSize = false;
        lblHeroAmount.AutoEllipsis = true;
        lblHeroAmount.Size = new Size(340, 44);
        lblHeroAmount.Location = new Point(24, 54);
        lblHeroChip.AutoSize = false;
        lblHeroChip.AutoEllipsis = true;
        lblHeroChip.Size = new Size(340, 20);
        lblHeroChip.Location = new Point(28, 106);
        lblHeroNote.AutoSize = false;
        lblHeroNote.AutoEllipsis = true;
        lblHeroNote.Size = new Size(340, 20);
        lblHeroNote.Location = new Point(28, 130);
        hero.Resize += (s, e) =>
        {
            heroTile.Location = new Point(hero.Width - ShadowFix(hero) - 76, 20);
            int w = Math.Max(120, hero.DisplayRectangle.Width - 52);
            lblHeroAmount.Width = w;
            lblHeroChip.Width = w;
            lblHeroNote.Width = w;
        };
        hero.Controls.AddRange(new Control[] { heroTitle, heroTile, lblHeroAmount, lblHeroChip, lblHeroNote });
        table.Controls.Add(hero, 0, 2);
        table.SetColumnSpan(hero, 2);

        table.Controls.Add(cardIncome, 2, 2);
        table.Controls.Add(cardExpense, 3, 2);

        // ----- budget card (progress) -----
        budgetCard.Hoverable = true;
        var bTitle = Theme.MakeLabel("Monthly budget", 10.5f, true, Theme.Primary);
        bTitle.Location = new Point(20, 14);
        var bTile = new IconTile
        {
            IconName = "piggy",
            IconColor = "teal",
            TileColor = Color.FromArgb(32, 79, 70, 229),
            Size = new Size(38, 38),
            IconSize = 22
        };
        lblBudgetLeft.AutoSize = false;
        lblBudgetLeft.AutoEllipsis = true;
        lblBudgetLeft.Size = new Size(260, 28);
        lblBudgetLeft.Location = new Point(18, 40);
        lblBudgetNote.AutoSize = false;
        lblBudgetNote.AutoEllipsis = true;
        lblBudgetNote.Size = new Size(280, 20);
        lblBudgetNote.Location = new Point(20, 108);
        budgetBar.Location = new Point(20, 78);
        budgetBar.Size = new Size(300, 16);
        budgetCard.Resize += (s, e) =>
        {
            budgetBar.Width = Math.Max(60, budgetCard.Width - 56);
            bTile.Location = new Point(budgetCard.Width - 70, 14);
            lblBudgetLeft.Width = Math.Max(80, budgetCard.DisplayRectangle.Width - 90);
            lblBudgetNote.Width = Math.Max(80, budgetCard.DisplayRectangle.Width - 40);
        };
        budgetCard.Controls.AddRange(new Control[] { bTitle, bTile, lblBudgetLeft, budgetBar, lblBudgetNote });
        table.Controls.Add(budgetCard, 0, 3);
        table.SetColumnSpan(budgetCard, 2);

        table.Controls.Add(cardSavings, 2, 3);
        table.Controls.Add(cardTop, 3, 3);

        // ----- charts -----
        var cardCat = ChartCard("Expenses by category", doughnut);
        table.Controls.Add(cardCat, 0, 4);
        table.SetColumnSpan(cardCat, 2);
        var cardTrend = ChartCard("Expenses - last 6 months", bar);
        table.Controls.Add(cardTrend, 2, 4);
        table.SetColumnSpan(cardTrend, 2);

        // ----- recent transactions -----
        var recent = new CardPanel { Dock = DockStyle.Fill, Margin = new Padding(8), Padding = new Padding(10, 62, 10, 10) };
        var rTitle = Theme.MakeLabel("Recent transactions", 12.5f, true);
        rTitle.Location = new Point(20, 18);
        var link = new LinkLabel
        {
            Text = "View all",
            AutoSize = true,
            Font = Theme.Bold(10),
            LinkColor = Theme.Accent,
            ActiveLinkColor = Theme.Primary,
            BackColor = Color.Transparent,
            LinkBehavior = LinkBehavior.HoverUnderline
        };
        link.LinkClicked += (s, e) => navigate?.Invoke("Transactions");
        recent.Resize += (s, e) => link.Location = new Point(recent.Width - ShadowFix(recent) - link.Width - 22, 22);

        Theme.StyleGrid(grid);
        Theme.AddIconColumn(grid, "icon");
        Theme.AddColumn(grid, "category", "Category", 90);
        Theme.AddColumn(grid, "date", "Date", 70);
        Theme.AddColumn(grid, "type", "Type", 50);
        Theme.AddColumn(grid, "payment", "Payment", 70);
        Theme.AddColumn(grid, "note", "Note", 130);
        Theme.AddColumn(grid, "amount", "Amount", 90, true);
        lblEmptyRecent.AutoSize = false;
        lblEmptyRecent.Dock = DockStyle.Fill;
        lblEmptyRecent.TextAlign = ContentAlignment.MiddleCenter;
        lblEmptyRecent.BackColor = Color.White;
        lblEmptyRecent.Visible = false;
        recent.Controls.Add(lblEmptyRecent);
        recent.Controls.Add(grid);
        recent.Controls.Add(rTitle);
        recent.Controls.Add(link);
        lblEmptyRecent.BringToFront();
        table.Controls.Add(recent, 0, 5);
        table.SetColumnSpan(recent, 4);

        scroll.Controls.Add(table);
        Controls.Add(scroll);
    }

    private static int ShadowFix(CardPanel c) => 6;

    private static CardPanel ChartCard(string title, Control chart)
    {
        var card = new CardPanel { Dock = DockStyle.Fill, Margin = new Padding(8), Padding = new Padding(14, 58, 14, 12) };
        var t = Theme.MakeLabel(title, 12.5f, true);
        t.Location = new Point(20, 18);
        card.Controls.Add(chart);
        card.Controls.Add(t);
        return card;
    }

    /// <summary>Greeting and clock follow the real time of day (refreshed every 15 seconds).</summary>
    private void UpdateClock()
    {
        var now = DateTime.Now;
        lblGreeting.Text = $"{Theme.Greeting(now)}, {firstName}";
        lblGreetingSub.Text = now.ToString("dddd, d MMM yyyy", CultureInfo.CurrentCulture) + "   |   " +
                              now.ToString("h:mm tt", CultureInfo.CurrentCulture) +
                              (monthText.Length > 0 ? "   |   " + monthText + " overview" : "");
    }

    /// <summary>Budgets off: hide the budget panel and the warning banner, and let the other two cards take its space.</summary>
    private void ApplyBudgetVisibility()
    {
        bool on = SessionManager.BudgetsEnabled;
        budgetCard.Visible = on;
        if (!on) lblBanner.Visible = false;
        table.SetColumn(cardSavings, on ? 2 : 0);
        table.SetColumnSpan(cardSavings, on ? 1 : 2);
        table.SetColumn(cardTop, on ? 3 : 2);
        table.SetColumnSpan(cardTop, on ? 1 : 2);
    }

    private void OnBudgetSettingChanged()
    {
        if (IsDisposed) return;
        ApplyBudgetVisibility();
        RefreshData();
    }

    private void AddLoan()
    {
        using var dlg = new AddLoanForm();
        if (dlg.ShowDialog(this) == DialogResult.OK) RefreshData();
    }

    private void AddTransaction(string type)
    {
        using var dlg = new AddTransactionForm(null, type);
        if (dlg.ShowDialog(this) == DialogResult.OK) RefreshData();
    }

    public void RefreshData()
    {
        try
        {
            int uid = SessionManager.UserId;
            DateTime from = SessionManager.SelectedMonth, to = SessionManager.MonthEnd;
            string month = from.ToString("MMMM yyyy", CultureInfo.CurrentCulture);

            firstName = (SessionManager.CurrentUser.FullName ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? "there";
            monthText = month;
            UpdateClock();

            var all = TransactionRepository.Search(uid, from, to);
            decimal income = all.Where(t => t.Type == "Income").Sum(t => t.Amount);
            decimal expense = all.Where(t => t.Type == "Expense").Sum(t => t.Amount);
            decimal monthSavings = income - expense;
            var (allIncome, allExpense) = TransactionRepository.GetAllTimeTotals(uid);
            var lt = LoanRepository.GetTotals(uid);
            decimal balance = allIncome - allExpense + lt.Owe - lt.Owed;   // cash in hand: borrowed money is held, lent money is out

            // hero = current balance of everything ever saved
            lblHeroAmount.Text = SessionManager.Money(balance);
            if (income <= 0) lblHeroChip.Text = $"No income recorded in {month}";
            else if (monthSavings >= 0) lblHeroChip.Text = $"This month you saved {monthSavings / income * 100m:0}% of your income";
            else lblHeroChip.Text = "This month you spent more than you earned";
            lblHeroNote.Text = (lt.Owe > 0 || lt.Owed > 0)
                ? $"Includes loans: you owe {SessionManager.Money(lt.Owe)}, friends owe you {SessionManager.Money(lt.Owed)}"
                : "All income minus all expenses";

            cardIncome.Value = SessionManager.Money(income);
            cardIncome.Note = $"All time: {SessionManager.Money(allIncome)}";
            cardExpense.Value = SessionManager.Money(expense);
            cardExpense.Note = $"All time: {SessionManager.Money(allExpense)}";

            // monthly savings (income - expenses of the selected month)
            cardSavings.Value = SessionManager.Money(monthSavings);
            cardSavings.ValueColor = monthSavings >= 0 ? Theme.Success : Theme.Danger;
            cardSavings.Note = income > 0 ? $"{monthSavings / income * 100m:0}% of this month's income" : "add income to see the rate";

            var top = all.Where(t => t.Type == "Expense")
                         .GroupBy(t => t.CategoryName)
                         .Select(g => new { Name = g.Key, Total = g.Sum(x => x.Amount) })
                         .OrderByDescending(x => x.Total).FirstOrDefault();
            if (top != null)
            {
                cardTop.Value = top.Name;
                cardTop.Note = SessionManager.Money(top.Total);
                cardTop.SetIcon(CategoryIcons.NameFor(top.Name, "Expense"), "teal");
            }
            else
            {
                cardTop.Value = "-";
                cardTop.Note = "no expenses yet";
                cardTop.SetIcon("categories", "teal");
            }

            // budget
            var budget = SessionManager.BudgetsEnabled ? BudgetRepository.Get(uid, from) : null;
            if (budget == null || budget.Amount <= 0)
            {
                lblBudgetLeft.Text = SessionManager.BudgetsEnabled ? "No budget set" : "Budgets are off";
                lblBudgetLeft.ForeColor = Theme.TextMuted;
                lblBudgetNote.Text = SessionManager.BudgetsEnabled ? "Open Monthly Budget to set one." : "Turn budgets on again in Settings.";
                budgetBar.SetValue(0, BudgetLevel.None);
                lblBanner.Visible = false;
            }
            else
            {
                decimal left = budget.Amount - expense;
                decimal pct = BudgetHelper.Percent(budget.Amount, expense);
                var level = BudgetHelper.GetLevel(budget.Amount, expense);
                lblBudgetLeft.Text = $"{SessionManager.Money(left)} left";
                lblBudgetLeft.ForeColor = left >= 0 ? Theme.Accent : Theme.Danger;
                lblBudgetNote.Text = $"{pct:0}% of {SessionManager.Money(budget.Amount)} used";
                budgetBar.SetValue(pct, level);

                lblBanner.Visible = level == BudgetLevel.Warning || level == BudgetLevel.Over;
                lblBanner.Text = BudgetHelper.Message(level, pct);
                lblBanner.BackColor = level == BudgetLevel.Over ? Theme.DangerBack : Theme.WarningBack;
                lblBanner.ForeColor = level == BudgetLevel.Over ? Theme.DangerText : Theme.WarningText;
            }

            // charts + recent
            doughnut.SetData(TransactionRepository.GetExpenseByCategory(uid, from, to), SessionManager.Money(expense));
            bar.SetData(TransactionRepository.GetMonthlyExpenses(uid, from, 6));

            grid.Rows.Clear();
            foreach (var t in all.Take(8))
            {
                string sign = t.Type == "Income" ? "+ " : "- ";
                int i = grid.Rows.Add(CategoryIcons.Get(t.CategoryName, t.Type), t.CategoryName,
                    t.Date.ToString("dd MMM yyyy", CultureInfo.CurrentCulture), t.Type,
                    t.PaymentMethod, t.Note, sign + SessionManager.Money(t.Amount));
                grid.Rows[i].Cells[3].Style.ForeColor = t.Type == "Income" ? Theme.Success : Theme.Danger;
                grid.Rows[i].Cells[6].Style.ForeColor = t.Type == "Income" ? Theme.Success : Theme.Danger;
            }
            grid.ClearSelection();
            lblEmptyRecent.Visible = grid.Rows.Count == 0;
        }
        catch (Exception ex)
        {
            MessageHelper.DbError(ex);
        }
    }
}
