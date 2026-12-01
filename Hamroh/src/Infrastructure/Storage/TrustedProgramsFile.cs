using System;
using System.IO;
using Hamroh.Core.Network;
using Hamroh.Infrastructure.Diagnostics;

namespace Hamroh.Infrastructure.Storage
{
    /// <summary>
    /// The trusted programs, one path per line. A file that could not be read is never
    /// overwritten.
    /// </summary>
    public sealed class TrustedProgramsFile
    {
        readonly string path;
        bool unreadable;
        int savedVersion;

        public TrustedProgramsFile(string path)
        {
            this.path = path;
        }

        public void Load(TrustedPrograms programs)
        {
            try
            {
                if (File.Exists(path))
                    foreach (var line in File.ReadAllLines(path))
                        if (line.Length > 0 && !programs.Contains(line)) programs.Toggle(line);
            }
            catch (IOException ex) { Block(ex); }
            catch (UnauthorizedAccessException ex) { Block(ex); }
            savedVersion = programs.Version;
        }

        void Block(Exception ex)
        {
            unreadable = true;
            ErrorLog.Write(ex);
        }

        public void Save(TrustedPrograms programs)
        {
            if (unreadable || programs.Version == savedVersion) return;
            try
            {
                int version = programs.Version;
                SafeFile.WriteAllText(path, string.Join("\r\n", programs.Paths));
                savedVersion = version;
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }
}
