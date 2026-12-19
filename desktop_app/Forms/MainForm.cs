// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Forms;

/// <summary>Main window: sidebar menu, top bar (month selector) and the selected page.</summary>
public class MainForm : Form
{
    public bool LogoutRequested { get; private set; }

    private readonly GradientPanel sidebar = new() { ColorStart = Theme.Primary, ColorEnd = Theme.PrimaryMid, Angle = 90f };
    private readonly Panel topBar = new();
    private readonly Panel content = new();
    private readonly Label lblTitle = Theme.MakeLabel("Dashboard", 17, true);
    private readonly Label lblSubtitle = Theme.MakeLabel("", 9.5f, false, Theme.TextMuted);
    private readonly Label lblMonth = new() { AutoSize = false, TextAlign = ContentAlignment.MiddleCenter };
    private readonly RoundedButton btnPrev = new() { Outline = true, OutlineColor = Theme.InputBorder, Radius = 10, Size = new Size(38, 38) };
    private readonly RoundedButton btnNext = new() { Outline = true, OutlineColor = Theme.InputBorder, Radius = 10, Size = new Size(38, 38) };
    private readonly RoundedButton btnBell = new() { Outline = true, OutlineColor = Theme.InputBorder, Radius = 10, Size = new Size(42, 42) };
    private readonly ToolTip tip = new();
    private readonly Label lblUserName = new() { AutoSize = false, AutoEllipsis = true };
    private readonly Label lblUserEmail = new() { AutoSize = false, AutoEllipsis = true };
    private readonly AvatarBadge avatar = new() { Size = new Size(42, 42) };
    private readonly Dictionary<string, SidebarButton> navButtons = new();
    private readonly List<string> navOrder = new();
    private readonly Dictionary<string, Func<Form>> pages;
    private readonly Dictionary<string, (string Title, string Subtitle)> headers = new()
    {
        ["Dashboard"] = ("Dashboard", "Your money at a glance"),
        ["Income"] = ("Income Management", "Money that came in this month"),
        ["Expenses"] = ("Expense Management", "Money that went out this month"),
        ["Loans"] = ("Loans", "Money you borrowed from or lent to friends"),
        ["Transactions"] = ("Transactions", "Every income and expense of the month"),
        ["Categories"] = ("Categories", "Organise your spending and earnings"),
        ["Budget"] = ("Monthly Budget", "Plan ahead and stay on track"),
        ["Reports"] = ("Reports", "Analyse your money over any period"),
        ["Settings"] = ("Settings", "Your profile and security")
    };
    private const int NavStartY = 114;      // first menu button
    private const int BottomHeight = 124;    // user + log out area at the bottom of the sidebar
    private string currentKey = "Dashboard";
    private Form currentPage;

    public MainForm()
    {
        Text = "Personal Expenses Management System";
        Size = new Size(1360, 820);
        MinimumSize = new Size(1100, 620);
        MaximumSize = SystemInformation.VirtualScreen.Size;
        StartPosition = FormStartPosition.CenterScreen;
        WindowState = FormWindowState.Maximized;
        BackColor = Theme.Background;
        Font = Theme.Regular(10f);
        Icon = Icons.AppIcon();

        pages = new Dictionary<string, Func<Form>>
        {
            ["Dashboard"] = () => new DashboardForm(Navigate),
            ["Income"] = () => new TransactionsForm("Income"),
            ["Expenses"] = () => new TransactionsForm("Expense"),
            ["Loans"] = () => new LoansForm(),
            ["Transactions"] = () => new TransactionsForm(),
            ["Categories"] = () => new CategoriesForm(),
            ["Budget"] = () => new BudgetForm(),
            ["Reports"] = () => new ReportsForm(),
            ["Settings"] = () => new SettingsForm()
        };

        BuildSidebar();
        BuildTopBar();
        content.Dock = DockStyle.Fill;
        content.BackColor = Theme.Background;

        // Docking order: Fill first, then Top, then Left.
        Controls.Add(content);
        Controls.Add(topBar);
        Controls.Add(sidebar);

        SessionManager.ProfileChanged += RefreshUser;
        FormClosed += (s, e) => SessionManager.ProfileChanged -= RefreshUser;
        Load += (s, e) => LoadPage("Dashboard");
    }

    // ---------------- Sidebar ----------------
    private void BuildSidebar()
    {
        sidebar.Dock = DockStyle.Left;
        sidebar.Width = 250;

        var brand = new Panel { Dock = DockStyle.Top, Height = 86, BackColor = Color.Transparent };
        brand.Controls.Add(new PictureBox
        {
            Image = Icons.Logo(46),
            SizeMode = PictureBoxSizeMode.Zoom,
            Size = new Size(46, 46),
            Location = new Point(22, 20),
            BackColor = Color.Transparent
        });
        var name = Theme.MakeLabel("Personal Expenses", 12, true, Color.White);
        name.Location = new Point(78, 22);
        var tag = Theme.MakeLabel("Money manager", 8.5f, false, Theme.SidebarText);
        tag.Location = new Point(80, 47);
        brand.Controls.Add(name);
        brand.Controls.Add(tag);

        var menu = Theme.MakeLabel("MENU", 8, true, Color.FromArgb(100, 116, 139));
        menu.Location = new Point(30, 92);

        var items = new[]
        {
            ("Dashboard", "Dashboard", "dashboard"),
            ("Income", "Income", "trend_up"),
            ("Expenses", "Expenses", "trend_down"),
            ("Loans", "Loans", "loan"),
            ("Transactions", "Transactions", "transactions"),
            ("Categories", "Categories", "categories"),
            ("Budget", "Monthly Budget", "piggy"),
            ("Reports", "Reports", "pie"),
            ("Settings", "Settings", "settings")
        };
        int y = NavStartY;
        foreach (var (key, text, icon) in items)
        {
            var b = new SidebarButton { Text = text, IconName = icon, Location = new Point(0, y), Size = new Size(250, 40) };
            string k = key;
            b.Click += (s, e) => LoadPage(k);
            navButtons[key] = b;
            navOrder.Add(key);
            sidebar.Controls.Add(b);
            y += 42;
        }

        var bottom = new Panel { Dock = DockStyle.Bottom, Height = BottomHeight, BackColor = Color.Transparent };
        bottom.Controls.Add(new Panel { BackColor = Color.FromArgb(40, 51, 82), Location = new Point(24, 0), Size = new Size(202, 1) });

        avatar.Location = new Point(24, 16);
        lblUserName.Location = new Point(76, 16);
        lblUserName.Size = new Size(160, 22);
        lblUserName.Font = Theme.Bold(10);
        lblUserName.ForeColor = Color.White;
        lblUserName.BackColor = Color.Transparent;
        lblUserEmail.Location = new Point(76, 38);
        lblUserEmail.Size = new Size(160, 20);
        lblUserEmail.Font = Theme.Regular(8.5f);
        lblUserEmail.ForeColor = Theme.SidebarText;
        lblUserEmail.BackColor = Color.Transparent;

        var logout = new SidebarButton { Text = "Log out", IconName = "logout", Location = new Point(0, 68), Size = new Size(250, 44) };
        logout.Click += (s, e) =>
        {
            if (MessageHelper.Confirm("Do you want to log out?")) { LogoutRequested = true; Close(); }
        };
        bottom.Controls.AddRange(new Control[] { avatar, lblUserName, lblUserEmail, logout });

        sidebar.Controls.Add(menu);
        sidebar.Controls.Add(brand);
        sidebar.Controls.Add(bottom);
        sidebar.Resize += (s, e) => LayoutNav();      // menu shrinks on small screens instead of overlapping the user area
        RefreshUser();
    }

    private void RefreshUser()
    {
        var u = SessionManager.CurrentUser;
        lblUserName.Text = u?.FullName ?? "";
        lblUserEmail.Text = u?.Email ?? "";
        avatar.Initials = Theme.Initials(u?.FullName);
        avatar.Photo = u == null ? null : ProfilePhoto.Load(u.UserId);
        LayoutNav();
    }

    /// <summary>Places the menu buttons one under the other; "Budget" is hidden when the user turned budgets off.</summary>
    private void LayoutNav()
    {
        int visibleCount = 0;
        foreach (string key in navOrder)
            if (key != "Budget" || SessionManager.BudgetsEnabled) visibleCount++;

        int available = sidebar.ClientSize.Height - BottomHeight - NavStartY - 6;
        int step = visibleCount == 0 ? 44 : Math.Max(34, Math.Min(44, available / visibleCount));

        int y = NavStartY;
        foreach (string key in navOrder)
        {
            bool show = key != "Budget" || SessionManager.BudgetsEnabled;
            navButtons[key].Visible = show;
            if (show)
            {
                navButtons[key].Size = new Size(250, step - 2);
                navButtons[key].Location = new Point(0, y);
                y += step;
            }
        }
    }

    // ---------------- Top bar ----------------
    private void BuildTopBar()
    {
        topBar.Dock = DockStyle.Top;
        topBar.Height = 76;
        topBar.BackColor = Color.White;
        topBar.Paint += (s, e) =>
        {
            using var pen = new Pen(Theme.Border);
            e.Graphics.DrawLine(pen, 0, topBar.Height - 1, topBar.Width, topBar.Height - 1);
        };

        lblTitle.Location = new Point(28, 12);
        lblSubtitle.Location = new Point(30, 46);

        lblMonth.Size = new Size(160, 38);
        lblMonth.Font = Theme.Bold(10.5f);
        lblMonth.ForeColor = Theme.Primary;

        btnPrev.Image = Icons.Get("chevron_left", "teal", 18);
        btnNext.Image = Icons.Get("chevron_right", "teal", 18);
        btnBell.Image = Icons.Get("bell", "teal", 20);
        btnPrev.Click += (s, e) => ChangeMonth(-1);
        btnNext.Click += (s, e) => ChangeMonth(1);
        btnBell.Click += (s, e) => ShowAlerts();
        tip.SetToolTip(btnPrev, "Previous month");
        tip.SetToolTip(btnNext, "Next month");
        tip.SetToolTip(btnBell, "Monthly budget alert");
        Disposed += (s, e) => tip.Dispose();

        topBar.Controls.AddRange(new Control[] { lblTitle, lblSubtitle, btnPrev, lblMonth, btnNext, btnBell });
        topBar.Resize += (s, e) => LayoutTopBar();
        UpdateMonthLabel();
    }

    private void LayoutTopBar()
    {
        int x = topBar.Width - 28;
        btnBell.Location = new Point(x - btnBell.Width, 17);
        btnNext.Location = new Point(btnBell.Left - 24 - btnNext.Width, 19);
        lblMonth.Location = new Point(btnNext.Left - 6 - lblMonth.Width, 19);
        btnPrev.Location = new Point(lblMonth.Left - 6 - btnPrev.Width, 19);
    }

    private void UpdateMonthLabel() =>
        lblMonth.Text = SessionManager.SelectedMonth.ToString("MMMM yyyy", CultureInfo.CurrentCulture);

    private void ChangeMonth(int delta)
    {
        SessionManager.SelectedMonth = SessionManager.SelectedMonth.AddMonths(delta);
        UpdateMonthLabel();
        LoadPage(currentKey);
    }

    private void ShowAlerts()
    {
        try
        {
            int uid = SessionManager.UserId;
            var budget = BudgetRepository.Get(uid, SessionManager.SelectedMonth);
            string month = SessionManager.SelectedMonth.ToString("MMMM yyyy", CultureInfo.CurrentCulture);
            if (budget == null || budget.Amount <= 0)
            {
                MessageHelper.Info($"No budget is set for {month}.\nOpen Monthly Budget to set one.");
                return;
            }
            var (_, expense) = TransactionRepository.GetMonthTotals(uid, SessionManager.SelectedMonth, SessionManager.MonthEnd);
            decimal pct = BudgetHelper.Percent(budget.Amount, expense);
            var level = BudgetHelper.GetLevel(budget.Amount, expense);
            string text = $"{month}\n\n{BudgetHelper.Message(level, pct)}\nSpent {SessionManager.Money(expense)} of {SessionManager.Money(budget.Amount)}.";
            if (level == BudgetLevel.Ok) MessageHelper.Info(text); else MessageHelper.Warning(text);
        }
        catch (Exception ex) { MessageHelper.DbError(ex); }
    }

    // ---------------- Page switching ----------------
    private void Navigate(string key) => LoadPage(key);

    private void LoadPage(string key)
    {
        currentKey = key;
        var old = currentPage;
        content.Controls.Clear();
        old?.Dispose();

        currentPage = pages[key]();
        currentPage.TopLevel = false;
        currentPage.FormBorderStyle = FormBorderStyle.None;
        currentPage.Dock = DockStyle.Fill;
        content.Controls.Add(currentPage);
        currentPage.Show();

        var h = headers[key];
        lblTitle.Text = h.Title;
        lblSubtitle.Text = h.Subtitle;
        foreach (var kv in navButtons) kv.Value.Active = kv.Key == key;
    }
}
