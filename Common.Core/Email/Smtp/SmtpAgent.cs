using Common.Core.Email.Configuration;
using System;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Common.Core.Email.Smtp
{
    internal class SmtpAgent : IDisposable
    {
        private readonly SmtpClient client;
        private readonly MailAddress fromAddress;

        public SmtpAgent(EmailConfiguration configuration)
        {
            client = new SmtpClient(configuration.SmtpHost, configuration.SmtpPort)
            {
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(configuration.FromAddress, configuration.GetPassword())
            };
            fromAddress = new MailAddress(configuration.FromAddress, configuration.SenderName);
        }

        internal async Task SendMessageAsync(string toAddress, string subject, string content, bool isBodyHtml, CancellationToken cancellationToken)
        {
            using (var message = CreateMessage(toAddress, subject, content, isBodyHtml))
            {
                await client.SendMailAsync(message,  cancellationToken);
            }
        }

        private MailMessage CreateMessage(string toAddress, string subject, string content, bool isBodyHtml)
        {
            return new MailMessage(fromAddress.Address, toAddress, subject, content)
            {
                IsBodyHtml = isBodyHtml,
                BodyEncoding = Encoding.UTF8,
                From = fromAddress
            };
        }

        public void Dispose()
        {
            client?.Dispose();
        }
    }
}
