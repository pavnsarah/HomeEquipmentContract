using HomeEquipmentContract.Models;
using HomeEquipmentContract.Services.Interfaces;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;

namespace HomeEquipmentContract.Services.Email
{
    public class DirectSendEmailService : IEmailService
    {
        private readonly DirectSendSettings _settings;

        public DirectSendEmailService(IOptions<DirectSendSettings> options)
        {
            _settings = options.Value;
        }

        public async Task SendEmailWithAttachmentAsync(
            string toEmail,
            string subject,
            string body,
            string attachmentPath)
        {
            var message = new MimeMessage();

            message.From.Add(new MailboxAddress(_settings.FromName, _settings.FromEmail));
            message.To.Add(MailboxAddress.Parse(toEmail)); // internal recipients only
            message.Subject = subject;

            var builder = new BodyBuilder
            {
                TextBody = body
            };

            if (File.Exists(attachmentPath))
                builder.Attachments.Add(attachmentPath);

            message.Body = builder.ToMessageBody();

            using var client = new SmtpClient();

            // Direct Send = MX endpoint, port 25, no authentication
            await client.ConnectAsync(
                _settings.SmtpHost,
                _settings.SmtpPort,
                SecureSocketOptions.StartTlsWhenAvailable);

            // DO NOT call AuthenticateAsync(...) for Direct Send
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
    }
}