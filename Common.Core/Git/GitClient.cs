using Common.Core.Shell;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Common.Core.Git
{
    public class GitClient
    {
        private readonly string repoLocation;

        public GitClient(string repoLocation)
        {
            this.repoLocation = repoLocation;
        }

        public bool Exists()
        {
            var gitFolder = Path.Combine(repoLocation, ".git");
            return Directory.Exists(gitFolder);
        }

        public async Task Clone(string gitRemoteUrl, string sshKeyLocation, CancellationToken token)
        {
            var doubleSlashSshKeyLocation = string.Join(@"\\", sshKeyLocation.Split(@"\"));
            await RunCommand("git.exe", $"clone {gitRemoteUrl} {repoLocation} --config core.sshCommand=\"ssh -i {doubleSlashSshKeyLocation}\"", token);
        }

        public async Task SetSshCommandConfig(string sshKeyLocation, CancellationToken token)
        {
            var doubleSlashSshKeyLocation = string.Join(@"\\", sshKeyLocation.Split(@"\"));

            await SetConfig("core.sshCommand", $"ssh -i {doubleSlashSshKeyLocation}", token);
        }

        public async Task CommitAll(string message, CancellationToken token)
        {
            await StageAll(token);
            await CommitStaged(message, token);
        }

        private async Task CommitStaged(string message, CancellationToken token)
        {
            await RunCommand("git.exe", $"-C {repoLocation} commit -m \"{message}\"", token);
        }

        private async Task StageAll(CancellationToken token)
        {
            await RunCommand("git.exe", $"-C {repoLocation} add --all", token);
        }

        private async Task SetConfig(string key, string value, CancellationToken token)
        {
            await RunCommand("git.exe", $"-C {repoLocation} config {key} \"{value}\"", token);
        }

        private static async Task RunCommand(string command, string arguments, CancellationToken token)
        {
            using (var shell = new ShellCommand(command, arguments))
            {
                await shell.Execute(token);
            }
        }
    }
}
