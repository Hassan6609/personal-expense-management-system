// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

using System.Diagnostics;
using System.Text;

namespace PersonalExpensesApp.Forms;

/// <summary>Filtered totals and charts, with PDF / CSV export and printing.</summary>
public class ReportsForm : Form
{
    private readonly ModernDatePicker dtpFrom = new();
    private readonly ModernDatePicker dtpTo = new();
    private readonly ModernSelect cmbType = new();
    private readonly ModernSelect cmbCategory = new();
    private readonly StatCard cardIncome = new("Total income", "income", "green", Theme.Success);
    private readonly StatCard cardExpense = new("Total expenses", "expense", "red", Theme.Danger);
    private readonly StatCard cardNet = new("Savings for period", "trend_up", "teal", Theme.Accent);
    private readonly Label lblError = new() { AutoSize = false };
    private readonly DataGridView grid = new() { Dock = DockStyle.Fill };
    private readonly DoughnutChart doughnut = new() { Dock = DockStyle.Fill, EmptyText = "No expenses in this range" };
    private bool loading;
    private readonly ContextMenuStrip exportMenu = new();

    public ReportsForm()
    {
        BackColor = Theme.Background;
        Font = Theme.Regular(10f);
        Padding = new Padding(20, 12, 14, 12);
        dtpFrom.Value = SessionManager.SelectedMonth;
        dtpTo.Value = SessionManager.MonthEnd.AddDays(-1);
        BuildUi();
        Load += (s, e) => { LoadCategoryFilter(); Generate(); };
    }

    private void BuildUi()
    {
        // ----- filters + buttons -----
        var filterWrap = new Panel { Dock = DockStyle.Top, Height = 182 };
        var fc = new CardPanel { Dock = DockStyle.Fill, Margin = new Padding(8) };

        var flow = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            WrapContents = true,
            FlowDirection = FlowDirection.LeftToRight,
            Padding = new Padding(14, 10, 8, 0),
            BackColor = Color.Transparent
        };
        flow.Controls.Add(Group("From", dtpFrom, 150));
        flow.Controls.Add(Group("To", dtpTo, 150));
        cmbType.Items.AddRange(new object[] { "All types", "Income", "Expense" });
        cmbType.SelectedIndex = 0;
        flow.Controls.Add(Group("Type", cmbType, 140));
        flow.Controls.Add(Group("Category", cmbCategory, 190));

        var btnGen = Theme.MakeButton("Generate", Theme.Primary, "pie", 130, 46);
        btnGen.Click += (s, e) => Generate();
        var btnView = Theme.MakeButton("View PDF Report", Theme.Primary, "search", 176, 46);
        btnView.Click += async (s, e) => await ViewPdfAsync();
        var btnPdf = Theme.MakeButton("Export (PDF / Excel)", Theme.Danger, "download", 200, 46);
        exportMenu.Font = Theme.Regular(10.5f);
        exportMenu.ShowImageMargin = false;
        exportMenu.Items.Add("PDF report (*.pdf)", null, async (s, e) => await ExportAsync(false));
        exportMenu.Items.Add("Excel / CSV spreadsheet (*.csv)", null, async (s, e) => await ExportAsync(true));
        btnPdf.Click += (s, e) => exportMenu.Show(btnPdf, new Point(0, btnPdf.Height + 4));
        var btnPrint = Theme.MakeOutlineButton("Print Report", "receipt", 156, 46);
        btnPrint.Click += async (s, e) => await PrintPdfAsync();

        var btnWrap = new FlowLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = true,
            FlowDirection = FlowDirection.LeftToRight,
            Margin = new Padding(0, 20, 0, 0),
            BackColor = Color.Transparent
        };
        btnGen.Margin = new Padding(0, 4, 10, 4);
        btnView.Margin = new Padding(0, 4, 10, 4);
        btnPdf.Margin = new Padding(0, 4, 10, 4);
        btnPrint.Margin = new Padding(0, 4, 0, 4);
        btnWrap.Controls.AddRange(new Control[] { btnGen, btnView, btnPdf, btnPrint });
        flow.Controls.Add(btnWrap);

        lblError.Location = new Point(22, 150);
        lblError.Size = new Size(700, 22);
        lblError.ForeColor = Theme.Danger;
        lblError.Font = Theme.Regular(9.5f);
        lblError.BackColor = Color.Transparent;

        fc.Controls.Add(flow);
        fc.Controls.Add(lblError);
        filterWrap.Controls.Add(fc);

        cmbType.SelectedIndexChanged += (s, e) => LoadCategoryFilter();

        // ----- totals -----
        var totalsWrap = new Panel { Dock = DockStyle.Top, Height = 112 };
        var tl = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1 };
        for (int i = 0; i < 3; i++) tl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
        tl.Controls.Add(cardIncome, 0, 0);
        tl.Controls.Add(cardExpense, 1, 0);
        tl.Controls.Add(cardNet, 2, 0);
        totalsWrap.Controls.Add(tl);

        // ----- breakdown grid + chart -----
        var split = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
        split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));

        var gridCard = new CardPanel { Dock = DockStyle.Fill, Padding = new Padding(8), Margin = new Padding(8) };
        Theme.StyleGrid(grid);
        Theme.AddIconColumn(grid, "icon");
        Theme.AddColumn(grid, "category", "Category", 110);
        Theme.AddColumn(grid, "type", "Type", 60);
        Theme.AddColumn(grid, "count", "Entries", 50, true);
        Theme.AddColumn(grid, "total", "Total", 100, true);
        Theme.AddColumn(grid, "share", "Share", 55, true);
        gridCard.Controls.Add(grid);

        var chartCard = new CardPanel { Dock = DockStyle.Fill, Padding = new Padding(14, 58, 14, 12), Margin = new Padding(8) };
        var ct = Theme.MakeLabel("Expense breakdown", 12.5f, true);
        ct.Location = new Point(20, 18);
        chartCard.Controls.Add(doughnut);
        chartCard.Controls.Add(ct);

        split.Controls.Add(gridCard, 0, 0);
        split.Controls.Add(chartCard, 1, 0);

        // Order: Fill first, then Top panels (last added docks first = top).
        Controls.Add(split);
        Controls.Add(totalsWrap);
        Controls.Add(filterWrap);
    }

    private static Panel Group(string caption, Control input, int width)
    {
        var p = new Panel { Size = new Size(width + 12, 78), Margin = new Padding(0), BackColor = Color.Transparent };
        var l = Theme.MakeLabel(caption, 9.5f, true, Theme.TextMuted);
        l.Location = new Point(2, 0);
        input.Size = new Size(width, 46);
        input.Location = new Point(0, 24);
        p.Controls.Add(l);
        p.Controls.Add(input);
        return p;
    }

    private void LoadCategoryFilter()
    {
        loading = true;
        try
        {
            cmbCategory.Items.Clear();
            cmbCategory.Items.Add(new Category { CategoryId = 0, Name = "All categories" });
            string type = cmbType.SelectedIndex <= 0 ? null : cmbType.Text;
            foreach (var c in CategoryRepository.GetAll(SessionManager.UserId, type)) cmbCategory.Items.Add(c);
            cmbCategory.SelectedIndex = 0;
        }
        catch (Exception ex) { MessageHelper.DbError(ex); }
        finally { loading = false; }
    }

    private bool ReadFilters(out DateTime from, out DateTime toExclusive, out string type, out int? categoryId)
    {
        from = dtpFrom.Value.Date;
        toExclusive = dtpTo.Value.Date.AddDays(1);
        type = cmbType.SelectedIndex <= 0 ? null : cmbType.Text;
        categoryId = cmbCategory.SelectedItem is Category c && c.CategoryId > 0 ? c.CategoryId : null;
        lblError.Text = "";
        if (toExclusive <= from) { lblError.Text = "The 'To' date must be on or after the 'From' date."; return false; }
        return true;
    }

    private void Generate()
    {
        if (loading) return;
        if (!ReadFilters(out var from, out var to, out var type, out var cat)) return;
        try
        {
            var rows = TransactionRepository.GetBreakdown(SessionManager.UserId, from, to, type, cat);
            decimal income = rows.Where(r => r.Type == "Income").Sum(r => r.Total);
            decimal expense = rows.Where(r => r.Type == "Expense").Sum(r => r.Total);
            int incCount = rows.Where(r => r.Type == "Income").Sum(r => r.Count);
            int expCount = rows.Where(r => r.Type == "Expense").Sum(r => r.Count);
            cardIncome.Value = SessionManager.Money(income);
            cardIncome.Note = $"{incCount} entr{(incCount == 1 ? "y" : "ies")}";
            cardExpense.Value = SessionManager.Money(expense);
            cardExpense.Note = $"{expCount} entr{(expCount == 1 ? "y" : "ies")}";
            cardNet.Value = SessionManager.Money(income - expense);
            cardNet.ValueColor = income - expense >= 0 ? Theme.Success : Theme.Danger;
            cardNet.Note = $"{from:dd MMM} - {to.AddDays(-1):dd MMM yyyy}";

            grid.Rows.Clear();
            foreach (var r in rows)
            {
                decimal typeTotal = r.Type == "Income" ? income : expense;
                decimal share = typeTotal > 0 ? r.Total / typeTotal * 100m : 0m;
                int i = grid.Rows.Add(CategoryIcons.Get(r.Category, r.Type), r.Category, r.Type, r.Count,
                    SessionManager.Money(r.Total), $"{share:0.#}%");
                grid.Rows[i].Cells[2].Style.ForeColor = r.Type == "Income" ? Theme.Success : Theme.Danger;
            }
            grid.ClearSelection();

            var expenseRows = rows.Where(r => r.Type == "Expense")
                                  .Select(r => new KeyValuePair<string, decimal>(r.Category, r.Total)).ToList();
            doughnut.SetData(expenseRows, SessionManager.Money(expense));
        }
        catch (Exception ex) { MessageHelper.DbError(ex); }
    }

    // ---------- PDF / CSV (heavy work runs in the background so the window never freezes) ----------
    private bool busy;

    private void SetBusy(bool value)
    {
        busy = value;
        UseWaitCursor = value;
    }

    /// <summary>Reads the data from the database, then creates the PDF in a background task.</summary>
    private async Task<bool> BuildPdfAsync(string path)
    {
        if (!ReadFilters(out var from, out var to, out var type, out var cat)) return false;
        var list = TransactionRepository.Search(SessionManager.UserId, from, to, type, cat);
        if (list.Count == 0 && !MessageHelper.Confirm("There are no transactions for this filter.\nCreate the PDF anyway?")) return false;

        var (allIncome, allExpense) = TransactionRepository.GetAllTimeTotals(SessionManager.UserId);
        var loans = LoanRepository.GetTotals(SessionManager.UserId);
        decimal balance = allIncome - allExpense + loans.Owe - loans.Owed;     // same number as the dashboard
        string categoryName = (cmbCategory.SelectedItem as Category)?.Name;
        var user = SessionManager.CurrentUser;
        DateTime lastDay = to.AddDays(-1);

        await PdfReportService.GenerateAsync(path, user, from, lastDay, list, balance, type, categoryName, loans.Owe, loans.Owed);
        return true;
    }

    private static string TempPdfPath() =>
        Path.Combine(Path.GetTempPath(), $"Expense_Report_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");

    private static void OpenFile(string path) =>
        Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });

    private async Task ViewPdfAsync()
    {
        if (busy) return;
        try
        {
            SetBusy(true);
            string path = TempPdfPath();
            if (await BuildPdfAsync(path)) OpenFile(path);
        }
        catch (Exception ex) { ShowPdfError(ex); }
        finally { SetBusy(false); }
    }

    /// <summary>The user first picks the format (menu); the Save dialog title, extension and filter follow that choice.</summary>
    private async Task ExportAsync(bool asCsv)
    {
        if (busy) return;
        try
        {
            if (!ReadFilters(out var from, out var to, out var type, out var cat)) return;
            using var dlg = new SaveFileDialog
            {
                Title = asCsv ? "Export Excel / CSV spreadsheet" : "Export PDF report",
                Filter = asCsv ? "Excel / CSV spreadsheet (*.csv)|*.csv" : "PDF report (*.pdf)|*.pdf",
                DefaultExt = asCsv ? "csv" : "pdf",
                AddExtension = true,
                FileName = $"Expense_Report_{from:yyyyMMdd}_{to.AddDays(-1):yyyyMMdd}"
            };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            SetBusy(true);
            if (asCsv)
            {
                if (await ExportCsvAsync(dlg.FileName, from, to, type, cat))
                {
                    SetBusy(false);
                    MessageHelper.Info("Spreadsheet saved. You can open the .csv file in Excel.");
                }
            }
            else if (await BuildPdfAsync(dlg.FileName))
            {
                SetBusy(false);
                if (MessageHelper.Confirm("PDF report saved successfully.\n\nDo you want to open it now?")) OpenFile(dlg.FileName);
            }
        }
        catch (Exception ex) { ShowPdfError(ex); }
        finally { SetBusy(false); }
    }

    private static string CsvCell(string value, bool isText)
    {
        string v = value ?? "";
        // Excel treats cells that start with = + - @ as formulas, so text cells get a leading apostrophe.
        if (isText && v.Length > 0 && "=+-@\t\r".IndexOf(v[0]) >= 0) v = "'" + v;
        return "\"" + v.Replace("\"", "\"\"") + "\"";
    }

    /// <summary>Builds the CSV text on a background thread, then writes the file without blocking the window.</summary>
    private static async Task<bool> ExportCsvAsync(string path, DateTime from, DateTime toExclusive, string type, int? cat)
    {
        var list = TransactionRepository.Search(SessionManager.UserId, from, toExclusive, type, cat);
        if (list.Count == 0) { MessageHelper.Info("There is nothing to export for this filter."); return false; }

        string csv = await Task.Run(() => BuildCsv(list));
        await File.WriteAllTextAsync(path, csv, new UTF8Encoding(true));
        return true;
    }

    private static string BuildCsv(List<TransactionRecord> list)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Date,Category,Description,Type,Amount");
        foreach (var t in list)
            sb.AppendLine(string.Join(",", CsvCell(t.Date.ToString("yyyy-MM-dd"), false), CsvCell(t.CategoryName, true),
                CsvCell(t.Note, true), CsvCell(t.Type, false), t.Amount.ToString("0.00", CultureInfo.InvariantCulture)));
        return sb.ToString();
    }

    private async Task PrintPdfAsync()
    {
        if (busy) return;
        try
        {
            SetBusy(true);
            string path = TempPdfPath();
            if (!await BuildPdfAsync(path)) return;
            try
            {
                // Sends the PDF to the default printer using the PDF reader installed on the PC.
                Process.Start(new ProcessStartInfo(path) { Verb = "print", UseShellExecute = true, CreateNoWindow = true });
            }
            catch (Exception)
            {
                // Some PDF viewers have no "print" command: open it so the user can press Ctrl+P.
                OpenFile(path);
                MessageHelper.Info("The report was opened in your PDF viewer.\nPress Ctrl + P there to print it.");
            }
        }
        catch (Exception ex) { ShowPdfError(ex); }
        finally { SetBusy(false); }
    }

    private static void ShowPdfError(Exception ex) =>
        MessageHelper.Error("Could not create the report file.\n\n" + ex.Message +
            "\n\nIf the file is open in another program, close it and try again.");
}
