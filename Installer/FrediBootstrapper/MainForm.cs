using System.Diagnostics;

namespace FrediBootstrapper
{
    public partial class MainForm : Form
    {
        private readonly string runtimeInstaller = "windowsdesktop-runtime-8.0.19-win-x64.exe";
        private readonly string msiInstaller = "FrediDirectPrint.msi";
        string baseDir = AppContext.BaseDirectory;

        public MainForm()
        {
            InitializeComponent();
            Shown += async (_, __) => await RunInstallSequence();
           // FormClosed += (_, __) => CleanupTempFiles();

        }
        private async Task RunInstallSequence()
        {
            try
            {
                

                progressLabel.Text = "Checking for .NET 8 runtime...";
                await Task.Delay(1000);
                progressBar.Value = 10;
                if (!IsDotNetInstalled())
                {
                    progressLabel.Text = "Installing .NET 8 runtime...";
                    progressBar.Value = 30;

                    Logger.Log("Installing .NET 8 runtime...");
                    if (!RunInstaller(Path.Combine(baseDir, runtimeInstaller), "/quiet /norestart"))
                    {
                        MessageBox.Show("Failed to install .NET 8 runtime.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        Close();
                        return;
                    }
                }
                else
                {
                    Logger.Log(".NET 8 runtime already installed.");
                }

                progressLabel.Text = "Installing FrediDirectPrint...";
                Logger.Log("Installing FrediDirectPrint.msi...");
                progressBar.Value = 70;
                if (!RunInstaller("msiexec.exe", $"/i " +  Path.Combine(baseDir, msiInstaller) + $" /qn /quiet /norestart"))
                {
                    MessageBox.Show("Failed to install FrediDirectPrint.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Close();
                    return;
                }

                progressLabel.Text = "Installation complete!";
                progressBar.Value = 100;
                Logger.Log("Installation completed successfully.");
                await Task.Delay(1500);
                Close();
            }
            catch (Exception ex)
            {
                Logger.Log("Exception during install: " + ex);
                MessageBox.Show("Installation failed. See installer.log for details.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
            }
        }



        private bool RunInstaller(string exePath, string args)
        {
            try
            {
                Logger.Log($"Running: {exePath} {args}");
                var psi = new ProcessStartInfo
                {
                    FileName = exePath,
                    Arguments = args,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };

                using var proc = Process.Start(psi);
                string stdout = proc.StandardOutput.ReadToEnd();
                string stderr = proc.StandardError.ReadToEnd();
                proc.WaitForExit();

                Logger.Log($"ExitCode={proc.ExitCode}");
                if (!string.IsNullOrEmpty(stdout)) Logger.Log("Output: " + stdout);
                if (!string.IsNullOrEmpty(stderr)) Logger.Log("Error: " + stderr);

                return proc.ExitCode == 0;
            }
            catch (Exception ex)
            {
                Logger.Log("Exception running installer: " + ex);
                return false;
            }
        }

        private bool IsDotNetInstalled()
        {
            try
            {
                var psi = new ProcessStartInfo("dotnet", "--list-runtimes")
                {
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };
                using var proc = Process.Start(psi);
                string output = proc.StandardOutput.ReadToEnd();
                proc.WaitForExit();

                Logger.Log("dotnet --list-runtimes output: " + output);
                return output.Contains("Microsoft.WindowsDesktop.App 8.");
            }
            catch (Exception ex)
            {
                Logger.Log("Could not check dotnet: " + ex);
                return false;
            }
        }

        private void CleanupTempFiles()
        {
            try
            {
                if (Directory.Exists(baseDir))
                {
                    Directory.Delete(baseDir, true);
                    Logger.Log("Cleaned up temp folder.");
                }
            }
            catch (Exception ex)
            {
                Logger.Log("Could not clean temp folder: " + ex);
            }
        }
    }
}