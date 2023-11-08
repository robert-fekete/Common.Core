using Common.Primitives.Log;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Common.Core.Log.Providers
{
    class LoggerModel : ILogProvider, ILoggerModel
    {
        public LoggerModel(string? filePath, LogLevel minimumLogLevel)
        {
            MinimumLogLevel = minimumLogLevel;
            FilePath = filePath;
        }

        public LogLevel MinimumLogLevel { get; }
        public string? FilePath { get; }
        public List<string> LogMessages { get; } = new List<string>();
        public Task LogLineAsync(string line, CancellationToken cancellationToken)
        {
            LogLine(line);
            return Task.CompletedTask;
        }

        public void LogLine(string line)
        {
            LogMessages.Add(line);
        }
    }
}
