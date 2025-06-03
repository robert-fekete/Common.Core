using Common.Core.Log.Providers.FileRotate;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Common.Core.Log.Providers
{
    internal class FileLogProvider : ILogProvider
    {
        private readonly IRotateStrategy rotateStrategy;

        public FileLogProvider(string filePath, LogLevel minimumLogLevel, IRotateStrategy rotateStrategy)
        {
            FilePath = filePath;
            MinimumLogLevel = minimumLogLevel;
            this.rotateStrategy = rotateStrategy;
        }

        public LogLevel MinimumLogLevel { get; }

        public string FilePath { get; }

        public async Task LogLineAsync(string line, CancellationToken cancellationToken)
        {
            var filePath = rotateStrategy.GetLogPath(FilePath, DateTime.UtcNow);
            await File.AppendAllTextAsync(filePath, line, cancellationToken);
            await File.AppendAllTextAsync(filePath, Environment.NewLine, cancellationToken);
        }

        public void LogLine(string line)
        {
            var filePath = rotateStrategy.GetLogPath(FilePath, DateTime.UtcNow);
            File.AppendAllText(filePath, line);
            File.AppendAllText(filePath, Environment.NewLine);
        }
    }
}
