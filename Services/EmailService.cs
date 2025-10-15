using MailKit.Net.Smtp;
using MimeKit;
using System.Threading.Tasks;

namespace HospSanV.Services
{
    public class EmailService
    {
        private readonly string _smtpServer;
        private readonly int _smtpPort;
        private readonly string _senderEmail;
        private readonly string _senderPassword;

        public EmailService(IConfiguration configuration)
        {
            _smtpServer = configuration["SMTP_HOST"];
            _smtpPort = int.Parse(configuration["SMTP_PORT"]);
            _senderEmail = configuration["SMTP_USERNAME"];
            _senderPassword = configuration["SMTP_PASSWORD"];
        }
        
        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Hospital San Vicente", _senderEmail));
            message.To.Add(new MailboxAddress("", toEmail));
            message.Subject = subject;
            
            message.Body = new TextPart("plain")
            {
                Text = body
            };

            using (var client = new SmtpClient())
            {
                await client.ConnectAsync(_smtpServer, _smtpPort, false);
                await client.AuthenticateAsync(_senderEmail, _senderPassword);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
        }
    }
}