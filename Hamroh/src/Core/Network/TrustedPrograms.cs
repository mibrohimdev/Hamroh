using System;
using System.Collections.Generic;

namespace Hamroh.Core.Network
{
    /// <summary>
    /// The programs the user marked as trusted, by file path. It is only a label: it allows
    /// nothing, and a file replaced at the same path keeps it.
    /// </summary>
    public sealed class TrustedPrograms
    {
        readonly HashSet<string> paths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        /// <summary>Grows with every change, so that the file knows when to update.</summary>
        public int Version { get; private set; }
        public IEnumerable<string> Paths { get { return paths; } }

        public bool Contains(string path)
        {
            return !string.IsNullOrEmpty(path) && paths.Contains(path);
        }

        public void Toggle(string path)
        {
            if (string.IsNullOrEmpty(path)) return;
            if (!paths.Remove(path)) paths.Add(path);
            Version++;
        }
    }
}
