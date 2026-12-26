using System;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace SoapJournal.Api.Services;

public interface IEmailService
{
    Task SendEmailAsync(string toEmail, string subject, string htmlBody);
}

public class MailKitEmailService : IEmailService
{
    private EmailConfig config { get; set; } = new EmailConfig();

    public MailKitEmailService()
    {
        var value = Environment.GetEnvironmentVariable("SMTP_USER");
        if (value is not null)
        {
            this.config.User = value;
        }
        value = Environment.GetEnvironmentVariable("SMTP_PASSWORD");
        if (value is not null)
        {
            this.config.Password = value;
        }
        value = Environment.GetEnvironmentVariable("SMTP_HOST");
        if (value is not null)
        {
            this.config.Host = value;
        }
        value = Environment.GetEnvironmentVariable("SMTP_PORT");
        if (value is not null)
        {
            this.config.Port = Convert.ToInt32(value);
        }
        value = Environment.GetEnvironmentVariable("SMTP_SECURE");
        if (value is not null)
        {
            this.config.Secure = value.ToLower().Equals("true");
        }
    }
    public async Task SendEmailAsync(string toEmail, string subject, string htmlBody)
    {
        var email = new MimeMessage();
        email.From.Add(new MailboxAddress(
            "SoapJournal Admin",
            this.config.User
        ));
        email.To.Add(MailboxAddress.Parse(toEmail));
        email.Subject = subject;

        var builder = new BodyBuilder
        {
            HtmlBody = htmlBody,
            TextBody = "Please view this email in an HTML-Compatible Client."
        };
        email.Body = builder.ToMessageBody();

        using var client = new SmtpClient();
        client.CheckCertificateRevocation = false;
        await client.ConnectAsync(config.Host, config.Port, SecureSocketOptions.StartTls);
        await client.AuthenticateAsync(config.User, config.Password);
        await client.SendAsync(email);
        await client.DisconnectAsync(true);
    }
}

public class EmailConfig
{
    public string User { get; set; } = "";
    public string Password { get; set; } = "";
    public string Host { get; set; } = "";
    public int Port { get; set; } = 589;
    public bool Secure { get; set; } = true;
}
