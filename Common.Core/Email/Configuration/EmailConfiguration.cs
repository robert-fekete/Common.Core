namespace Common.Core.Email.Configuration
{
    public class EmailConfiguration
    {
        public string? FromAddress { get; set; }
        public string? Password { get; set; }
        public string? SenderName { get; set; }
        public string? SmtpHost { get; set; }
        public int SmtpPort { get; set; }
        public string? ImapHost { get; set; }
        public int ImapPort { get; set; }
    }
}
