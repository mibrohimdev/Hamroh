using System.IO;
using System.Text;

namespace NamozMonitor.Infrastructure.Storage
{
    public static class SafeFile
    {
        /// <summary>
        /// Writes to a temporary file, flushes it to disk, then replaces the original.
        /// The old file stays intact even if power is lost during the write.
        /// </summary>
        public static void WriteAllText(string path, string text)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            string temp = path + ".tmp";
            byte[] bytes = new UTF8Encoding(false).GetBytes(text);
            using (var stream = new FileStream(temp, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                stream.Write(bytes, 0, bytes.Length);
                stream.Flush(true);
            }
            if (File.Exists(path)) File.Replace(temp, path, null);
            else File.Move(temp, path);
        }
    }
}
