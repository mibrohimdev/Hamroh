using System;
using System.IO;
using Hamroh.Core.Network;

namespace Hamroh.Infrastructure.Storage
{
    /// <summary>The known programs, one path per line.</summary>
    public static class KnownProgramsFile
    {
        public static void Load(string path, KnownPrograms programs)
        {
            try
            {
                if (File.Exists(path)) programs.Load(File.ReadAllLines(path));
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }

        public static void Save(string path, KnownPrograms programs)
        {
            if (!programs.Changed) return;
            try
            {
                SafeFile.WriteAllText(path, string.Join("\r\n", programs.Paths));
                programs.Changed = false;
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }
}
