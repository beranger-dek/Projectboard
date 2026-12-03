using Microsoft.Extensions.Logging;
using Projectboard.Application.Interfaces;

namespace Projectboard.Infrastructure.Notifications
{
    // Development/demo stand-in for a real email provider (SendGrid, SMTP, etc.).
    // Instead of actually sending anything, it logs what *would* have been sent,
    // so the notification feature can be exercised end-to-end without wiring up
    // real credentials. Swap the DI registration in Program.cs for a real
    // IEmailSender implementation when this goes to production.
    public class ConsoleEmailSender : IEmailSender
    {
        private readonly ILogger<ConsoleEmailSender> _logger;

        public ConsoleEmailSender(ILogger<ConsoleEmailSender> logger)
        {
            _logger = logger;
        }

        public void Send(string toEmail, string toName, string subject, string body)
        {
            _logger.LogInformation(
                "[email:dev] To: {ToName} <{ToEmail}> | Subject: {Subject}\n{Body}",
                toName, toEmail, subject, body);
        }
    }
}
