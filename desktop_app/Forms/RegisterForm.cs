// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Forms;

/// <summary>Creates a new user account.</summary>
public class RegisterForm : Form
{
    private readonly ModernTextBox txtName = new() { IconName = "user", PlaceholderText = "e.g. Ayesha Khan", MaxLength = 100 };
    private readonly ModernTextBox txtEmail = new() { IconName = "mail", PlaceholderText = "you@example.com" };
    private readonly ModernTextBox txtPassword = new() { IconName = "lock", PlaceholderText = "8+ characters, A-Z, 0-9, symbol", UseSystemPasswordChar = true };
    private readonly ModernTextBox txtConfirm = new() { IconName = "lock", PlaceholderText = "Repeat the password", UseSystemPasswordChar = true };
    private readonly Label lblStrength = new();
    private readonly Label lblError = new() { AutoSize = false };

    public string RegisteredEmail { get; private set; }

    public RegisterForm()
    {
        Text = "Create account";
        ClientSize = new Size(480, 700);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        BackColor = Color.White;
        Font = Theme.Regular(10f);
        Icon = Icons.AppIcon();
        BuildUi();
    }

    private void BuildUi()
    {
        var header = new GradientPanel
        {
            Location = new Point(0, 0),
            Size = new Size(480, 112),
            ColorStart = Theme.Primary,
            ColorEnd = Theme.BrandEnd,
            Angle = 20f,
            Decorations = true
        };
        var tile = new IconTile
        {
            IconName = "wallet",
            IconColor = "white",
            TileColor = Color.FromArgb(48, 255, 255, 255),
            Size = new Size(50, 50),
            Location = new Point(40, 30)
        };
        var title = Theme.MakeLabel("Create your account", 17, true, Color.White);
        title.Location = new Point(104, 30);
        var sub = Theme.MakeLabel("Start tracking your money in a minute.", 9.5f, false, Theme.LightText);
        sub.Location = new Point(106, 62);
        header.Controls.AddRange(new Control[] { tile, title, sub });

        int y = 132;
        AddField("Full name", txtName, y);
        AddField("Email address", txtEmail, y + 84);
        AddField("Password", txtPassword, y + 168);
        lblStrength.Location = new Point(52, y + 168 + 76);
        lblStrength.AutoSize = true;
        lblStrength.Font = Theme.Regular(9f);
        lblStrength.ForeColor = Theme.TextMuted;
        txtPassword.TextChanged += (s, e) => UpdateStrength();
        AddField("Confirm password", txtConfirm, y + 168 + 100);

        lblError.Location = new Point(50, 566);
        lblError.Size = new Size(380, 36);
        lblError.ForeColor = Theme.Danger;
        lblError.Font = Theme.Regular(9.5f);

        var btnCreate = Theme.MakeButton("Create Account", Theme.Primary, "check_circle", 236, 48);
        btnCreate.Location = new Point(50, 608);
        btnCreate.Click += (s, e) => Create();

        var btnCancel = Theme.MakeButton("Cancel", Theme.TextMuted, null, 136, 48);
        btnCancel.Location = new Point(294, 608);
        btnCancel.Click += (s, e) => DialogResult = DialogResult.Cancel;

        Controls.AddRange(new Control[] { header, lblStrength, lblError, btnCreate, btnCancel });
        AcceptButton = btnCreate;
        CancelButton = btnCancel;
        DialogLayout.MakeScrollable(this, header, lblError, btnCreate, btnCancel);   // buttons always visible
    }

    private void AddField(string caption, ModernTextBox tb, int y)
    {
        var l = Theme.MakeLabel(caption, 9.5f, true, Theme.Primary);
        l.Location = new Point(50, y);
        tb.Location = new Point(50, y + 24);
        tb.Size = new Size(380, 48);
        Controls.Add(l);
        Controls.Add(tb);
    }

    private void UpdateStrength()
    {
        string p = txtPassword.Text;
        if (p.Length == 0) { lblStrength.Text = ""; return; }
        int score = 0;
        if (p.Length >= 6) score++;
        if (p.Length >= 10) score++;
        if (p.Any(char.IsDigit) && p.Any(char.IsLetter)) score++;
        if (p.Any(ch => !char.IsLetterOrDigit(ch))) score++;

        if (score <= 1) { lblStrength.Text = "Password strength: weak"; lblStrength.ForeColor = Theme.Danger; }
        else if (score == 2) { lblStrength.Text = "Password strength: fair"; lblStrength.ForeColor = Theme.Warning; }
        else { lblStrength.Text = "Password strength: strong"; lblStrength.ForeColor = Theme.Success; }
    }

    private void Create()
    {
        lblError.Text = "";
        string name = txtName.Text.Trim();
        string email = txtEmail.Text.Trim().ToLowerInvariant();

        if (name.Length < 2) { lblError.Text = "Please enter your full name."; return; }
        if (!ValidationHelper.IsValidEmail(email)) { lblError.Text = "Please enter a valid email address."; return; }
        if (!ValidationHelper.IsStrongPassword(txtPassword.Text, out string pwMessage)) { lblError.Text = pwMessage; return; }
        if (txtPassword.Text != txtConfirm.Text) { lblError.Text = "Passwords do not match."; return; }

        try
        {
            if (UserRepository.EmailExists(email)) { lblError.Text = "An account with this email already exists."; return; }
            string hash = PasswordHelper.Hash(txtPassword.Text);
            if (!UserRepository.Register(name, email, hash)) { lblError.Text = "An account with this email already exists."; return; }
            RegisteredEmail = email;
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            MessageHelper.DbError(ex);
        }
    }
}
