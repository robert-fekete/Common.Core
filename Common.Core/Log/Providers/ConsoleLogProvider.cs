using System;
using System.Threading;
using System.Threading.Tasks;

namespace Common.Core.Log.Providers
{
    internal class ConsoleLogProvider : ILogProvider
    {
        private ConsoleColor DefaultConsoleColor = Console.ForegroundColor;

        public ConsoleLogProvider(LogLevel minimumLogLevel)
        {
            MinimumLogLevel = minimumLogLevel;
        }

        public LogLevel MinimumLogLevel { get; }

        public Task LogLineAsync(string line, CancellationToken cancellationToken)
        {
            LogLine(line);
            return Task.CompletedTask;
        }

        public void LogLine(string line)
        {
            // See color codes here: https://en.wikipedia.org/wiki/ANSI_escape_code#8-bit
            string colorCode = "";
            if (line.Contains("[Trace"))
            {
                colorCode = "\u001b[38;5;8m";
            }
            else if (line.Contains("[Debug"))
            {
                colorCode = "\u001b[38;5;7m";
            }
            else if (line.Contains("[Info"))
            {
                colorCode = "\u001b[38;5;15m";
            }
            else if (line.Contains("[Error"))
            {
                colorCode = "\u001b[38;5;9m";
            }
            else if (line.Contains("[Warning"))
            {
                colorCode = "\u001b[38;5;11m";
            }
            Console.WriteLine($"{colorCode}{line}");

            Console.ForegroundColor = DefaultConsoleColor;
        }
    }
}
