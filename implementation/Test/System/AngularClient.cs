using System;
using System.Diagnostics;
using System.IO;

namespace Test.System
{
    public class AngularClient
    {
        private Process cmd;
        
        public AngularClient()
        {
            cmd = new Process();
            cmd.StartInfo.FileName = "cmd.exe";
            cmd.StartInfo.RedirectStandardInput = true;
            cmd.StartInfo.RedirectStandardOutput = true;
            cmd.StartInfo.CreateNoWindow = true;
            cmd.StartInfo.UseShellExecute = false;
            cmd.Start();
        }


        public void start()
        {
            var clientAppPath = ClientAppPath();
            if (clientAppPath is not null)
            {
                cmd.StandardInput.WriteLine("cd " + clientAppPath);
                cmd.StandardInput.WriteLine("npm start");
            }
        }

        public void stop()
        {
            cmd.Kill();
            cmd.Close();
        }

        private static string? ClientAppPath()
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

            return null;
        }
    }
}