using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using InvoiceSystem.Services.Interfaces;

namespace InvoiceSystem.Services.Implementations
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;
        public EmailService(IConfiguration config) => _config = config;

        public async Task SendInvoiceEmailAsync(string toEmail, string subject, string htmlBody)
        {
            var host = _config.GetValue<string>("Smtp:Host");
            var port = _config.GetValue<int>("Smtp:Port");
            var user = _config.GetValue<string>("Smtp:User");
            var pass = _config.GetValue<string>("Smtp:Pass");
            var from = _config.GetValue<string>("Smtp:From");
            var fromName = _config.GetValue<string>("Smtp:FromName");

            var msg = new MimeMessage();
            msg.From.Add(new MailboxAddress(fromName, from));
            msg.To.Add(MailboxAddress.Parse(toEmail));
            msg.Subject = subject;
            msg.Body = new TextPart("html") { Text = htmlBody };

            using var client = new SmtpClient();
            await client.ConnectAsync(host, port, SecureSocketOptions.StartTls);
            if (!string.IsNullOrEmpty(user))
            {
                await client.AuthenticateAsync(user, pass);
            }
            await client.SendAsync(msg);
            await client.DisconnectAsync(true);
        }
    }
}
