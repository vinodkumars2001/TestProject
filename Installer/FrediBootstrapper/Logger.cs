using System;
using System.IO;

namespace FrediBootstrapper
{
    internal static class Logger
    {
        private static readonly string LogFilePath =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "installer.log");

        public static void Log(string message)
        {
            try
            {
               // MessageBox.Show(LogFilePath);

                string logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}  {message}";
                File.AppendAllText(LogFilePath, logEntry + Environment.NewLine);
            }
            catch
            {
                // Avoid crashing bootstrapper if logging fails
            }
        }
    }
}
