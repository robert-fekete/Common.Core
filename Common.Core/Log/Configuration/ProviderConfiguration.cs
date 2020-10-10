using Common.Core.Log.Providers;
using System;

namespace Common.Core.Log.Configuration
{
    class ProviderConfiguration
    {
        public string? Type { get; set; }
        public string? Level { get; set; }
        public string? Path { get; set; }

        public ILogProvider GetLogProvider()
        {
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
                            if (string.IsNullOrEmpty(Path))
                            {
                                throw new InvalidOperationException("File path can't be empty for file logger");
                            }
                            return new FileLogProvider(Path, logLevel);
                        }
                    case LogProviderType.Console:
                        return new ConsoleLogProvider(logLevel);
                    case LogProviderType.UI:
                        return new LoggerModel(Path, logLevel);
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
