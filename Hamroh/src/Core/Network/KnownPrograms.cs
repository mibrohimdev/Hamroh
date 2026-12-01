using System;
using System.Collections.Generic;

namespace Hamroh.Core.Network
{
    /// <summary>
    /// The programs that have connected to the internet before, by file path. The first look
    /// only learns them: otherwise every running program would be reported as new.
    /// </summary>
    public sealed class KnownPrograms
    {
        readonly HashSet<string> paths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        /// <summary>False until the first look.</summary>
        public bool Learned { get; private set; }
        /// <summary>There is something to save.</summary>
        public bool Changed { get; set; }
        public IEnumerable<string> Paths { get { return paths; } }

        /// <summary>Restores what was saved; a saved list means the first look has happened.</summary>
        public void Load(IEnumerable<string> saved)
        {
            foreach (var path in saved)
                if (path.Length > 0) paths.Add(path);
            Learned = true;
        }

        /// <summary>The paths among these that have not been seen before.</summary>
        public List<string> Observe(IEnumerable<string> connected)
        {
            var added = new List<string>();
            foreach (var path in connected)
                if (!string.IsNullOrEmpty(path) && paths.Add(path))
                    added.Add(path);
            if (added.Count > 0 || !Learned) Changed = true;
            if (Learned) return added;
            Learned = true;
            return new List<string>();
        }
    }
}
