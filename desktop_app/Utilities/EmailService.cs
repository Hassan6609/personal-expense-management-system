// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

using System.Net;
using System.Net.Mail;

namespace PersonalExpensesApp.Utilities;

/// <summary>Sends e-mail through SMTP. Settings come from appsettings.json.</summary>
public static class EmailService
{
    private class Config
    {
        public string SmtpHost { get; set; } = "smtp.gmail.com";
        public int SmtpPort { get; set; } = 587;
        public string SmtpUser { get; set; } = "";
        public string SmtpPassword { get; set; } = "";
        public string FromName { get; set; } = "Personal Expenses";
        public bool DemoMode { get; set; }
        public string ReportEmail { get; set; } = "";
    }

    private static Config _config;

    private static Config Load()
    {
        if (_config != null) return _config;
        var c = DbConnection.Configuration;          // same appsettings.json / PEMS_ environment variables as the database
        _config = new Config
        {
            SmtpHost = string.IsNullOrWhiteSpace(c["SmtpHost"]) ? "smtp.gmail.com" : c["SmtpHost"],
            SmtpPort = int.TryParse(c["SmtpPort"], out int port) ? port : 587,
            SmtpUser = c["SmtpUser"] ?? "",
            SmtpPassword = c["SmtpPassword"] ?? "",
            FromName = string.IsNullOrWhiteSpace(c["FromName"]) ? "Personal Expenses" : c["FromName"],
            DemoMode = bool.TryParse(c["DemoMode"], out bool demo) && demo,
            ReportEmail = c["ReportEmail"] ?? ""
        };
        return _config;
    }

    public static bool IsConfigured
    {
        get
        {
            var c = Load();
            return !string.IsNullOrWhiteSpace(c.SmtpUser) && !string.IsNullOrWhiteSpace(c.SmtpPassword)
                   && !c.SmtpUser.Contains("your_") && !c.SmtpPassword.Contains("your_");
        }
    }

    /// <summary>When true (and SMTP is not set up) the reset code is shown on screen instead of e-mailed.</summary>
    public static bool DemoMode => Load().DemoMode;

    /// <summary>E-mail printed on PDF reports. Empty = use the e-mail of the signed-in account.</summary>
    public static string ReportEmail => (Load().ReportEmail ?? "").Trim();

    public static async Task SendAsync(string toEmail, string subject, string body)
    {
        var c = Load();
        using var client = new SmtpClient(c.SmtpHost, c.SmtpPort)
        {
            EnableSsl = true,
            DeliveryMethod = SmtpDeliveryMethod.Network,
            Credentials = new NetworkCredential(c.SmtpUser, c.SmtpPassword.Replace(" ", "")),
            Timeout = 20000
        };
        using var msg = new MailMessage
        {
            From = new MailAddress(c.SmtpUser, c.FromName),
            Subject = subject,
            Body = body,
            IsBodyHtml = false
        };
        msg.To.Add(new MailAddress(toEmail));
        await client.SendMailAsync(msg);
    }
}
