using Common.Core.Email.Configuration;
using MailKit.Net.Pop3;
using MailKit.Security;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Common.Core.Email.Pop
{
	class PopAgent
    {
		private readonly EmailConfiguration configuration;

		public PopAgent(EmailConfiguration configuration)
		{
			this.configuration = configuration;
		}

		public async Task<IReadOnlyCollection<EmailMessage>> GetMessagesAsync(CancellationToken cancellationToken)
		{
			using (var client = new Pop3Client())
			{
				try
				{
					await client.ConnectAsync(configuration.ImapHost, configuration.ImapPort, SecureSocketOptions.SslOnConnect, cancellationToken);

					await client.AuthenticateAsync(configuration.FromAddress, configuration.Password, cancellationToken);

					var messages = new List<EmailMessage>();
					var count = await client.GetMessageCountAsync(cancellationToken);
					for (int i = 0; i < count; i++)
					{
						var message = await client.GetMessageAsync(i, cancellationToken);
						if (message.From.Mailboxes.Any(a => a.Address == configuration.FromAddress))
						{
							// Sent item
							await client.DeleteMessageAsync(i, cancellationToken);
							continue;
						}
						//messages.Add(new EmailMessage(i, message.Subject, message.HtmlBody));
					}

					return messages;
				}
				finally
				{
					await client.DisconnectAsync(true, cancellationToken);
				}
			}
		}
	}
}
