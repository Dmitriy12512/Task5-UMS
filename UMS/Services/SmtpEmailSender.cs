using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace UMS.Services;

public class SmtpEmailSender(IOptions<SmtpSettings> settings) : IEmailSender
{
    private readonly SmtpSettings _settings = settings.Value;

    public async Task SendVerificationEmailAsync( string toEmail, string userName, string verifyUrl, CancellationToken cancellationToken = default)
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_settings.FromName, _settings.FromEmail));
        message.To.Add(new MailboxAddress(userName, toEmail));
        message.Subject = "Verify your email address";

        var bodyBuilder = new BodyBuilder
        {
            TextBody = $"""
                Hi {userName},

                Please verify your email address by opening the link below:
                {verifyUrl}

                If you did not create an account, you can ignore this email.
                """,
            HtmlBody = $"""
                <p>Hi {System.Net.WebUtility.HtmlEncode(userName)},</p>
                <p>Please verify your email address by clicking the link below:</p>
                <p><a href="{System.Net.WebUtility.HtmlEncode(verifyUrl)}">Verify Email</a></p>
                <p>If you did not create an account, you can ignore this email.</p>
                """
        };

        message.Body = bodyBuilder.ToMessageBody();

        var socketOptions = _settings.Port == 465
            ? SecureSocketOptions.SslOnConnect
            : SecureSocketOptions.StartTls;

        using var client = new SmtpClient();
        await client.ConnectAsync(_settings.Host, _settings.Port, socketOptions, cancellationToken);

        if (!string.IsNullOrWhiteSpace(_settings.Username))
        {
            await client.AuthenticateAsync(_settings.Username, _settings.Password, cancellationToken);
        }

        await client.SendAsync(message, cancellationToken);
        await client.DisconnectAsync(true, cancellationToken);
    }
}