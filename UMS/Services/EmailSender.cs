namespace UMS.Services;

public interface IEmailSender
{
    Task SendVerificationEmailAsync(
        string toEmail,
        string userName,
        string verifyUrl,
        CancellationToken cancellationToken = default);
}