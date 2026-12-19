// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Forms;

/// <summary>Profile, profile picture, password and budget on/off switch.</summary>
public class SettingsForm : Form
{
    private readonly ModernTextBox txtName = new() { IconName = "user", MaxLength = 100 };
    private readonly ModernTextBox txtEmail = new() { IconName = "mail", ReadOnly = true };
    private readonly ModernTextBox txtCurrency = new() { IconName = "coin", MaxLength = 10, PlaceholderText = "Rs, $, EUR ..." };
    private readonly ModernTextBox txtCurrent = new() { IconName = "lock", UseSystemPasswordChar = true, PlaceholderText = "Current password" };
    private readonly ModernTextBox txtNew = new() { IconName = "lock", UseSystemPasswordChar = true, PlaceholderText = "8+ characters, A-Z, 0-9, symbol" };
    private readonly ModernTextBox txtConfirm = new() { IconName = "lock", UseSystemPasswordChar = true, PlaceholderText = "Repeat the new password" };
    private readonly CheckBox chkBudgets = new() { AutoSize = true, Text = "Use monthly budgets", Checked = SessionManager.BudgetsEnabled };
    private readonly Label lblProfileMsg = new() { AutoSize = false };
    private readonly Label lblPasswordMsg = new() { AutoSize = false };
    private readonly Label lblHeaderName = Theme.MakeLabel("", 16, true, Color.White);
    private readonly AvatarBadge avatar = new() { Size = new Size(84, 84), Cursor = Cursors.Hand };
    private readonly LinkLabel lnkChangePhoto = new() { Text = "Change photo", AutoSize = true };
    private readonly LinkLabel lnkRemovePhoto = new() { Text = "Remove photo", AutoSize = true };

    public SettingsForm()
    {
        BackColor = Theme.Background;
        Font = Theme.Regular(10f);
        Padding = new Padding(20, 12, 14, 12);
        BuildUi();
        var u = SessionManager.CurrentUser;
        txtName.Text = u.FullName;
        txtEmail.Text = u.Email;
        txtCurrency.Text = u.CurrencyLabel;
        lblHeaderName.Text = u.FullName;
        avatar.Initials = Theme.Initials(u.FullName);
        avatar.Photo = ProfilePhoto.Load(u.UserId);
    }

    private void BuildUi()
    {
        // ----- profile header -----
        var wrap1 = new Panel { Dock = DockStyle.Top, Height = 156 };
        var hero = new CardPanel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(8),
            GradientStart = Theme.AccentDark,
            GradientEnd = Theme.AccentLight
        };
        avatar.Location = new Point(28, 30);
        lblHeaderName.Location = new Point(134, 36);
        var email = Theme.MakeLabel(SessionManager.CurrentUser.Email, 10, false, Theme.LightText);
        email.Location = new Point(136, 70);
        var badgeIcon = new PictureBox
        {
            Image = Icons.Get("shield", "white", 16),
            SizeMode = PictureBoxSizeMode.CenterImage,
            Size = new Size(20, 20),
            Location = new Point(136, 96),
            BackColor = Color.Transparent
        };
        var badge = Theme.MakeLabel("Password protected account", 9, false, Theme.LightText);
        badge.Location = new Point(158, 96);

        // profile picture options (click the picture or use the links)
        foreach (var link in new[] { lnkChangePhoto, lnkRemovePhoto })
        {
            link.Font = Theme.Bold(9.5f);
            link.LinkColor = Color.White;
            link.ActiveLinkColor = Theme.LightText;
            link.VisitedLinkColor = Color.White;
            link.LinkBehavior = LinkBehavior.HoverUnderline;
            link.BackColor = Color.Transparent;
            link.Cursor = Cursors.Hand;
        }
        lnkChangePhoto.LinkClicked += (s, e) => ChoosePhoto();
        lnkRemovePhoto.LinkClicked += (s, e) => RemovePhoto();
        avatar.Click += (s, e) => ChoosePhoto();
        hero.Resize += (s, e) =>
        {
            int right = hero.DisplayRectangle.Width - 28;
            lnkRemovePhoto.Location = new Point(right - lnkRemovePhoto.Width, 60);
            lnkChangePhoto.Location = new Point(lnkRemovePhoto.Left - lnkChangePhoto.Width - 20, 60);
        };
        hero.Controls.AddRange(new Control[] { avatar, lblHeaderName, email, badgeIcon, badge, lnkChangePhoto, lnkRemovePhoto });
        wrap1.Controls.Add(hero);

        // ----- two cards side by side -----
        var wrap2 = new Panel { Dock = DockStyle.Fill };
        var table = new TableLayoutPanel { Dock = DockStyle.Top, Height = 540, ColumnCount = 2, RowCount = 1 };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));

        // profile card
        var c1 = new CardPanel { Dock = DockStyle.Fill, Margin = new Padding(8) };
        var t1 = Theme.MakeLabel("Profile", 13, true);
        t1.Location = new Point(22, 18);
        AddField(c1, "Display name", txtName, 60);
        AddField(c1, "Email (cannot be changed)", txtEmail, 144);
        AddField(c1, "Currency label (e.g. Rs, $, EUR)", txtCurrency, 228);
        var btnSave = Theme.MakeButton("Save Profile", Theme.Primary, "save", 180, 46);
        btnSave.Location = new Point(24, 322);
        btnSave.Click += (s, e) => SaveProfile();
        lblProfileMsg.Location = new Point(24, 380);
        lblProfileMsg.Size = new Size(380, 24);
        lblProfileMsg.Font = Theme.Regular(9.5f);
        // budgets can be switched off completely (the Budget page and the dashboard warning are hidden)
        var sep = new Panel { BackColor = Theme.Border, Location = new Point(24, 424), Size = new Size(380, 1) };
        chkBudgets.Location = new Point(24, 440);
        chkBudgets.Font = Theme.Bold(10.5f);
        chkBudgets.ForeColor = Theme.Primary;
        var budgetHint = Theme.MakeLabel("Turn this off if you only want to track income and expenses.", 9, false, Theme.TextMuted);
        budgetHint.Location = new Point(44, 468);
        chkBudgets.CheckedChanged += (s, e) =>
        {
            SessionManager.SetBudgetsEnabled(chkBudgets.Checked);
            lblProfileMsg.ForeColor = Theme.Success;
            lblProfileMsg.Text = chkBudgets.Checked ? "Budgets are on." : "Budgets are off - the Budget page is hidden.";
        };
        c1.Controls.AddRange(new Control[] { t1, btnSave, lblProfileMsg, sep, chkBudgets, budgetHint });

        // password card
        var c2 = new CardPanel { Dock = DockStyle.Fill, Margin = new Padding(8) };
        var t2 = Theme.MakeLabel("Change password", 13, true);
        t2.Location = new Point(22, 18);
        AddField(c2, "Current password", txtCurrent, 60);
        AddField(c2, "New password", txtNew, 144);
        AddField(c2, "Confirm new password", txtConfirm, 228);
        var btnPass = Theme.MakeButton("Update Password", Theme.Success, "lock", 210, 46);
        btnPass.Location = new Point(24, 322);
        btnPass.Click += (s, e) => ChangePassword();
        lblPasswordMsg.Location = new Point(24, 380);
        lblPasswordMsg.Size = new Size(380, 24);
        lblPasswordMsg.Font = Theme.Regular(9.5f);
        var sep2 = new Panel { BackColor = Theme.Border, Location = new Point(24, 424), Size = new Size(380, 1) };
        var pwHintTitle = Theme.MakeLabel("Password rules", 10.5f, true, Theme.Primary);
        pwHintTitle.Location = new Point(24, 440);
        var pwHintBody = Theme.MakeLabel("Use at least 8 characters with an uppercase letter (A-Z), a number (0-9), and a symbol (! @ # $).", 9, false, Theme.TextMuted);
        pwHintBody.AutoSize = false;
        pwHintBody.Size = new Size(380, 42);
        pwHintBody.Location = new Point(24, 466);
        c2.Resize += (s, e) =>
        {
            int w = Math.Max(160, c2.DisplayRectangle.Width - 48);
            sep2.Width = w;
            pwHintBody.Width = w;
        };
        c1.Resize += (s, e) => sep.Width = Math.Max(160, c1.DisplayRectangle.Width - 48);
        c2.Controls.AddRange(new Control[] { t2, btnPass, lblPasswordMsg, sep2, pwHintTitle, pwHintBody });

        table.Controls.Add(c1, 0, 0);
        table.Controls.Add(c2, 1, 0);
        wrap2.Controls.Add(table);

        Controls.Add(wrap2);
        Controls.Add(wrap1);
    }

    private static void AddField(Control parent, string caption, ModernTextBox tb, int y)
    {
        var l = Theme.MakeLabel(caption, 9.5f, true, Theme.TextMuted);
        l.Location = new Point(24, y);
        tb.Location = new Point(24, y + 24);
        tb.Size = new Size(380, 48);
        parent.Controls.Add(l);
        parent.Controls.Add(tb);
        // keep the box inside the card at any window size (an Anchor here made it grow past the card edge)
        parent.Resize += (s, e) => tb.Width = Math.Max(160, parent.DisplayRectangle.Width - 48);
    }

    private void ChoosePhoto()
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Choose your profile picture",
            Filter = "Pictures (*.jpg;*.jpeg;*.png;*.bmp;*.gif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif|All files (*.*)|*.*"
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        lblProfileMsg.ForeColor = Theme.Danger;
        try
        {
            if (new FileInfo(dialog.FileName).Length > 20 * 1024 * 1024)
            { lblProfileMsg.Text = "Please choose a picture smaller than 20 MB."; return; }

            ProfilePhoto.Save(SessionManager.UserId, dialog.FileName);
            avatar.Photo = ProfilePhoto.Load(SessionManager.UserId);
            SessionManager.NotifyProfileChanged();          // updates the picture in the sidebar too
            lblProfileMsg.ForeColor = Theme.Success;
            lblProfileMsg.Text = "Profile picture updated.";
        }
        catch (Exception)
        {
            lblProfileMsg.Text = "That file is not a valid picture.";
        }
    }

    private void RemovePhoto()
    {
        ProfilePhoto.Remove(SessionManager.UserId);
        avatar.Photo = null;
        SessionManager.NotifyProfileChanged();
        lblProfileMsg.ForeColor = Theme.Success;
        lblProfileMsg.Text = "Profile picture removed.";
    }

    private void SaveProfile()
    {
        lblProfileMsg.ForeColor = Theme.Danger;
        string name = txtName.Text.Trim();
        string cur = txtCurrency.Text.Trim();
        if (name.Length < 2) { lblProfileMsg.Text = "Please enter your name."; return; }
        if (cur.Length == 0) { lblProfileMsg.Text = "Please enter a currency label."; return; }
        try
        {
            UserRepository.UpdateProfile(SessionManager.UserId, name, cur);
            SessionManager.UpdateProfile(name, cur);
            lblHeaderName.Text = name;
            avatar.Initials = Theme.Initials(name);
            lblProfileMsg.ForeColor = Theme.Success;
            lblProfileMsg.Text = "Profile saved.";
        }
        catch (Exception ex) { MessageHelper.DbError(ex); }
    }

    private void ChangePassword()
    {
        lblPasswordMsg.ForeColor = Theme.Danger;
        var user = SessionManager.CurrentUser;
        if (!PasswordHelper.Verify(txtCurrent.Text, user.PasswordHash)) { lblPasswordMsg.Text = "Current password is incorrect."; return; }
        if (!ValidationHelper.IsStrongPassword(txtNew.Text, out string pwMessage)) { lblPasswordMsg.Text = pwMessage; return; }
        if (txtNew.Text != txtConfirm.Text) { lblPasswordMsg.Text = "New passwords do not match."; return; }
        try
        {
            string hash = PasswordHelper.Hash(txtNew.Text);
            UserRepository.UpdatePassword(user.UserId, hash);
            user.PasswordHash = hash;
            txtCurrent.Clear(); txtNew.Clear(); txtConfirm.Clear();
            lblPasswordMsg.ForeColor = Theme.Success;
            lblPasswordMsg.Text = "Password updated.";
        }
        catch (Exception ex) { MessageHelper.DbError(ex); }
    }
}
