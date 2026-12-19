// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Forms;

/// <summary>Set or remove the budget of the selected month.</summary>
public class BudgetForm : Form
{
    private readonly ModernTextBox txtBudget = new() { IconName = "coin", PlaceholderText = "e.g. 30000" };
    private readonly Label lblSetMsg = new() { AutoSize = false };
    private readonly StatCard cardSpent = new("Spent so far", "expense", "red", Theme.Danger);
    private readonly StatCard cardBudget = new("Budget", "piggy", "teal", Theme.Accent);
    private readonly StatCard cardLeft = new("Remaining", "wallet", "green", Theme.Success);
    private readonly Label lblPercent = Theme.MakeLabel("", 12, true);
    private readonly Label lblStatus = Theme.MakeLabel("", 10.5f, false, Theme.TextMuted);
    private readonly BudgetBar budgetBar = new() { Height = 22 };

    public BudgetForm()
    {
        BackColor = Theme.Background;
        Font = Theme.Regular(10f);
        Padding = new Padding(20, 12, 14, 12);
        BuildUi();
        Load += (s, e) => { if (SessionManager.BudgetsEnabled) RefreshData(); else ShowOffState(); };
    }

    /// <summary>Budgets are switched off: no inputs, no progress bars, only a clear message and one button to turn them on.</summary>
    private void ShowOffState()
    {
        Controls.Clear();
        var wrap = new Panel { Dock = DockStyle.Top, Height = 230 };
        var card = new CardPanel { Dock = DockStyle.Fill, Margin = new Padding(8) };
        var tile = new IconTile
        {
            IconName = "budget",
            IconColor = "teal",
            TileColor = Color.FromArgb(36, 79, 70, 229),
            Size = new Size(52, 52),
            Location = new Point(28, 26),
            IconSize = 28
        };
        var title = Theme.MakeLabel("Budgets are turned off", 15, true, Theme.Primary);
        title.Location = new Point(96, 30);
        var text = Theme.MakeLabel("You chose not to use budgets, so there are no limits, progress bars or warnings. You can turn them on again at any time.", 10, false, Theme.TextMuted);
        text.AutoSize = false;
        text.Size = new Size(640, 44);
        text.Location = new Point(98, 62);
        var btn = Theme.MakeButton("Turn budgets on", Theme.Primary, "check_circle", 200, 46);
        btn.Location = new Point(98, 124);
        btn.Click += (s, e) =>
        {
            SessionManager.SetBudgetsEnabled(true);
            Controls.Clear();
            BuildUi();
            RefreshData();
        };
        card.Controls.AddRange(new Control[] { tile, title, text, btn });
        wrap.Controls.Add(card);
        Controls.Add(wrap);
    }

    private void BuildUi()
    {
        string month = SessionManager.SelectedMonth.ToString("MMMM yyyy", CultureInfo.CurrentCulture);

        // ----- set budget -----
        var wrap1 = new Panel { Dock = DockStyle.Top, Height = 168 };
        var hero = new CardPanel { Dock = DockStyle.Fill, Margin = new Padding(8) };
        var tile = new IconTile
        {
            IconName = "piggy",
            IconColor = "teal",
            TileColor = Color.FromArgb(36, 79, 70, 229),
            Size = new Size(48, 48),
            Location = new Point(24, 20),
            IconSize = 26
        };
        var t1 = Theme.MakeLabel($"Budget for {month}", 15, true, Theme.Primary);
        t1.Location = new Point(86, 20);
        var hint = Theme.MakeLabel("Decide the most you plan to spend this month. You get a warning at 90%.", 9.5f, false, Theme.TextMuted);
        hint.Location = new Point(88, 50);
        txtBudget.Location = new Point(24, 94); txtBudget.Size = new Size(280, 46);
        var btnSave = Theme.MakeButton("Save Budget", Theme.Primary, "save", 170, 46);
        btnSave.Location = new Point(318, 94);
        btnSave.Click += (s, e) => SaveBudget();
        var btnRemove = Theme.MakeButton("Remove budget", Theme.Danger, "delete", 190, 46);
        btnRemove.Location = new Point(498, 94);
        btnRemove.Click += (s, e) => RemoveBudget();
        lblSetMsg.Location = new Point(700, 104);
        lblSetMsg.Size = new Size(320, 28);
        lblSetMsg.Font = Theme.Bold(9.5f);
        lblSetMsg.BackColor = Color.Transparent;
        hero.Controls.AddRange(new Control[] { tile, t1, hint, txtBudget, btnSave, btnRemove, lblSetMsg });
        wrap1.Controls.Add(hero);

        // ----- three stats -----
        var wrap2 = new Panel { Dock = DockStyle.Top, Height = 112 };
        var tl = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1 };
        for (int i = 0; i < 3; i++) tl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
        tl.Controls.Add(cardSpent, 0, 0);
        tl.Controls.Add(cardBudget, 1, 0);
        tl.Controls.Add(cardLeft, 2, 0);
        wrap2.Controls.Add(tl);

        // ----- progress -----
        var wrap3 = new Panel { Dock = DockStyle.Top, Height = 190 };
        var c3 = new CardPanel { Dock = DockStyle.Fill, Margin = new Padding(8) };
        var t3 = Theme.MakeLabel("Budget progress", 12.5f, true);
        t3.Location = new Point(22, 18);
        budgetBar.Location = new Point(24, 66);
        budgetBar.Size = new Size(600, 22);
        budgetBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblPercent.Location = new Point(22, 104);
        lblStatus.Location = new Point(24, 138);
        c3.Resize += (s, e) => budgetBar.Width = Math.Max(80, c3.Width - 6 - 48);
        c3.Controls.AddRange(new Control[] { t3, budgetBar, lblPercent, lblStatus });
        wrap3.Controls.Add(c3);

        // Dock Top: last added is placed first (top).
        Controls.Add(wrap3);
        Controls.Add(wrap2);
        Controls.Add(wrap1);
    }

    private void SaveBudget()
    {
        lblSetMsg.ForeColor = Theme.Danger;
        lblSetMsg.Text = "";
        if (!ValidationHelper.TryParseAmount(txtBudget.Text, out decimal amount))
        { lblSetMsg.Text = "Enter a valid budget amount greater than zero."; return; }
        try
        {
            BudgetRepository.Save(SessionManager.UserId, SessionManager.SelectedMonth, amount);
            lblSetMsg.ForeColor = Theme.Success;
            lblSetMsg.Text = "Budget saved.";
            RefreshData();
        }
        catch (Exception ex) { MessageHelper.DbError(ex); }
    }

    private void RemoveBudget()
    {
        try
        {
            var b = BudgetRepository.Get(SessionManager.UserId, SessionManager.SelectedMonth);
            if (b == null)
            {
                lblSetMsg.ForeColor = Theme.TextMuted;
                lblSetMsg.Text = "There is no budget to remove for this month.";
                return;
            }
            if (!MessageHelper.Confirm("Remove the budget for this month?\nYour transactions are not affected.")) return;
            BudgetRepository.Delete(SessionManager.UserId, SessionManager.SelectedMonth);
            txtBudget.Clear();
            lblSetMsg.ForeColor = Theme.Success;
            lblSetMsg.Text = "Budget removed.";
            RefreshData();
        }
        catch (Exception ex) { MessageHelper.DbError(ex); }
    }

    private void RefreshData()
    {
        try
        {
            int uid = SessionManager.UserId;
            var (_, expense) = TransactionRepository.GetMonthTotals(uid, SessionManager.SelectedMonth, SessionManager.MonthEnd);
            var budget = BudgetRepository.Get(uid, SessionManager.SelectedMonth);

            cardSpent.Value = SessionManager.Money(expense);
            cardSpent.Note = "this month";

            if (budget == null || budget.Amount <= 0)
            {
                cardBudget.Value = "Not set";
                cardBudget.ValueColor = Theme.TextMuted;
                cardBudget.Note = "set one above";
                cardLeft.Value = "-";
                cardLeft.ValueColor = Theme.TextMuted;
                cardLeft.Note = "";
                lblPercent.Text = "";
                lblStatus.Text = BudgetHelper.Message(BudgetLevel.None, 0);
                lblStatus.ForeColor = Theme.TextMuted;
                budgetBar.SetValue(0, BudgetLevel.None);
                return;
            }

            txtBudget.Text = budget.Amount.ToString("0.##", CultureInfo.CurrentCulture);
            decimal left = budget.Amount - expense;
            decimal pct = BudgetHelper.Percent(budget.Amount, expense);
            var level = BudgetHelper.GetLevel(budget.Amount, expense);

            cardBudget.Value = SessionManager.Money(budget.Amount);
            cardBudget.ValueColor = Theme.Accent;
            cardBudget.Note = "planned for this month";
            cardLeft.Value = SessionManager.Money(left);
            cardLeft.ValueColor = left >= 0 ? Theme.Success : Theme.Danger;
            cardLeft.Note = left >= 0 ? "still available" : "over budget";
            lblPercent.Text = $"{pct:0.#}% of the budget used";
            lblPercent.ForeColor = BudgetHelper.ColorFor(level);
            lblStatus.Text = BudgetHelper.Message(level, pct);
            lblStatus.ForeColor = BudgetHelper.ColorFor(level);
            budgetBar.SetValue(pct, level);
        }
        catch (Exception ex) { MessageHelper.DbError(ex); }
    }
}
