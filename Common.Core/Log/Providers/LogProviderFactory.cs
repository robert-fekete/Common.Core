using Common.Core.Extensions;
using Common.Core.Log.Providers.FileRotate;
using System;

namespace Common.Core.Log.Providers
{
    internal class LogProviderFactory
    {
        public ILogProvider CreateLogProvider(LogProviderType? logProviderType, string? path, LogLevel? logLevel, RotatePeriod? rotatePeriod, int? maxLogFiles)
        {
            if (logLevel is null)
            {
                throw new InvalidOperationException($"Level property can't be empty");
            }

            if (logProviderType is null)
            {
                throw new InvalidOperationException($"Type property can't be empty");
            }

            if (logProviderType == LogProviderType.Console)
            {
                return new ConsoleLogProvider(logLevel.Value);
            }

            if (path != null && !System.IO.Path.IsPathRooted(path))
            {
                path = PathExtensions.ResolveRelativePathToWorkingDirectory(path);
            }

            if (string.IsNullOrEmpty(path))
            {
                throw new InvalidOperationException("File path can't be empty for file or UI logger");
            }

            if (logProviderType == LogProviderType.UI)
            {
                return new LoggerModel(path, logLevel.Value);
            }

            if (logProviderType == LogProviderType.File)
            {
                return CreateFileLogProvider(path, logLevel, rotatePeriod, maxLogFiles);
            }

            if (logProviderType == LogProviderType.ThreadSafeFile)
            {
                var fileLogProvider = CreateFileLogProvider(path, logLevel, rotatePeriod, maxLogFiles);
                return new ThreadSafeFileLogProvider(fileLogProvider, logLevel.Value);
            }

            throw new InvalidOperationException($"Invalid log provider type: {logProviderType}");
        }

        private static FileLogProvider CreateFileLogProvider(string? path, LogLevel? logLevel, RotatePeriod? rotatePeriod, int? maxLogFiles)
        {
            IRotateStrategy fileRotateStrategy = new NoRotateStrategy();
            if (rotatePeriod.HasValue || maxLogFiles.HasValue)
            {
                if (!rotatePeriod.HasValue)
                {
                    throw new InvalidOperationException($"Rotate property can't be empty for file logger if MaxLogFiles is not empty");
                }
                if (!maxLogFiles.HasValue)
                {
                    throw new InvalidOperationException($"MaxLogFiles property can't be empty for file logger if Rotate is not empty");
                }
                fileRotateStrategy = new TimeBasedRotateStrategy(rotatePeriod.Value, maxLogFiles.Value);
            }
            return new FileLogProvider(path, logLevel.Value, fileRotateStrategy);
        }
    }
}
