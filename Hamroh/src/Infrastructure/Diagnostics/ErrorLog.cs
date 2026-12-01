using System;
using System.IO;
using Hamroh.Infrastructure.Storage;

namespace Hamroh.Infrastructure.Diagnostics
{
    static class ErrorLog
    {
        const long MaxBytes = 256 * 1024;

        /// <summary>Where the log is written. The tests point it at a temporary folder.</summary>
        public static string Folder = AppPaths.DataFolder;

        public static void Write(Exception error)
        {
            try
            {
                Directory.CreateDirectory(Folder);
                string file = Path.Combine(Folder, Path.GetFileName(AppPaths.ErrorLog));
                // Keeps a repeating error from filling the disk
                if (File.Exists(file) && new FileInfo(file).Length > MaxBytes) File.Delete(file);
                File.AppendAllText(file, DateTime.Now.ToString("s") + " " + error + Environment.NewLine);
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }
}
