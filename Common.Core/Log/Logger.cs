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
        private const string MULTI_THREAD_LINE_TEMPLATE = "{0:MM/dd/yy HH:mm:ss}    [{1, -7}]    [{2}:{3}] {4}";
        private readonly IEnumerable<ILogProvider> logProviders;
        private readonly LogLevel lowestLevel;

        public Logger(IEnumerable<ILogProvider> logProviders)
        {
            this.logProviders = logProviders;
            lowestLevel = logProviders.Min(p => p.MinimumLogLevel);
            LogFilePaths();
        }

        private bool IsThreadIdNeeded => logProviders.Any(p => p.IsThreadIdNeeded);

        // Sync implementations
        void ILogger.LogTrace(string message)
        {
            LogMessage(message, LogLevel.Trace);
        }

        void ILogger.LogTrace(string message, Exception ex)
        {
            LogException(message, ex, LogLevel.Trace);
        }

        void ILogger.LogDebug(string message)
        {
            LogMessage(message, LogLevel.Debug);
        }

        void ILogger.LogDebug(string message, Exception ex)
        {
            LogException(message, ex, LogLevel.Debug);
        }

        void ILogger.LogInfo(string message)
        {
            LogMessage(message, LogLevel.Info);
        }

        void ILogger.LogInfo(string message, Exception ex)
        {
            LogException(message, ex, LogLevel.Info);
        }

        void ILogger.LogWarning(string message)
        {
            LogMessage(message, LogLevel.Warning);
        }

        void ILogger.LogWarning(string message, Exception ex)
        {
            LogException(message, ex, LogLevel.Warning);
        }

        void ILogger.LogError(string message)
        {
            LogMessage(message, LogLevel.Error);
        }
        void ILogger.LogError(string message, Exception ex)
        {
            LogException(message, ex, LogLevel.Error);
        }

        // Async implementation
        async Task ILogger.LogTraceAsync(string message, CancellationToken cancellationToken)
        {
            await LogMessageAsync(message, LogLevel.Trace, cancellationToken);
        }

        async Task ILogger.LogTraceAsync(string message, Exception ex, CancellationToken cancellationToken)
        {
            await LogExceptionAsync(message, ex, LogLevel.Trace, cancellationToken);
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


        // Sync implementation
        private void LogMessage(string message, LogLevel logLevel)
        {
            if (logLevel < lowestLevel)
            {
                return;
            }

            var timeStamp = DateTime.UtcNow;
            LogLine(message, logLevel, timeStamp);
        }

        private void LogException(string message, Exception ex, LogLevel logLevel)
        {
            if (logLevel < lowestLevel)
            {
                return;
            }

            var timeStamp = DateTime.UtcNow;
            LogLine(message, logLevel, timeStamp);
            LogLine($"[{ex.GetType()}] {ex.Message}", logLevel, timeStamp);
            if (ex.StackTrace != null)
            {
                LogLine(ex.StackTrace, logLevel, timeStamp);
            }
        }

        private void LogLine(string message, LogLevel logLevel, DateTime timeStamp)
        {
            var line = FormatLine(timeStamp, logLevel, message);

            foreach (var logProvider in logProviders)
            {
                if ((int)logProvider.MinimumLogLevel <= (int)logLevel)
                {
                    logProvider.LogLine(line);
                }
            }
        }

        // Async implementation
        // This is the exact duplicate, but I am not sure how to re-use code between sync and async flow #scrappy
        private async Task LogMessageAsync(string message, LogLevel logLevel, CancellationToken cancellationToken)
        {
            if (logLevel < lowestLevel)
            {
                return;
            }

            var timeStamp = DateTime.UtcNow;
            await LogLineAsync(message, logLevel, timeStamp, cancellationToken);
        }

        private async Task LogExceptionAsync(string message, Exception ex, LogLevel logLevel, CancellationToken cancellationToken)
        {
            if (logLevel < lowestLevel)
            {
                return;
            }

            var timeStamp = DateTime.UtcNow;
            await LogLineAsync(message, logLevel, timeStamp, cancellationToken);
            await LogLineAsync($"[{ex.GetType()}] {ex.Message}", logLevel, timeStamp, cancellationToken);
            if (ex.StackTrace != null)
            {
                await LogLineAsync(ex.StackTrace, logLevel, timeStamp, cancellationToken);
            }
        }

        private async Task LogLineAsync(string message, LogLevel logLevel, DateTime timeStamp, CancellationToken cancellationToken)
        {
            var line = FormatLine(timeStamp, logLevel, message);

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
            foreach (var provider in fileProviders)
            {
                LogMessage($"Using log file: {provider.FilePath}", LogLevel.Trace);
            }
        }

        private string FormatLine(DateTime timestamp, LogLevel logLevel, string message)
        {
            if (IsThreadIdNeeded)
            {
                return string.Format(MULTI_THREAD_LINE_TEMPLATE, timestamp, logLevel, Thread.CurrentThread.Name, Thread.CurrentThread.ManagedThreadId, message);
            }
            else
            {
                return string.Format(LINE_TEMPLATE, timestamp, logLevel, message);
            }
        }
    }
}
