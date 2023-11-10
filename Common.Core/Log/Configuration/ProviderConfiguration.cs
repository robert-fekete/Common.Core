using Common.Core.Extensions;
using Common.Core.Log.Providers;
using Common.Core.Log.Providers.FileRotate;
using System;

namespace Common.Core.Log.Configuration
{
    class ProviderConfiguration
    {
        public string? Type { get; set; }
        public string? Level { get; set; }
        public string? Path { get; set; }
        public RotatePeriod? Rotate { get; set; }
        public int? MaxLogFiles { get; set; }

        public ILogProvider GetLogProvider()
        {
            var path = Path;
            if (path != null && !System.IO.Path.IsPathRooted(path))
            {
                path = PathExtensions.ResolveRelativePath(path);
            }

            if (!Enum.TryParse<LogLevel>(Level, out var logLevel))
            {
                throw new InvalidOperationException($"Couldn't parse log level in configuration: {Level}");
            }
            else if (!Enum.TryParse<LogProviderType>(Type, out var logProviderType))
            {
                throw new InvalidOperationException($"Couldn't parse log provider type in configuration: {Type}");
            }
            else
            {
                switch (logProviderType)
                {
                    case LogProviderType.File:
                        {
                            if (string.IsNullOrEmpty(path))
                            {
                                throw new InvalidOperationException("File path can't be empty for file logger");
                            }
                            IRotateStrategy fileRotateStrategy = new NoRotateStrategy();
                            if (Rotate.HasValue || MaxLogFiles.HasValue)
                            {
                                if (!Rotate.HasValue)
                                {
                                    throw new InvalidOperationException($"{nameof(Rotate)} property can't be empty for file logger if {nameof(MaxLogFiles)} is not empty");
                                }
                                if (!MaxLogFiles.HasValue)
                                {
                                    throw new InvalidOperationException($"{nameof(MaxLogFiles)} property can't be empty for file logger if {nameof(Rotate)} is not empty");
                                }
                                fileRotateStrategy = new TimeBasedRotateStrategy(Rotate.Value, MaxLogFiles.Value);
                            }
                            return new FileLogProvider(path, logLevel, fileRotateStrategy);
                        }
                    case LogProviderType.Console:
                        return new ConsoleLogProvider(logLevel);
                    case LogProviderType.UI:
                        return new LoggerModel(path, logLevel);
                    default:
                        throw new InvalidOperationException($"Invalid log provider type: {logProviderType}");
                }
            }
        }

        private enum LogProviderType
        {
            File,
            Console,
            UI
        }
    }
}
