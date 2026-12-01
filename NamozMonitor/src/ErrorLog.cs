using System;
using System.IO;

namespace NamozMonitor
{
    static class ErrorLog
    {
        const long MaxBytes = 256 * 1024;

        public static void Write(Exception error)
        {
            try
            {
                string folder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "NamozMonitor");
                Directory.CreateDirectory(folder);
                string file = Path.Combine(folder, "error.log");
                // Keeps a repeating error from filling the disk
                if (File.Exists(file) && new FileInfo(file).Length > MaxBytes) File.Delete(file);
                File.AppendAllText(file, DateTime.Now.ToString("s") + " " + error + Environment.NewLine);
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }
}
