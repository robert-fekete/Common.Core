using Common.Core.Log.Configuration;
using Common.Core.Log.Providers;
using Common.Primitives.Log;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace Common.Core.Log
{
    internal class DispatchingLogger : IDispatchingLogger
    {
        private readonly DispatcherConfiguration config;
        private readonly LogProviderFactory factory;
        private readonly ILogger commonLogger;

        private readonly Dictionary<string, ILogger> loggers = new();

        public DispatchingLogger(DispatcherConfiguration config, LogProviderFactory factory, ILogger logger)
        {
            this.config = config;
            this.factory = factory;
            this.commonLogger = logger;
        }

        public void LogDebug(string message, string target)
        {
            if (!config.IgnoresCommonLogger)
            {
                commonLogger.LogDebug(message);
            }

            var targetLogger = GetTargetLogger(target);
            targetLogger.LogDebug(message);
        }

        public void LogDebug(string message, Exception ex, string target)
        {
            if (!config.IgnoresCommonLogger)
            {
                commonLogger.LogDebug(message, ex);
            }

            var targetLogger = GetTargetLogger(target);
            targetLogger.LogDebug(message, ex);
        }

        public async Task LogDebugAsync(string message, string target, CancellationToken cancellationToken)
        {
            if (!config.IgnoresCommonLogger)
            {
                await commonLogger.LogDebugAsync(message, cancellationToken);
            }

            var targetLogger = GetTargetLogger(target);
            await targetLogger.LogDebugAsync(message, cancellationToken);
        }

        public async Task LogDebugAsync(string message, Exception ex, string target, CancellationToken cancellationToken)
        {
            if (!config.IgnoresCommonLogger)
            {
                await commonLogger.LogDebugAsync(message, ex, cancellationToken);
            }

            var targetLogger = GetTargetLogger(target);
            await targetLogger.LogDebugAsync(message, ex, cancellationToken);
        }

        public void LogError(string message, string target)
        {
            if (!config.IgnoresCommonLogger)
            {
                commonLogger.LogError(message);
            }

            var targetLogger = GetTargetLogger(target);
            targetLogger.LogError(message);
        }

        public void LogError(string message, Exception ex, string target)
        {
            if (!config.IgnoresCommonLogger)
            {
                commonLogger.LogError(message, ex);
            }

            var targetLogger = GetTargetLogger(target);
            targetLogger.LogError(message, ex);
        }

        public async Task LogErrorAsync(string message, string target, CancellationToken cancellationToken)
        {
            if (!config.IgnoresCommonLogger)
            {
                await commonLogger.LogErrorAsync(message, cancellationToken);
            }

            var targetLogger = GetTargetLogger(target);
            await targetLogger.LogErrorAsync(message, cancellationToken);
        }

        public async Task LogErrorAsync(string message, Exception ex, string target, CancellationToken cancellationToken)
        {
            if (!config.IgnoresCommonLogger)
            {
                await commonLogger.LogErrorAsync(message, ex, cancellationToken);
            }

            var targetLogger = GetTargetLogger(target);
            await targetLogger.LogErrorAsync(message, ex, cancellationToken);
        }

        public void LogInfo(string message, string target)
        {
            if (!config.IgnoresCommonLogger)
            {
                commonLogger.LogInfo(message);
            }

            var targetLogger = GetTargetLogger(target);
            targetLogger.LogInfo(message);
        }

        public void LogInfo(string message, Exception ex, string target)
        {
            if (!config.IgnoresCommonLogger)
            {
                commonLogger.LogInfo(message, ex);
            }

            var targetLogger = GetTargetLogger(target);
            targetLogger.LogInfo(message, ex);
        }

        public async Task LogInfoAsync(string message, string target, CancellationToken cancellationToken)
        {
            if (!config.IgnoresCommonLogger)
            {
                await commonLogger.LogInfoAsync(message, cancellationToken);
            }

            var targetLogger = GetTargetLogger(target);
            await targetLogger.LogInfoAsync(message, cancellationToken);
        }

        public async Task LogInfoAsync(string message, Exception ex, string target, CancellationToken cancellationToken)
        {
            if (!config.IgnoresCommonLogger)
            {
                await commonLogger.LogInfoAsync(message, ex, cancellationToken);
            }

            var targetLogger = GetTargetLogger(target);
            await targetLogger.LogInfoAsync(message, ex, cancellationToken);
        }

        public void LogTrace(string message, string target)
        {
            if (!config.IgnoresCommonLogger)
            {
                commonLogger.LogTrace(message);
            }

            var targetLogger = GetTargetLogger(target);
            targetLogger.LogTrace(message);
        }

        public void LogTrace(string message, Exception ex, string target)
        {
            if (!config.IgnoresCommonLogger)
            {
                commonLogger.LogTrace(message, ex);
            }

            var targetLogger = GetTargetLogger(target);
            targetLogger.LogTrace(message, ex);
        }

        public async Task LogTraceAsync(string message, string target, CancellationToken cancellationToken)
        {
            if (!config.IgnoresCommonLogger)
            {
                await commonLogger.LogTraceAsync(message, cancellationToken);
            }

            var targetLogger = GetTargetLogger(target);
            await targetLogger.LogTraceAsync(message, cancellationToken);
        }

        public async Task LogTraceAsync(string message, Exception ex, string target, CancellationToken cancellationToken)
        {
            if (!config.IgnoresCommonLogger)
            {
                await commonLogger.LogTraceAsync(message, ex, cancellationToken);
            }

            var targetLogger = GetTargetLogger(target);
            await targetLogger.LogTraceAsync(message, ex, cancellationToken);
        }

        public void LogWarning(string message, string target)
        {
            if (!config.IgnoresCommonLogger)
            {
                commonLogger.LogWarning(message);
            }

            var targetLogger = GetTargetLogger(target);
            targetLogger.LogWarning(message);
        }

        public void LogWarning(string message, Exception ex, string target)
        {
            if (!config.IgnoresCommonLogger)
            {
                commonLogger.LogWarning(message, ex);
            }

            var targetLogger = GetTargetLogger(target);
            targetLogger.LogWarning(message, ex);
        }

        public async Task LogWarningAsync(string message, string target, CancellationToken cancellationToken)
        {
            if (!config.IgnoresCommonLogger)
            {
                await commonLogger.LogWarningAsync(message, cancellationToken);
            }

            var targetLogger = GetTargetLogger(target);
            await targetLogger.LogWarningAsync(message, cancellationToken);
        }

        public async Task LogWarningAsync(string message, Exception ex, string target, CancellationToken cancellationToken)
        {
            if (!config.IgnoresCommonLogger)
            {
                await commonLogger.LogWarningAsync(message, ex, cancellationToken);
            }

            var targetLogger = GetTargetLogger(target);
            await targetLogger.LogWarningAsync(message, ex, cancellationToken);
        }

        private ILogger GetTargetLogger(string target)
        {
            if (!loggers.ContainsKey(target))
            {
                var path = string.Format(config.Path!, target);
                var logProvider = factory.CreateLogProvider(config.Type, path, config.Level, config.Rotate, config.MaxLogFiles);
                loggers[target] = new Logger(new[] { logProvider });
            }

            return loggers[target];
        }
    }
}
