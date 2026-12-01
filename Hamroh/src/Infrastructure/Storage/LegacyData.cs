using System.IO;

namespace Hamroh.Infrastructure.Storage
{
    /// <summary>
    /// Brings over the files of Namoz Monitor, the app's former name. The old files are only
    /// read, so the previous version still works if the user goes back to it.
    /// </summary>
    public static class LegacyData
    {
        // The notification icon and the error log are not copied: the app recreates them
        static readonly string[] Files = { "settings.txt", "traffic.txt" };

        /// <summary>Copies each file that exists in the old folder but not yet in the new one.</summary>
        public static void Import(string oldFolder, string newFolder)
        {
            foreach (var name in Files)
            {
                string source = Path.Combine(oldFolder, name);
                string target = Path.Combine(newFolder, name);
                if (File.Exists(source) && !File.Exists(target))
                    SafeFile.WriteAllText(target, File.ReadAllText(source));
            }
        }
    }
}
