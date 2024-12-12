using Common.Core.Email.Configuration;
using MailKit;
using MailKit.Net.Imap;
using MailKit.Search;
using MailKit.Security;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Common.Core.Email.Imap
{
	class ImapAgent
	{
		private readonly EmailConfiguration configuration;

		public ImapAgent(EmailConfiguration configuration)
		{
			this.configuration = configuration;
		}

		public async Task<IReadOnlyCollection<EmailMessage>> GetMessagesAsync(CancellationToken cancellationToken)
		{
			return await GetMessagesWithQueryAsync(SearchQuery.All, cancellationToken);
		}

		public async Task<IReadOnlyCollection<EmailMessage>> GetMessagesAsync(string subjectQuery, CancellationToken cancellationToken)
		{
			var query = SearchQuery.SubjectContains(subjectQuery);
			return await GetMessagesWithQueryAsync(query, cancellationToken);
		}

		private async Task<IReadOnlyCollection<EmailMessage>> GetMessagesWithQueryAsync(SearchQuery query, CancellationToken cancellationToken)
		{
			using (var client = new ImapClient())
			{
				try
				{
					await client.ConnectAsync(configuration.ImapHost, configuration.ImapPort, SecureSocketOptions.SslOnConnect, cancellationToken);

					await client.AuthenticateAsync(configuration.FromAddress, configuration.GetPassword(), cancellationToken);

					await client.Inbox.OpenAsync(FolderAccess.ReadOnly, cancellationToken);

					var uids = await client.Inbox.SearchAsync(query, cancellationToken);

					var messages = new List<EmailMessage>();
					foreach (var uid in uids)
					{
						var message = await client.Inbox.GetMessageAsync(uid, cancellationToken);
						messages.Add(new EmailMessage(uid.Id, message.Subject, message.Date.LocalDateTime, message.TextBody, message.HtmlBody));
					}

					return messages;
				}
				finally
				{
					await client.DisconnectAsync(true, cancellationToken);
				}
			}
		}

		public async Task DeleteMessageAsync(IEnumerable<uint> ids, CancellationToken cancellationToken)
		{
			using (var client = new ImapClient())
			{
				try
				{
					await client.ConnectAsync(configuration.ImapHost, configuration.ImapPort, SecureSocketOptions.SslOnConnect, cancellationToken);

					await client.AuthenticateAsync(configuration.FromAddress, configuration.GetPassword(), cancellationToken);

					await client.Inbox.OpenAsync(FolderAccess.ReadWrite, cancellationToken);

					var uids = ids.Select(id => new UniqueId(id)).ToArray();
					await client.Inbox.AddFlagsAsync(uids, MessageFlags.Deleted, true, cancellationToken);
					await client.Inbox.ExpungeAsync(uids, cancellationToken);
				}
				finally
				{
					await client.DisconnectAsync(true, cancellationToken);
				}
			}
		}
	}
}
