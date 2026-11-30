using System.IO;
using System.Text;

namespace NamozMonitor
{
    public static class SafeFile
    {
        /// <summary>
        /// Avval vaqtinchalik faylga yozib, diskka tushiradi, keyin asl faylni almashtiradi.
        /// Yozish paytida elektr o'chsa ham eski fayl butun qoladi.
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
