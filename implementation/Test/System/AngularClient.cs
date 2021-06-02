using System;
using System.Diagnostics;
using System.Threading.Tasks;
using Management;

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
                WorkingDirectory = Util.ClientAppPath(),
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
        
        public void Dispose()
        {
            _process?.Kill(true);
            _process?.Dispose();
        }
    }
}