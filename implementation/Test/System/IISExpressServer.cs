using System;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace Test.System
{
    /// <summary>
    /// The <c>IISExpressServer</c> class can start and stop the AuthServer with IIS express.
    /// </summary>
    public class IISExpressServer
    {
        private Process? _serverProcess;

        /// <summary>
        /// Starts the Auth server in IIS express
        /// </summary>
        public void Start()
        {
            var authPath = AbsoluteAuthProjectPath();
            var applicationHostConfig = authPath + "\\.idea\\config\\applicationhost.config";
            var acmLauncherPath = authPath + "\\Auth\\bin\\Debug\\net5.0\\Auth.exe";

            var startInfo = new ProcessStartInfo
            {
                WindowStyle = ProcessWindowStyle.Normal,
                LoadUserProfile = true,
                ErrorDialog = true,
                UseShellExecute = false,
                Arguments = $"/config:\"{applicationHostConfig}\" /site:\"Auth\" /apppool:\"Auth AppPool\"",
                FileName = "C:/Program Files/IIS Express/iisexpress.exe"
            };
            startInfo.EnvironmentVariables.Add("ANCM_LAUNCHER_PATH", acmLauncherPath);
            _serverProcess = Process.Start(startInfo);
        }

        /// <summary>
        /// Stops the AuthServer IIS express
        /// </summary>
        public void Stop()
        {
            if (_serverProcess is null)
                return;
            if(!_serverProcess.HasExited)
                _serverProcess.Kill();
            _serverProcess.Dispose();
        }
        
        /// <summary>
        /// Determines the absolute path to the project path
        /// </summary>
        /// <returns>The absolute path to the project</returns>
        /// <exception cref="DirectoryNotFoundException"></exception>
        private static string AbsoluteAuthProjectPath()
        {
            var currentDir = AppContext.BaseDirectory;
            var parentDir = Directory.GetParent(currentDir);
            while (parentDir != null && parentDir.Exists && parentDir.Name.ToLower() != "implementation")
            {
                parentDir = parentDir.Parent;
            }

            if (parentDir != null && parentDir.Name.ToLower() == "implementation")
            {
                StringBuilder stringBuilder = new StringBuilder();
                stringBuilder.Append(parentDir.FullName);

                if (Directory.Exists(stringBuilder.ToString()))
                    return stringBuilder.ToString();
                
                throw new DirectoryNotFoundException("directory does not exist");
            }

            throw new DirectoryNotFoundException("failed to step backward to get absolute path to directory");
        }
        
    }
}