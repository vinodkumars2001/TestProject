using System.Diagnostics;

namespace FrediDirectPrintSettings.FrediDirectPrintSettingBL
{
    public static class FrediPrinterServiceInstall
    {
        public static void RunServiceAction(string scriptPath,string action,string serviceName,string displayName = "",string executablePath = "",string description = "Default service description")
        {
            string arguments = $"-ExecutionPolicy Bypass -NoProfile -File \"{scriptPath}\" " +
                           $"-Action {action} -ServiceName \"{serviceName}\"";

            if (action.Equals("Install", StringComparison.OrdinalIgnoreCase))
            {
                arguments += $" -DisplayName \"{displayName}\"" +
                             $" -ExecutablePath \"{executablePath}\"" +
                             $" -Description \"{description}\"";
            }

            var psi = new ProcessStartInfo
            {
                FileName = "powershell.exe",
                Arguments = arguments,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
                Verb = "runas" // Elevates to admin
            };

            try
            {
                using (var process = Process.Start(psi))
                {
                    string output = process.StandardOutput.ReadToEnd();
                    string error = process.StandardError.ReadToEnd();
                    process.WaitForExit();

                    if (process.ExitCode != 0)
                    {
                        MessageBox.Show($" {action} failed for service '{serviceName}'. ERROR OUTPUT:\n" + error );
                        //MessageBox.Show("ERROR OUTPUT:\n" + error);
                        throw new InvalidOperationException($"{action} operation failed.");
                    }

                    MessageBox.Show($"{action} succeeded for service '{serviceName}'.");
                    //MessageBox.Show("OUTPUT:\n" + output);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Exception during {action} for service '{serviceName}': {ex.Message}");
            }
        }
    }




}
