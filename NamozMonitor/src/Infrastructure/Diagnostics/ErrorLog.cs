using System;
using System.IO;
using NamozMonitor.Infrastructure.Storage;

namespace NamozMonitor.Infrastructure.Diagnostics
{
    static class ErrorLog
    {
        const long MaxBytes = 256 * 1024;

        public static void Write(Exception error)
        {
            try
            {
                Directory.CreateDirectory(AppPaths.DataFolder);
                string file = AppPaths.ErrorLog;
                // Keeps a repeating error from filling the disk
                if (File.Exists(file) && new FileInfo(file).Length > MaxBytes) File.Delete(file);
                File.AppendAllText(file, DateTime.Now.ToString("s") + " " + error + Environment.NewLine);
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }
}
