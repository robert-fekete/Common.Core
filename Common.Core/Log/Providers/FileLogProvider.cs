using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Common.Core.Log.Providers
{
    internal class FileLogProvider : ILogProvider
    {
        public FileLogProvider(string filePath, LogLevel minimumLogLevel)
        {
            FilePath = filePath;
            MinimumLogLevel = minimumLogLevel;
        }

        public LogLevel MinimumLogLevel { get; }

        public string FilePath { get; }

        public async Task LogLineAsync(string line, CancellationToken cancellationToken)
        {
            await File.AppendAllTextAsync(FilePath, line, cancellationToken);
            await File.AppendAllTextAsync(FilePath, Environment.NewLine, cancellationToken);
        }

        public void LogLine(string line)
        {
            File.AppendAllText(FilePath, line);
            File.AppendAllText(FilePath, Environment.NewLine);
        }
    }
}
