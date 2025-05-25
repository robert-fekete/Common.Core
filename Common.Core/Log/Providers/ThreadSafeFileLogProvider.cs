using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;

namespace Common.Core.Log.Providers
{
    internal class ThreadSafeFileLogProvider : ILogProvider, IDisposable
    {
        private readonly ConcurrentQueue<string> queue = new();
        private readonly FileLogProvider fileLogProvider;
        private readonly AutoResetEvent workPublished = new(false);
        private readonly Thread worker;
        private CancellationTokenSource cts = new CancellationTokenSource();

        private volatile bool isDisposed = false;

        public ThreadSafeFileLogProvider(FileLogProvider fileLogProvider, LogLevel minimumLogLevel)
        {
            this.fileLogProvider = fileLogProvider;
            MinimumLogLevel = minimumLogLevel;
            worker = new Thread(ProcessQueue)
            {
                IsBackground = true
            };
            worker.Start();
            workPublished.Reset();
        }

        public LogLevel MinimumLogLevel { get; }
        public bool IsThreadIdNeeded => true;
        public string FilePath => fileLogProvider.FilePath;

        public async void ProcessQueue()
        {
            var waitHandles = new WaitHandle[] { workPublished, cts.Token.WaitHandle };
            while (!isDisposed && !cts.IsCancellationRequested)
            {
                var indexOfWaitHandleTriggered = WaitHandle.WaitAny(waitHandles);
                if (indexOfWaitHandleTriggered == 1)
                {
                    // Cancellation Token was cancelled
                    break;
                }

                while (queue.Count > 0)
                {
                    if (queue.TryDequeue(out var logLine))
                    {
                        await fileLogProvider.LogLineAsync(logLine, cts.Token);
                    }
                }

            }
        }

        public void LogLine(string line)
        {
            queue.Enqueue(line);
            workPublished.Set();
        }

        public Task LogLineAsync(string line, CancellationToken cancellationToken)
        {
            queue.Enqueue(line);
            workPublished.Set();
            return Task.CompletedTask;
        }

        public void Dispose()
        {
            if (isDisposed)
            {
                return;
            }

            var oldCts = Interlocked.Exchange(ref cts, null!);
            if (oldCts is null)
            {
                return; // More thread safe way of checking if dispose was already called
            }
            oldCts?.Cancel();
            oldCts?.Dispose();
            worker.Join(TimeSpan.FromSeconds(1));
            workPublished.Dispose();

            isDisposed = true;
            GC.SuppressFinalize(this);
        }
    }
}
