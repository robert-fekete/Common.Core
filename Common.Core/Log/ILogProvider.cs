using System.Threading;
using System.Threading.Tasks;

namespace Common.Core.Log
{
    internal interface ILogProvider
    {
        LogLevel MinimumLogLevel { get; }
        bool IsThreadIdNeeded { get {  return false; } }

        Task LogLineAsync(string line, CancellationToken cancellationToken);
        void LogLine(string line);
    }
}
