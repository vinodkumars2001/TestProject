using Microsoft.Win32;
using System.Diagnostics;

namespace FrediBootstrapper
{
    internal static class Program
    {
        private static readonly string LogFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "installer.log");
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
             
                Logger.Log("Bootstrapper started.");
                ApplicationConfiguration.Initialize();
                Application.Run(new MainForm());
                Logger.Log("Bootstrapper finished.");
            
        }
        public static bool RunInstaller(string exePath, string args = "")
        {
            try
            {
                Logger.Log($"Launching installer: {exePath} {args}");
                var psi = new ProcessStartInfo
                {
                    FileName = exePath,
                    Arguments = args,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };

                using (var proc = Process.Start(psi))
                {
                    string stdout = proc.StandardOutput.ReadToEnd();
                    string stderr = proc.StandardError.ReadToEnd();
                    proc.WaitForExit();

                    Logger.Log($"ExitCode={proc.ExitCode}");
                    if (!string.IsNullOrEmpty(stdout))
                        Logger.Log("Output: " + stdout);
                    if (!string.IsNullOrEmpty(stderr))
                        Logger.Log("Error: " + stderr);

                    return proc.ExitCode == 0;
                }
            }
            catch (Exception ex)
            {
                Logger.Log("Exception: " + ex);
                return false;
            }
        }
    }
}