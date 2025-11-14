using System;
using System.Threading.Tasks;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MimeKit.Text;

namespace ManagerClasses
{
    public class EmailManager
    {
        private readonly string _smtpServer;
        private readonly int _smtpPort;
        private readonly string _senderName;
        private readonly string _senderAddress;

        public EmailManager(string smtpServer, int smtpPort, string senderName, string senderAddress)
        {
            _smtpServer = smtpServer ?? throw new ArgumentNullException(nameof(smtpServer));
            _smtpPort = smtpPort;
            _senderName = senderName ?? throw new ArgumentNullException(nameof(senderName));
            _senderAddress = senderAddress ?? throw new ArgumentNullException(nameof(senderAddress));
        }

        public async Task<bool> SendEmailAsync(string recipient, string subject, string body)
        {
            if (string.IsNullOrWhiteSpace(recipient)) throw new ArgumentException("Recipient cannot be null or empty.", nameof(recipient));
            if (string.IsNullOrWhiteSpace(subject)) throw new ArgumentException("Subject cannot be null or empty.", nameof(subject));
            if (string.IsNullOrWhiteSpace(body)) throw new ArgumentException("Body cannot be null or empty.", nameof(body));

            var email = new MimeMessage
            {
                Sender = new MailboxAddress(_senderName, _senderAddress),
                Subject = subject,
                Body = new TextPart(TextFormat.Html) { Text = body }
            };

            email.To.Add(MailboxAddress.Parse(recipient));

            try
            {
                using (var smtpClient = new SmtpClient())
                {
                    smtpClient.ServerCertificateValidationCallback = (s, c, h, e) => true;
                    await smtpClient.ConnectAsync(_smtpServer, _smtpPort, SecureSocketOptions.None);
                    // await smtpClient.AuthenticateAsync("i529670@student.fontys.nl", "IcoEGotin27082004!");
                    await smtpClient.SendAsync(email);
                    await smtpClient.DisconnectAsync(true);
                }
                return true;
            }
            catch (Exception ex)
            {
                // Log the exception or handle it as needed
                Console.WriteLine($"Email sending failed: {ex.Message}");
                return false;
            }
        }
    }
}
