namespace Common.Core.Email
{
    public class EmailMessage
    {
        public EmailMessage(uint id, string subject, string textBody, string htmlBody)
        {
            Id = id;
            Subject = subject;
            TextBody = textBody;
            HtmlBody = htmlBody;
        }

        public uint Id { get; }
        public string Subject { get; }
        public string TextBody { get; }
        public string HtmlBody { get; }
    }
}
