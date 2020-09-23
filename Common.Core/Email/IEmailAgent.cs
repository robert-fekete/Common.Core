using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Common.Core.Email
{
    public interface IEmailAgent
    {
        Task<IReadOnlyCollection<EmailMessage>> GetMessagesAsync(CancellationToken cancellationToken);
        Task SendHtmlMessageAsync(string toAddress, string subject, string content);
        Task SendMessageAsync(string toAddress, string subject, string content);
        Task DeleteMessageAsync(IEnumerable<uint> ids, CancellationToken cancellationToken);
        Task<IReadOnlyCollection<EmailMessage>> GetMessagesAsync(string subjectQuery, CancellationToken cancellationToken);
    }
}
