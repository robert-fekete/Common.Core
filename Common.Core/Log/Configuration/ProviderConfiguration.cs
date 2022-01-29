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
            var path = Path;
            if (path != null && !System.IO.Path.IsPathRooted(path))
            {
                var root = GetRootFolder();
                path = System.IO.Path.Combine(root, path);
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
                            return new FileLogProvider(path, logLevel);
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

        private string GetRootFolder()
        {
            //var logPath = @"C:\Users\Roberto\source\repos\ThePloyer\ThePloyer.Remote.App\bin\Debug\netcoreapp3.1\params.txt";
            //string codeBase = Assembly.GetExecutingAssembly().CodeBase;
            //UriBuilder uri = new UriBuilder(codeBase);
            //string path = Uri.UnescapeDataString(uri.Path);
            //var a = System.IO.Path.GetDirectoryName(path);

            //var b = AppDomain.CurrentDomain.BaseDirectory;

            //string fullPath = typeof(ProviderConfiguration).Assembly.Location;

            //var c = System.IO.Path.GetDirectoryName(fullPath);


            //File.AppendAllText(logPath, $"{a}\n");
            //File.AppendAllText(logPath, $"{b}\n");
            //File.AppendAllText(logPath, $"{c}\n");

            return AppDomain.CurrentDomain.BaseDirectory!;
        }

        private enum LogProviderType
        {
            File,
            Console,
            UI
        }
    }
}
