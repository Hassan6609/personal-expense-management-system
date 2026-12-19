// Personal Expense Management System
// Student: Hassan Arshid  |  Roll No: [Student ID]

using System.Security.Cryptography;

namespace PersonalExpensesApp.Utilities;

public enum StartStatus { Sent, DemoCode, Cooldown, NotConfigured, Failed }
public enum ResetStatus { Ok, InvalidOrExpired, TooManyAttempts }

public class StartResult
{
    public StartStatus Status { get; set; }
    public string Detail { get; set; }
    public int WaitSeconds { get; set; }
}

/// <summary>Rules for the reset code: 10-minute expiry, 60-second resend wait, 5 attempts.</summary>
public static class PasswordResetService
{
    public const int CodeMinutes = 10;
    public const int CooldownSeconds = 60;
    public const int MaxAttempts = 5;

    /// <summary>
    /// Creates a 6-digit code and e-mails it. For an unknown e-mail the answer is the same ("Sent")
    /// so nobody can find out which e-mails are registered.
    /// </summary>
    public static async Task<StartResult> StartAsync(string email)
    {
        bool canEmail = EmailService.IsConfigured;
        if (!canEmail && !EmailService.DemoMode)
            return new StartResult { Status = StartStatus.NotConfigured };

        var user = UserRepository.GetByEmail(email);
        if (user == null) return new StartResult { Status = StartStatus.Sent };

        var existing = PasswordResetRepository.Get(user.UserId);
        if (existing != null)
        {
            decimal passed = (decimal)(DateTime.UtcNow - existing.SentUtc).TotalSeconds;
            if (passed >= 0 && passed < CooldownSeconds)
                return new StartResult { Status = StartStatus.Cooldown, WaitSeconds = (int)Math.Ceiling(CooldownSeconds - passed) };
        }

        string code = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
        DateTime now = DateTime.UtcNow;
        PasswordResetRepository.Save(user.UserId, PasswordHelper.Hash(code), now.AddMinutes(CodeMinutes), now);

        if (!canEmail)
            return new StartResult { Status = StartStatus.DemoCode, Detail = code };

        try
        {
            string body =
                $"Hello {user.FullName},\n\n" +
                $"Your password reset code is: {code}\n\n" +
                $"This code is valid for {CodeMinutes} minutes. If you did not ask for it, you can ignore this e-mail.\n\n" +
                "Personal Expenses Management System";
            await EmailService.SendAsync(user.Email, "Your password reset code", body);
            return new StartResult { Status = StartStatus.Sent };
        }
        catch (Exception ex)
        {
            PasswordResetRepository.Delete(user.UserId);
            return new StartResult { Status = StartStatus.Failed, Detail = ex.Message };
        }
    }

    public static ResetStatus Reset(string email, string code, string newPassword)
    {
        var user = UserRepository.GetByEmail(email);
        if (user == null) return ResetStatus.InvalidOrExpired;

        var rec = PasswordResetRepository.Get(user.UserId);
        if (rec == null) return ResetStatus.InvalidOrExpired;
        if (rec.ExpiresUtc < DateTime.UtcNow)
        {
            PasswordResetRepository.Delete(user.UserId);
            return ResetStatus.InvalidOrExpired;
        }
        if (rec.Attempts >= MaxAttempts)
        {
            PasswordResetRepository.Delete(user.UserId);
            return ResetStatus.TooManyAttempts;
        }

        if (!PasswordHelper.Verify(code, rec.CodeHash))
        {
            PasswordResetRepository.IncrementAttempts(user.UserId);
            if (rec.Attempts + 1 >= MaxAttempts)
            {
                PasswordResetRepository.Delete(user.UserId);
                return ResetStatus.TooManyAttempts;
            }
            return ResetStatus.InvalidOrExpired;
        }

        UserRepository.UpdatePassword(user.UserId, PasswordHelper.Hash(newPassword));
        PasswordResetRepository.Delete(user.UserId);
        return ResetStatus.Ok;
    }
}
