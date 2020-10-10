using Common.Core.Log.Providers;
using Common.Primitives.Log;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Common.Core.Log
{
    internal class Logger : ILogger
    {
        private const string LINE_TEMPLATE = "{0:MM/dd/yy HH:mm:ss}    [{1, -7}]    {2}";
        private readonly IEnumerable<ILogProvider> logProviders;

        public Logger(IEnumerable<ILogProvider> logProviders)
        {
            this.logProviders = logProviders;
            LogFilePaths();
        }

        async Task ILogger.LogDebugAsync(string message, CancellationToken cancellationToken)
        {
            await LogMessageAsync(message, LogLevel.Debug, cancellationToken);
        }

        async Task ILogger.LogDebugAsync(string message, Exception ex, CancellationToken cancellationToken)
        {
            await LogExceptionAsync(message, ex, LogLevel.Debug, cancellationToken);
        }

        async Task ILogger.LogInfoAsync(string message, CancellationToken cancellationToken)
        {
            await LogMessageAsync(message, LogLevel.Info, cancellationToken);
        }

        async Task ILogger.LogInfoAsync(string message, Exception ex, CancellationToken cancellationToken)
        {
            await LogExceptionAsync(message, ex, LogLevel.Info, cancellationToken);
        }

        async Task ILogger.LogWarningAsync(string message, CancellationToken cancellationToken)
        {
            await LogMessageAsync(message, LogLevel.Warning, cancellationToken);
        }

        async Task ILogger.LogWarningAsync(string message, Exception ex, CancellationToken cancellationToken)
        {
            await LogExceptionAsync(message, ex, LogLevel.Warning, cancellationToken);
        }

        async Task ILogger.LogErrorAsync(string message, CancellationToken cancellationToken)
        {
            await LogMessageAsync(message, LogLevel.Error, cancellationToken);
        }

        async Task ILogger.LogErrorAsync(string message, Exception ex, CancellationToken cancellationToken)
        {
            await LogExceptionAsync(message, ex, LogLevel.Error, cancellationToken);
        }

        private async Task LogMessageAsync(string message, LogLevel logLevel, CancellationToken cancellationToken)
        {
            var timeStamp = DateTime.Now;
            await LogLineAsync(message, logLevel, timeStamp, cancellationToken);
        }

        private async Task LogExceptionAsync(string message, Exception ex, LogLevel logLevel, CancellationToken cancellationToken)
        {
            var timeStamp = DateTime.Now;
            await LogLineAsync(message, logLevel, timeStamp, cancellationToken);
            await LogLineAsync(ex.Message, logLevel, timeStamp, cancellationToken);
            if (ex.StackTrace != null)
            {
                await LogLineAsync(ex.StackTrace, logLevel, timeStamp, cancellationToken);
            }
        }

        private async Task LogLineAsync(string message, LogLevel logLevel, DateTime timeStamp, CancellationToken cancellationToken)
        {
            var line = string.Format(LINE_TEMPLATE, timeStamp, logLevel, message);

            foreach(var logProvider in logProviders)
            {
                if ((int)logProvider.MinimumLogLevel <= (int)logLevel)
                {
                    await logProvider.LogLineAsync(line, cancellationToken);
                }
            }
        }

        private void LogFilePaths()
        {
            var fileProviders = logProviders.Where(p => p is FileLogProvider).Cast<FileLogProvider>();
            using (var tokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(10)))
            {
                foreach (var provider in fileProviders)
                {
                    ((ILogger)this).LogDebugAsync($"Log file: {provider.FilePath}", tokenSource.Token);
                }
            }
        }
    }
}
