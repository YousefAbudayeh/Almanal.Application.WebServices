using Almanal.Application.Common.Infrastructure;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Net.Mail;

namespace Almanal.Application.Infrastructure;

internal sealed class EmailService : IEmailService
{
    private readonly SmtpSettings smtpSettings;
    private readonly ILogger<EmailService> logger;

    public EmailService(SmtpSettings smtpSettings, ILogger<EmailService> logger)
    {
        this.smtpSettings = smtpSettings;
        this.logger = logger;
    }

    public async Task SendAsync(EmailContent emailContent)
    {
        try
        {
            var client = new SmtpClient(this.smtpSettings.Server)
            {
                Port = this.smtpSettings.Port,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(this.smtpSettings.From, this.smtpSettings.Password),
                DeliveryMethod = SmtpDeliveryMethod.Network,
                EnableSsl = true,
            };

            var message = new MailMessage(this.smtpSettings.From, emailContent.To);
            message.IsBodyHtml = true;
            message.Subject = emailContent.Subject;
            message.Body = emailContent.Body;

            await client.SendMailAsync(message);
        }
        catch (Exception e)
        {
            this.logger.LogError(e, $"{e.Message} - To:{emailContent.To}");
            throw;
        }
    }

    public void SendEnqueue(EmailContent emailContent)
    {
        this.SendAsync(emailContent);
    }
}