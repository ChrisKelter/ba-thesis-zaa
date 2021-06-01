using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;

namespace Test.System
{
    public class AngularClient : IDisposable
    {
        private Process? _process;

        public Task Start()
        {
            if (_process != null) throw new InvalidOperationException("already started");
            var completionSource = new TaskCompletionSource();

            _process = Process.Start(new ProcessStartInfo("ng.cmd")
            {
                Arguments = "serve",
                WorkingDirectory = ClientAppPath(),
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                RedirectStandardInput = true,
            });

            if (_process == null) completionSource.SetException(new Exception("could not start node"));
            else
            {
                _process.BeginOutputReadLine();
                _process.BeginErrorReadLine();

                _process.ErrorDataReceived += (_, eventArgs) =>
                {
                    if (eventArgs.Data?.Contains("ERR", StringComparison.InvariantCultureIgnoreCase) ?? false)
                    {
                        completionSource.SetException(new Exception("failed to start " + eventArgs.Data));
                    }
                };
                _process.OutputDataReceived += (_, eventArgs) =>
                {
                    if (eventArgs.Data?.Contains("open your browser") ?? false)
                    {
                        completionSource.SetResult();
                    }
                };
            }

            return completionSource.Task;
        }

        private static string ClientAppPath()
        {
            var currentDir = AppContext.BaseDirectory;
            DirectoryInfo? parentDir = Directory.GetParent(currentDir);
            while (parentDir is not null && parentDir.Exists && parentDir.Name.ToLower() != "implementation")
            {
                parentDir = parentDir.Parent;
            }

            if (parentDir is not null && parentDir.Name.ToLower() == "implementation")
            {
                return parentDir.FullName + Path.DirectorySeparatorChar + "Management" + Path.DirectorySeparatorChar + "ClientApp";
            }

            throw new FileNotFoundException("could not find ClientApp directory");
        }

        public void Dispose()
        {
            _process?.Kill(true);
            _process?.Dispose();
        }
    }
}