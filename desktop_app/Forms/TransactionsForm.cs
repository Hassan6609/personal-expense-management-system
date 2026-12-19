// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Forms;

/// <summary>
/// Shows the month's transactions. With fixedType = "Income" or "Expense" it becomes the
/// Income Management / Expense Management page.
/// </summary>
public class TransactionsForm : Form
{
    private readonly string fixedType;
    private readonly ModernTextBox txtSearch = new() { IconName = "search", PlaceholderText = "Search category, note or payment..." };
    private readonly ModernSelect cmbType = new();
    private readonly ModernSelect cmbCategory = new();
    private readonly DataGridView grid = new() { Dock = DockStyle.Fill };
    private readonly StatCard cardIncome = new("Income", "income", "green", Theme.Success);
    private readonly StatCard cardExpense = new("Expenses", "expense", "red", Theme.Danger);
    private readonly StatCard cardNet = new("Net balance", "wallet", "teal", Theme.Accent);
    private bool loading;
    private int page;
    private const int PageSize = 50;
    private RoundedButton btnPrev, btnNext;
    private readonly Label lblPage = new() { AutoSize = false, TextAlign = ContentAlignment.MiddleCenter };
    private readonly Label lblEmpty = Theme.MakeLabel("No transactions found for this month.\nUse the Add button above to record a new entry.", 10.5f, false, Theme.TextMuted);

    public TransactionsForm(string fixedType = null)
    {
        this.fixedType = fixedType;
        BackColor = Theme.Background;
        Font = Theme.Regular(10f);
        Padding = new Padding(20, 12, 14, 12);
        BuildUi();
        Load += (s, e) => { LoadCategoryFilter(); RefreshData(); };
    }

    private void BuildUi()
    {
        // ----- summary cards -----
        var chipsWrap = new Panel { Dock = DockStyle.Top, Height = 112 };
        var chips = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1 };
        for (int i = 0; i < 3; i++) chips.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
        chips.Controls.Add(cardIncome, 0, 0);
        chips.Controls.Add(cardExpense, 1, 0);
        chips.Controls.Add(cardNet, 2, 0);
        chipsWrap.Controls.Add(chips);

        // ----- toolbar (table layout: nothing can overlap) -----
        var topWrap = new Panel { Dock = DockStyle.Top, Height = 92 };
        var card = new CardPanel { Dock = DockStyle.Fill, Margin = new Padding(8) };
        var bar = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 4,
            RowCount = 1,
            Padding = new Padding(14, 0, 8, 0),
            BackColor = Color.Transparent
        };
        bar.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));                       // search
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, fixedType == null ? 170 : 0)); // type
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 220));                      // category
        bar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));                           // buttons

        txtSearch.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtSearch.Height = 46;
        txtSearch.Margin = new Padding(0, 0, 12, 0);

        cmbType.Items.AddRange(new object[] { "All types", "Income", "Expense" });
        cmbType.SelectedIndex = 0;
        cmbType.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cmbType.Margin = new Padding(0, 0, 12, 0);
        cmbType.Visible = fixedType == null;

        cmbCategory.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cmbCategory.Margin = new Padding(0, 0, 14, 0);

        var btnAdd = Theme.MakeButton(fixedType == "Income" ? "Add Income" : fixedType == "Expense" ? "Add Expense" : "Add",
            fixedType == "Income" ? Theme.Success : fixedType == "Expense" ? Theme.Danger : Theme.Primary,
            "add", fixedType == null ? 104 : 148, 44);
        var btnEdit = Theme.MakeOutlineButton("Edit", "edit", 94, 44);
        var btnDelete = Theme.MakeButton("Delete", Theme.Danger, "delete", 112, 44);
        btnAdd.Margin = new Padding(0, 0, 8, 0);
        btnEdit.Margin = new Padding(0, 0, 8, 0);
        btnDelete.Margin = new Padding(0);
        btnAdd.Click += (s, e) => AddOrEdit(null);
        btnEdit.Click += (s, e) => EditSelected();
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
        buttons.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete });

        bar.Controls.Add(txtSearch, 0, 0);
        bar.Controls.Add(cmbType, 1, 0);
        bar.Controls.Add(cmbCategory, 2, 0);
        bar.Controls.Add(buttons, 3, 0);
        card.Controls.Add(bar);
        topWrap.Controls.Add(card);

        // ----- grid card -----
        var gridWrap = new Panel { Dock = DockStyle.Fill };
        var gridCard = new CardPanel { Dock = DockStyle.Fill, Margin = new Padding(8), Padding = new Padding(8) };
        Theme.StyleGrid(grid);
        Theme.AddIconColumn(grid, "icon");
        Theme.AddColumn(grid, "category", "Category", 100);
        Theme.AddColumn(grid, "date", "Date", 80);
        Theme.AddColumn(grid, "type", "Type", 55);
        Theme.AddColumn(grid, "payment", "Payment", 85);
        Theme.AddColumn(grid, "note", "Description", 150);
        Theme.AddColumn(grid, "amount", "Amount", 100, true);
        grid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) EditSelected(); };
        lblEmpty.AutoSize = false;
        lblEmpty.Dock = DockStyle.Fill;
        lblEmpty.TextAlign = ContentAlignment.MiddleCenter;
        lblEmpty.BackColor = Color.White;
        lblEmpty.Visible = false;
        gridCard.Controls.Add(lblEmpty);
        gridCard.Controls.Add(grid);
        lblEmpty.BringToFront();
        gridWrap.Controls.Add(gridCard);

        // Docking order: Fill first, then Top panels (last added = top-most).
        // ----- pager (Previous / Next) -----
        var pagerWrap = new Panel { Dock = DockStyle.Bottom, Height = 58 };
        btnPrev = Theme.MakeOutlineButton("Previous", "chevron_left", 128, 40);
        btnNext = Theme.MakeOutlineButton("Next", "chevron_right", 110, 40);
        btnNext.IconRight = true;
        lblPage.Size = new Size(260, 40);
        lblPage.Font = Theme.Regular(9.5f);
        lblPage.ForeColor = Theme.TextMuted;
        btnPrev.Click += (s, e) => { if (page > 0) { page--; RefreshData(); } };
        btnNext.Click += (s, e) => { page++; RefreshData(); };
        pagerWrap.Resize += (s, e) =>
        {
            int total = btnPrev.Width + 12 + lblPage.Width + 12 + btnNext.Width;
            int x = Math.Max(0, (pagerWrap.Width - total) / 2);
            btnPrev.Location = new Point(x, 9);
            lblPage.Location = new Point(btnPrev.Right + 12, 9);
            btnNext.Location = new Point(lblPage.Right + 12, 9);
        };
        pagerWrap.Controls.AddRange(new Control[] { btnPrev, lblPage, btnNext });

        Controls.Add(gridWrap);
        Controls.Add(pagerWrap);
        Controls.Add(chipsWrap);
        Controls.Add(topWrap);

        txtSearch.TextChanged += (s, e) => { page = 0; RefreshData(); };
        cmbCategory.SelectedIndexChanged += (s, e) => { page = 0; RefreshData(); };
        cmbType.SelectedIndexChanged += (s, e) => { page = 0; LoadCategoryFilter(); RefreshData(); };
    }

    private string TypeFilter => fixedType ?? (cmbType.SelectedIndex <= 0 ? null : cmbType.Text);

    private void LoadCategoryFilter()
    {
        loading = true;
        try
        {
            cmbCategory.Items.Clear();
            cmbCategory.Items.Add(new Category { CategoryId = 0, Name = "All categories" });
            foreach (var c in CategoryRepository.GetAll(SessionManager.UserId, TypeFilter)) cmbCategory.Items.Add(c);
            cmbCategory.SelectedIndex = 0;
        }
        catch (Exception ex) { MessageHelper.DbError(ex); }
        finally { loading = false; }
    }

    private TransactionRecord Selected() => grid.CurrentRow?.Tag as TransactionRecord;

    private void EditSelected()
    {
        var t = Selected();
        if (t == null) { MessageHelper.Info("Select a transaction first."); return; }
        AddOrEdit(t);
    }

    private void AddOrEdit(TransactionRecord existing)
    {
        using var dlg = new AddTransactionForm(existing, fixedType ?? "Expense");
        if (dlg.ShowDialog(this) == DialogResult.OK) RefreshData();
    }

    private void DeleteSelected()
    {
        var t = Selected();
        if (t == null) { MessageHelper.Info("Select a transaction first."); return; }
        if (!MessageHelper.Confirm($"Delete this {t.Type.ToLower()} of {SessionManager.Money(t.Amount)}?")) return;
        try
        {
            TransactionRepository.Delete(t.Id, SessionManager.UserId);
            RefreshData();
        }
        catch (Exception ex) { MessageHelper.DbError(ex); }
    }

    private void RefreshData()
    {
        if (loading) return;
        try
        {
            int uid = SessionManager.UserId;
            DateTime from = SessionManager.SelectedMonth, to = SessionManager.MonthEnd;
            int? cat = cmbCategory.SelectedItem is Category c && c.CategoryId > 0 ? c.CategoryId : null;

            // totals and counts come from the database for ALL matching records, not only the 50 on screen
            var tot = TransactionRepository.GetFilteredTotals(uid, from, to, TypeFilter, cat, txtSearch.Text);
            int totalCount = tot.IncomeCount + tot.ExpenseCount;
            int pages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)PageSize));
            if (page >= pages) page = pages - 1;
            if (page < 0) page = 0;

            var rows = TransactionRepository.SearchPage(uid, from, to, TypeFilter, cat, txtSearch.Text, page * PageSize, PageSize);

            grid.Rows.Clear();
            foreach (var t in rows)
            {
                string sign = t.Type == "Income" ? "+ " : "- ";
                int i = grid.Rows.Add(CategoryIcons.Get(t.CategoryName, t.Type), t.CategoryName,
                    t.Date.ToString("dd MMM yyyy", CultureInfo.CurrentCulture), t.Type,
                    t.PaymentMethod, t.Note, sign + SessionManager.Money(t.Amount));
                grid.Rows[i].Tag = t;
                grid.Rows[i].Cells[3].Style.ForeColor = t.Type == "Income" ? Theme.Success : Theme.Danger;
                grid.Rows[i].Cells[6].Style.ForeColor = t.Type == "Income" ? Theme.Success : Theme.Danger;
            }

            cardIncome.Value = SessionManager.Money(tot.Income);
            cardIncome.Note = $"{tot.IncomeCount} income entr{(tot.IncomeCount == 1 ? "y" : "ies")}";
            cardExpense.Value = SessionManager.Money(tot.Expense);
            cardExpense.Note = $"{tot.ExpenseCount} expense entr{(tot.ExpenseCount == 1 ? "y" : "ies")}";
            cardNet.Value = SessionManager.Money(tot.Income - tot.Expense);
            cardNet.ValueColor = tot.Income - tot.Expense >= 0 ? Theme.Success : Theme.Danger;
            cardNet.Note = "Income minus expenses";

            lblPage.Text = $"Page {page + 1} of {pages}   |   {totalCount} record(s)";
            btnPrev.Enabled = page > 0;
            btnNext.Enabled = page < pages - 1;
            lblEmpty.Visible = rows.Count == 0;
        }
        catch (Exception ex) { MessageHelper.DbError(ex); }
    }
}
