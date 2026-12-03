namespace Projectboard.Application.Interfaces
{
    // Fire-and-forget notification email. Kept synchronous to match the rest of the
    // CQS handlers (no async anywhere else in this layer). The Infrastructure
    // implementation decides how (or whether) the email actually leaves the server.
    public interface IEmailSender
    {
        void Send(string toEmail, string toName, string subject, string body);
    }
}
