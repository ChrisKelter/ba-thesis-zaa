using System;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace Test.System
{
    public class IISExpressServer
    {
        private Process? _serverProcess;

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
            //startInfo.EnvironmentVariables.Add("ANCM_LAUNCHER_PATH", "C:\\Users\\chris\\Documents\\Studium\\zaa\\implementation\\Auth\\bin\\Debug\\net5.0\\Auth.exe");
            startInfo.EnvironmentVariables.Add("ANCM_LAUNCHER_PATH", acmLauncherPath);
            startInfo.EnvironmentVariables.Add("ASPNETCORE_ENVIRONMENT", "Selenium");

            _serverProcess = Process.Start(startInfo);
        }

        public void Stop()
        {
            if (_serverProcess is null)
                return;
            if(!_serverProcess.HasExited)
                _serverProcess.Kill();
            _serverProcess.Dispose();
        }
        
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
                
                throw new FileNotFoundException("executable does not exist");
            }

            throw new FileNotFoundException("failed to step backward to get absolute path to executable");
        }
        
    }
}