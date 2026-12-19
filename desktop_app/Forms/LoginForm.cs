// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Forms;

/// <summary>Sign-in screen.</summary>
public class LoginForm : Form
{
    private readonly ModernTextBox txtEmail = new() { IconName = "mail", PlaceholderText = "you@example.com" };
    private readonly ModernTextBox txtPassword = new() { IconName = "lock", PlaceholderText = "Your password", UseSystemPasswordChar = true };
    private readonly CheckBox chkRemember = new() { Text = "Remember my email", AutoSize = true };
    private readonly Label lblMessage = new() { AutoSize = false };
    private readonly RoundedButton btnSignIn;

    public LoginForm()
    {
        Text = "Personal Expenses - Sign In";
        ClientSize = new Size(1000, 640);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = Color.White;
        Font = Theme.Regular(10f);
        Icon = Icons.AppIcon();

        btnSignIn = Theme.MakeButton("Sign In", Theme.Primary, "arrow_right", 380, 50);
        btnSignIn.IconRight = true;
        BuildUi();

        string remembered = LocalSettings.LoadRememberedEmail();
        if (remembered.Length > 0) { txtEmail.Text = remembered; chkRemember.Checked = true; }
        AcceptButton = btnSignIn;
        Shown += (s, e) => { if (txtEmail.Text.Length > 0) txtPassword.Focus(); else txtEmail.Focus(); };
    }

    private void BuildUi()
    {
        // ================= right side: form =================
        var right = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };

        var eyebrow = Theme.MakeLabel("WELCOME BACK", 9, true, Theme.Accent);
        eyebrow.Location = new Point(70, 78);
        var title = Theme.MakeLabel("Sign in to your account", 22, true, Theme.Primary);
        title.Location = new Point(68, 100);
        var sub = Theme.MakeLabel("Enter your details to continue to your dashboard.", 10, false, Theme.TextMuted);
        sub.Location = new Point(71, 148);

        var lblEmail = Theme.MakeLabel("Email address", 9.5f, true, Theme.Primary);
        lblEmail.Location = new Point(70, 200);
        txtEmail.Location = new Point(70, 224);
        txtEmail.Size = new Size(380, 48);

        var lblPass = Theme.MakeLabel("Password", 9.5f, true, Theme.Primary);
        lblPass.Location = new Point(70, 288);
        var forgot = new LinkLabel
        {
            Text = "Forgot password?",
            AutoSize = true,
            Font = Theme.Regular(9.5f),
            LinkColor = Theme.Accent,
            ActiveLinkColor = Theme.Primary,
            BackColor = Color.Transparent,
            LinkBehavior = LinkBehavior.HoverUnderline
        };
        forgot.Location = new Point(450 - forgot.PreferredWidth, 289);
        forgot.LinkClicked += (s, e) => OpenForgotPassword();
        txtPassword.Location = new Point(70, 312);
        txtPassword.Size = new Size(380, 48);

        chkRemember.Location = new Point(72, 376);
        chkRemember.Font = Theme.Regular(9.5f);
        chkRemember.ForeColor = Theme.TextMuted;

        lblMessage.Location = new Point(70, 408);
        lblMessage.Size = new Size(380, 38);
        lblMessage.ForeColor = Theme.Danger;
        lblMessage.Font = Theme.Regular(9.5f);

        btnSignIn.Location = new Point(70, 450);
        btnSignIn.Click += (s, e) => SignIn();

        var lineL = new Panel { BackColor = Theme.Border, Location = new Point(70, 530), Size = new Size(165, 1) };
        var lineR = new Panel { BackColor = Theme.Border, Location = new Point(285, 530), Size = new Size(165, 1) };
        var or = Theme.MakeLabel("or", 9.5f, false, Theme.TextMuted);
        or.Location = new Point(250, 520);

        var btnCreate = Theme.MakeOutlineButton("Create a new account", "user", 380, 50);
        btnCreate.Location = new Point(70, 550);
        btnCreate.Click += (s, e) => OpenRegister();

        right.Controls.AddRange(new Control[]
        {
            eyebrow, title, sub, lblEmail, txtEmail, lblPass, forgot, txtPassword, chkRemember,
            lblMessage, btnSignIn, lineL, lineR, or, btnCreate
        });

        // ================= left side: brand =================
        var left = new GradientPanel
        {
            Dock = DockStyle.Left,
            Width = 480,
            ColorStart = Theme.Primary,
            ColorEnd = Theme.BrandEnd,
            Angle = 55f,
            Decorations = true
        };

        var logo = new PictureBox
        {
            Image = Icons.Logo(52),
            SizeMode = PictureBoxSizeMode.Zoom,
            Size = new Size(52, 52),
            Location = new Point(52, 56),
            BackColor = Color.Transparent
        };
        var brand = Theme.MakeLabel("Personal Expenses", 14, true, Color.White);
        brand.Location = new Point(116, 62);
        var brandSub = Theme.MakeLabel("Smart money manager", 9, false, Theme.LightText);
        brandSub.Location = new Point(118, 90);

        var headline = new Label
        {
            Text = "Take control of\nyour money.",
            Font = Theme.Bold(30),
            ForeColor = Color.White,
            Location = new Point(48, 176),
            Size = new Size(400, 112),
            BackColor = Color.Transparent
        };
        var tagline = new Label
        {
            Text = "Track income and spending, set monthly budgets and see exactly where every rupee goes.",
            Font = Theme.Regular(11),
            ForeColor = Theme.LightText,
            Location = new Point(52, 296),
            Size = new Size(370, 56),
            BackColor = Color.Transparent
        };

        left.Controls.AddRange(new Control[] { logo, brand, brandSub, headline, tagline });
        AddFeature(left, "wallet", "Smart wallet tracking", "Every income and expense in one place", 384);
        AddFeature(left, "piggy", "Monthly budgets", "Get warned before you overspend", 448);
        AddFeature(left, "pie", "Clear reports", "Charts and CSV export in one click", 512);

        var shield = new PictureBox
        {
            Image = Icons.Get("shield", "white", 18),
            SizeMode = PictureBoxSizeMode.CenterImage,
            Size = new Size(22, 22),
            Location = new Point(52, 596),
            BackColor = Color.Transparent
        };
        var secure = Theme.MakeLabel("Passwords are encrypted - we never store them in plain text", 8.5f, false, Theme.LightText);
        secure.Location = new Point(78, 597);
        left.Controls.AddRange(new Control[] { shield, secure });

        Controls.Add(right);   // Fill first, then Left
        Controls.Add(left);
    }

    private static void AddFeature(Control parent, string icon, string title, string sub, int y)
    {
        var tile = new IconTile
        {
            IconName = icon,
            IconColor = "white",
            TileColor = Color.FromArgb(48, 255, 255, 255),
            Size = new Size(46, 46),
            Location = new Point(52, y),
            IconSize = 24
        };
        var t = Theme.MakeLabel(title, 11, true, Color.White);
        t.Location = new Point(112, y + 2);
        var s = Theme.MakeLabel(sub, 9, false, Theme.LightText);
        s.Location = new Point(113, y + 26);
        parent.Controls.AddRange(new Control[] { tile, t, s });
    }

    private void SignIn()
    {
        lblMessage.ForeColor = Theme.Danger;
        lblMessage.Text = "";
        string email = txtEmail.Text.Trim().ToLowerInvariant();
        string password = txtPassword.Text;

        if (!ValidationHelper.IsValidEmail(email)) { lblMessage.Text = "Please enter a valid email address."; return; }
        if (string.IsNullOrWhiteSpace(password)) { lblMessage.Text = "Please enter your password."; return; }

        try
        {
            var user = UserRepository.GetByEmail(email);
            if (user == null || string.IsNullOrEmpty(user.PasswordHash) || !PasswordHelper.Verify(password, user.PasswordHash))
            {
                lblMessage.Text = "Incorrect email or password.";
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }
            LocalSettings.SaveRememberedEmail(chkRemember.Checked ? email : "");
            SessionManager.Login(user);
            DialogResult = DialogResult.OK;
        }
        catch (Exception)
        {
            lblMessage.Text = "Cannot reach the database. Check that MySQL is running and appsettings.json is correct.";
        }
    }

    private void OpenForgotPassword()
    {
        using var dlg = new ForgotPasswordForm(txtEmail.Text.Trim());
        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            txtEmail.Text = dlg.ResetEmail;
            txtPassword.Clear();
            txtPassword.Focus();
            lblMessage.ForeColor = Theme.Success;
            lblMessage.Text = "Password updated. Please sign in with your new password.";
        }
    }

    private void OpenRegister()
    {
        using var reg = new RegisterForm();
        if (reg.ShowDialog(this) == DialogResult.OK)
        {
            txtEmail.Text = reg.RegisteredEmail;
            txtPassword.Clear();
            txtPassword.Focus();
            lblMessage.ForeColor = Theme.Success;
            lblMessage.Text = "Account created. Please sign in.";
        }
    }
}
