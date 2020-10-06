using System;

namespace Common.Core.Email
{
    public class EmailMessage
    {
        public EmailMessage(uint id, string subject, DateTime localDateTime, string textBody, string htmlBody)
        {
            Id = id;
            Subject = subject;
            TimeStamp = localDateTime;
            TextBody = textBody;
            HtmlBody = htmlBody;
        }

        public uint Id { get; }
        public string Subject { get; }
        public DateTime TimeStamp { get; }
        public string TextBody { get; }
        public string HtmlBody { get; }
    }
}
