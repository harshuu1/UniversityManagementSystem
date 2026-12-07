using Entities.Models.Services;
using Interfaces;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;

namespace Services;

public class EmailService(IOptions<SmtpSettings> smtpOptions) : IEmailService
{
    private readonly SmtpSettings _smtp = smtpOptions.Value
        ?? throw new ArgumentNullException(nameof(smtpOptions), "MailSettings missing in configuration.");

    public async Task SendOtpAsync(string toEmail, string userName, string otp)
    {
        if (string.IsNullOrWhiteSpace(_smtp.Mail))
            throw new ApplicationException("MailSettings:Mail is not configured.");
        if (string.IsNullOrWhiteSpace(_smtp.Host))
            throw new ApplicationException("MailSettings:Host is not configured.");
        if (string.IsNullOrWhiteSpace(_smtp.Password))
            throw new ApplicationException("MailSettings:Password is not configured.");

        using var message = new MailMessage();
        message.From = new MailAddress(_smtp.Mail);
        message.To.Add(new MailAddress(toEmail));
        message.Subject = "Your OTP Verification Code";
        message.Body = GetOtpTemplate(userName, otp);
        message.IsBodyHtml = true;

        using var client = new SmtpClient(_smtp.Host, _smtp.Port)
        {
            Credentials = new NetworkCredential(_smtp.Mail, _smtp.Password),
            EnableSsl = true,
            UseDefaultCredentials = false
        };

        await client.SendMailAsync(message);
    }

    private static string GetOtpTemplate(string name, string otp) => $@"
<!DOCTYPE html>
<html>
<body style='font-family:Arial;background:#f4f6f8;padding:20px'>
<div style='max-width:600px;margin:auto;background:white;padding:25px;border-radius:8px'>
<h2 style='text-align:center;color:#1e3a8a'>🔐 OTP Verification</h2>
<p>Hello <b>{name}</b>,</p>
<p>Your verification code is:</p>
<div style='text-align:center;margin:30px 0'>
<span style='font-size:28px;font-weight:bold;letter-spacing:4px;
background:#eef2ff;padding:12px 25px;border-radius:5px'>{otp}</span>
</div>
<p>This code is valid for 5 minutes.</p>
<p>If you did not request this, please ignore.</p>
<hr/>
<p style='font-size:12px;color:gray;text-align:center'>© 2026 Client Admin</p>
</div>
</body>
</html>";
}