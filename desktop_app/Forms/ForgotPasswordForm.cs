// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

namespace PersonalExpensesApp.Forms;

/// <summary>Resets a password using a 6-digit code (step 1: request, step 2: reset).</summary>
public class ForgotPasswordForm : Form
{
    private readonly Panel step1 = new() { Location = new Point(0, 200), Size = new Size(480, 200), BackColor = Color.White };
    private readonly Panel step2 = new() { Location = new Point(0, 200), Size = new Size(480, 340), BackColor = Color.White, Visible = false };
    private readonly ModernTextBox txtEmail = new() { IconName = "mail", PlaceholderText = "you@example.com" };
    private readonly ModernTextBox txtCode = new() { IconName = "shield", PlaceholderText = "6-digit code", MaxLength = 6 };
    private readonly ModernTextBox txtNew = new() { IconName = "lock", PlaceholderText = "8+ characters, A-Z, 0-9, symbol", UseSystemPasswordChar = true };
    private readonly ModernTextBox txtConfirm = new() { IconName = "lock", PlaceholderText = "Repeat the password", UseSystemPasswordChar = true };
    private readonly Label lblInfo = new() { AutoSize = false };
    private readonly Label lblError = new() { AutoSize = false };
    private readonly Label lblStep = Theme.MakeLabel("STEP 1 OF 2", 8.5f, true, Theme.Accent);
    private readonly RoundedButton btnSend;
    private readonly RoundedButton btnReset;
    private readonly LinkLabel linkResend = new();
    private string email;

    public string ResetEmail { get; private set; }

    public ForgotPasswordForm(string prefillEmail = "")
    {
        Text = "Reset password";
        ClientSize = new Size(480, 680);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false; MinimizeBox = false;
        BackColor = Color.White;
        Font = Theme.Regular(10f);
        Icon = Icons.AppIcon();

        btnSend = Theme.MakeButton("Send Code", Theme.Primary, "mail", 380, 50);
        btnReset = Theme.MakeButton("Reset Password", Theme.Primary, "lock", 380, 50);
        txtEmail.Text = prefillEmail;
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
            IconName = "shield",
            IconColor = "white",
            TileColor = Color.FromArgb(48, 255, 255, 255),
            Size = new Size(50, 50),
            Location = new Point(40, 30)
        };
        var title = Theme.MakeLabel("Reset your password", 17, true, Color.White);
        title.Location = new Point(104, 30);
        var sub = Theme.MakeLabel("We will email you a 6-digit code.", 9.5f, false, Theme.LightText);
        sub.Location = new Point(106, 62);
        header.Controls.AddRange(new Control[] { tile, title, sub });

        lblStep.Location = new Point(52, 134);
        lblInfo.Location = new Point(50, 156);
        lblInfo.Size = new Size(380, 44);
        lblInfo.AutoEllipsis = true;          // a long e-mail can never spill over the controls below
        lblInfo.Font = Theme.Regular(9.5f);
        lblInfo.ForeColor = Theme.TextMuted;
        lblInfo.Text = "Enter the email you registered with.";

        // ----- step 1 -----
        var l1 = Theme.MakeLabel("Email address", 9.5f, true, Theme.Primary);
        l1.Location = new Point(50, 0);
        txtEmail.Location = new Point(50, 24); txtEmail.Size = new Size(380, 48);
        btnSend.Location = new Point(50, 92);
        btnSend.Click += async (s, e) => await RequestCodeAsync(txtEmail.Text.Trim().ToLowerInvariant());
        step1.Controls.AddRange(new Control[] { l1, txtEmail, btnSend });

        // ----- step 2 -----
        var l2 = Theme.MakeLabel("6-digit code", 9.5f, true, Theme.Primary);
        l2.Location = new Point(50, 0);
        txtCode.Location = new Point(50, 24); txtCode.Size = new Size(380, 48);
        txtCode.KeyPress += (s, e) => e.Handled = !char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar);

        var l3 = Theme.MakeLabel("New password", 9.5f, true, Theme.Primary);
        l3.Location = new Point(50, 86);
        txtNew.Location = new Point(50, 110); txtNew.Size = new Size(380, 48);

        var l4 = Theme.MakeLabel("Confirm new password", 9.5f, true, Theme.Primary);
        l4.Location = new Point(50, 172);
        txtConfirm.Location = new Point(50, 196); txtConfirm.Size = new Size(380, 48);

        btnReset.Location = new Point(50, 262);
        btnReset.Click += (s, e) => ResetPassword();

        linkResend.Text = "Didn't get the code? Send again";
        linkResend.AutoSize = true;
        linkResend.Location = new Point(52, 322);
        linkResend.LinkColor = Theme.Accent;
        linkResend.ActiveLinkColor = Theme.Primary;
        linkResend.LinkClicked += async (s, e) => await RequestCodeAsync(email);
        step2.Controls.AddRange(new Control[] { l2, txtCode, l3, txtNew, l4, txtConfirm, btnReset, linkResend });

        lblError.Location = new Point(50, 560);
        lblError.Size = new Size(380, 40);
        lblError.ForeColor = Theme.Danger;
        lblError.Font = Theme.Regular(9.5f);

        var btnCancel = Theme.MakeButton("Back to sign in", Theme.TextMuted, null, 380, 44);
        btnCancel.Location = new Point(50, 606);
        btnCancel.Click += (s, e) => DialogResult = DialogResult.Cancel;

        Controls.AddRange(new Control[] { header, lblStep, lblInfo, step1, step2, lblError, btnCancel });
        AcceptButton = btnSend;
        CancelButton = btnCancel;
        DialogLayout.MakeScrollable(this, header, lblError, btnCancel);   // buttons always visible
    }

    private void SetBusy(bool busy)
    {
        btnSend.Enabled = !busy;
        btnSend.Text = busy ? "Sending..." : "Send Code";
        linkResend.Enabled = !busy;
        UseWaitCursor = busy;
    }

    private void ShowStep2(string em)
    {
        email = em;
        step1.Visible = false;
        step2.Visible = true;
        lblStep.Text = "STEP 2 OF 2";
        lblInfo.Text = $"We sent a 6-digit code to {em}. It is valid for {PasswordResetService.CodeMinutes} minutes.";
        AcceptButton = btnReset;
        txtCode.Focus();
    }

    private void ShowStep1()
    {
        step2.Visible = false;
        step1.Visible = true;
        lblStep.Text = "STEP 1 OF 2";
        lblInfo.Text = "Enter the email you registered with.";
        AcceptButton = btnSend;
    }

    private async Task RequestCodeAsync(string em)
    {
        lblError.Text = "";
        if (!ValidationHelper.IsValidEmail(em)) { lblError.Text = "Please enter a valid email address."; return; }

        SetBusy(true);
        try
        {
            var r = await PasswordResetService.StartAsync(em);
            switch (r.Status)
            {
                case StartStatus.NotConfigured:
                    lblError.Text = "Email sending is not set up yet. Fill the Smtp settings in appsettings.json.";
                    return;
                case StartStatus.Failed:
                    lblError.Text = "Could not send the email. Check SmtpUser / SmtpPassword in appsettings.json (Gmail needs an App Password).";
                    System.Diagnostics.Debug.WriteLine("SMTP error: " + r.Detail);
                    return;
                case StartStatus.Cooldown:
                    ShowStep2(em);
                    lblError.Text = $"A code was sent a moment ago. Check your inbox, or wait {r.WaitSeconds} seconds to send again.";
                    return;
                case StartStatus.DemoCode:
                    MessageHelper.Info($"DEMO MODE\n\nYour reset code is: {r.Detail}\n\n(When email is set up, this code is sent to the inbox instead.)");
                    break;
            }
            ShowStep2(em);
        }
        catch (Exception ex) { MessageHelper.DbError(ex); }
        finally { SetBusy(false); }
    }

    private void ResetPassword()
    {
        lblError.Text = "";
        string code = txtCode.Text.Trim();
        if (code.Length != 6 || !code.All(char.IsDigit)) { lblError.Text = "Enter the 6-digit code from the email."; return; }
        if (!ValidationHelper.IsStrongPassword(txtNew.Text, out string pwMessage)) { lblError.Text = pwMessage; return; }
        if (txtNew.Text != txtConfirm.Text) { lblError.Text = "Passwords do not match."; return; }

        try
        {
            switch (PasswordResetService.Reset(email, code, txtNew.Text))
            {
                case ResetStatus.Ok:
                    ResetEmail = email;
                    DialogResult = DialogResult.OK;
                    break;
                case ResetStatus.TooManyAttempts:
                    lblError.Text = "Too many wrong attempts. Please ask for a new code.";
                    txtCode.Clear();
                    ShowStep1();
                    break;
                default:
                    lblError.Text = "The code is wrong or has expired.";
                    break;
            }
        }
        catch (Exception ex) { MessageHelper.DbError(ex); }
    }
}
