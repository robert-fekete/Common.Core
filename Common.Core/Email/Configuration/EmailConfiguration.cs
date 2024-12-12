using Common.Core.Extensions;
using System.IO;

namespace Common.Core.Email.Configuration
{
    public class EmailConfiguration
    {
        private string password = string.Empty;
        public string? FromAddress { get; set; }
        public string? PasswordLocation { get; set; }
        public string? SenderName { get; set; }
        public string? SmtpHost { get; set; }
        public int SmtpPort { get; set; }
        public string? ImapHost { get; set; }
        public int ImapPort { get; set; }

        public string GetPassword()
        {
            if (string.IsNullOrEmpty(password))
            {
                if (PasswordLocation is null)
                {
                    throw new InvalidDataException($"Email config is invalid. {nameof(PasswordLocation)} is null");
                }

                if (Path.IsPathRooted(PasswordLocation))
                {
                    password = File.ReadAllText(PasswordLocation);
                }
                else
                {
                    var secretLocation = PathExtensions.ResolveRelativePathToAssemblyLocation(PasswordLocation);
                    password = File.ReadAllText(secretLocation);
                }
            }

            return password;
        }
    }
}
