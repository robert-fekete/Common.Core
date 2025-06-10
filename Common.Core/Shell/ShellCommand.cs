using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Common.Core.Shell
{
    public class ShellCommand : IDisposable
    {
        private readonly Process process;
        private readonly StringBuilder outputBuilder = new StringBuilder();
        private readonly StringBuilder errorBuilder = new StringBuilder();

        public ShellCommand(string command, string args)
        {
            process = new Process()
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = command,
                    Arguments = args,
                    RedirectStandardInput = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                }
            };

            process.OutputDataReceived += Process_OutputDataReceived;
            process.ErrorDataReceived += Process_ErrorDataReceived;
        }

        // WEIRD: adduser uses error stream to diplay messages, so we can't use that to determine errors
        //public bool IsSuccessful => errorBuilder.Length == 0;
        public string Output => outputBuilder.ToString();
        public string Error => errorBuilder.ToString();

        public async Task Execute(CancellationToken token)
        {
            await Execute(new string[0], token);
        }

        public async Task Execute(string[] input, CancellationToken token)
        {
            process.Start();
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();

            using (StreamWriter writer = process.StandardInput)
            {
                if (writer.BaseStream.CanWrite)
                {
                    foreach (var line in input)
                    {
                        await writer.WriteLineAsync(line.AsMemory(), token);
                    }
                }
            }

            await Task.Run(() => process.WaitForExit(), token);
        }

        private void Process_OutputDataReceived(object sender, DataReceivedEventArgs e)
        {
            if (!string.IsNullOrEmpty(e.Data))
            {
                //Console.WriteLine($"[OUT] {e.Data}");
                outputBuilder.AppendLine(e.Data);
            }
        }

        private void Process_ErrorDataReceived(object sender, DataReceivedEventArgs e)
        {
            if (!string.IsNullOrEmpty(e.Data))
            {
                //Console.WriteLine($"[ERROR] {e.Data}");
                errorBuilder.AppendLine(e.Data);
            }
        }

        public void Dispose()
        {
            process.OutputDataReceived -= Process_OutputDataReceived;
            process.ErrorDataReceived -= Process_ErrorDataReceived;
            process.Dispose();
        }
    }
}
