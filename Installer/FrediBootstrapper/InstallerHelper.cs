using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;

namespace FrediBootstrapper
{
    public static class InstallerHelper
    {
        public static async Task<int> RunInstallerAsync(string fileName, string arguments = "")
        {
            var psi = new ProcessStartInfo
            {
                FileName = fileName,
                Arguments = arguments,
                UseShellExecute = true,
                Verb = "runas", // ensures admin rights
            };

            using var process = Process.Start(psi);
            await process.WaitForExitAsync();
            return process.ExitCode;
        }

        public static bool IsDotNet8Installed()
        {
            string dotnetPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                "dotnet", "shared", "Microsoft.WindowsDesktop.App", "8.0.19");

            return Directory.Exists(dotnetPath);
        }
    }
}
