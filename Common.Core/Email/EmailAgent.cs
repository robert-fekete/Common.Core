using Common.Core.Email.Configuration;
using Common.Core.Email.Imap;
using Common.Core.Email.Smtp;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Common.Core.Email
{
    internal class EmailAgent : IEmailAgent
    {
        private readonly EmailConfiguration configuration;

        public EmailAgent(EmailConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public async Task SendMessageAsync(string toAddress, string subject, string content, CancellationToken cancellationToken)
        {
            using (var smtp = new SmtpAgent(configuration))
            {
                await smtp.SendMessageAsync(toAddress, subject, content, false, cancellationToken);
            }
        }

        public async Task SendHtmlMessageAsync(string toAddress, string subject, string content, CancellationToken cancellationToken)
        {
            using (var smtp = new SmtpAgent(configuration))
            {
                await smtp.SendMessageAsync(toAddress, subject, content, true, cancellationToken);
            }
        }

        public async Task<IReadOnlyCollection<EmailMessage>> GetMessagesAsync(CancellationToken cancellationToken)
        {
            var imap = new ImapAgent(configuration);
            return await imap.GetMessagesAsync(cancellationToken);
        }

        public async Task<IReadOnlyCollection<EmailMessage>> GetMessagesAsync(string subjectQuery, CancellationToken cancellationToken)
        {
            var imap = new ImapAgent(configuration);
            return await imap.GetMessagesAsync(subjectQuery, cancellationToken);
        }

        public async Task DeleteMessageAsync(IEnumerable<uint> ids, CancellationToken cancellationToken)
        {
            var imap = new ImapAgent(configuration);
            await imap.DeleteMessageAsync(ids, cancellationToken);
        }
    }
}
