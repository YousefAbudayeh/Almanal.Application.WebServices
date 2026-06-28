namespace Almanal.Application.Common.Infrastructure;

public interface IEmailService
{
    Task SendAsync(EmailContent emailContent);

    void SendEnqueue(EmailContent emailContent);
}