using System.Threading;
using System.Threading.Tasks;

namespace Common.Core.Log
{
    internal interface ILogProvider
    {
        LogLevel MinimumLogLevel { get; }

        Task LogLineAsync(string line, CancellationToken cancellationToken);
        void LogLine(string line);
    }
}
