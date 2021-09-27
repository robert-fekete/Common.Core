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
            if (line.Contains("[Debug"))
            {
                Console.ForegroundColor = ConsoleColor.DarkGreen;
            }
            else if (line.Contains("[Error"))
            {
                Console.ForegroundColor = ConsoleColor.Red;
            }
            else if (line.Contains("[Warning"))
            {
                Console.ForegroundColor = ConsoleColor.DarkMagenta;
            }
            Console.WriteLine(line);

            Console.ForegroundColor = DefaultConsoleColor;
            return Task.CompletedTask;
        }
    }
}
