using System.Threading.Channels;

namespace UMS.Services;

public record EmailJob(string ToEmail, string UserName, string VerifyUrl);

public class EmailQueue
{
    private readonly Channel<EmailJob> _channel = Channel.CreateUnbounded<EmailJob>();

    public void Enqueue(EmailJob job)
    {
        _channel.Writer.TryWrite(job);
    }

    public IAsyncEnumerable<EmailJob> DequeueAllAsync(CancellationToken cancellationToken)
    {
        return _channel.Reader.ReadAllAsync(cancellationToken);
    }
}