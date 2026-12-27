namespace UMS.Services;

public class EmailBackgroundService( EmailQueue queue, IServiceScopeFactory scopeFactory, ILogger<EmailBackgroundService> logger) : BackgroundService
{
    private readonly EmailQueue _queue = queue;
    private readonly IServiceScopeFactory _scopeFactory = scopeFactory;
    private readonly ILogger<EmailBackgroundService> _logger = logger;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var job in _queue.DequeueAllAsync(stoppingToken))
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var emailSender = scope.ServiceProvider.GetRequiredService<IEmailSender>();

                await emailSender.SendVerificationEmailAsync(
                    job.ToEmail,
                    job.UserName,
                    job.VerifyUrl,
                    stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send verification email to {Email}", job.ToEmail);
            }
        }
    }
}