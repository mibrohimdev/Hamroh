using System;
using System.Collections.Generic;

namespace Hamroh.Core.Network
{
    /// <summary>The remembered internet connections of the last days.</summary>
    public sealed class ConnectionHistory
    {
        /// <summary>Keeps a program that contacts countless addresses from filling the disk.</summary>
        public const int MaxRecords = 20000;

        readonly Dictionary<string, ConnectionRecord> records = new Dictionary<string, ConnectionRecord>();

        /// <summary>Grows with every change, so that views and files know when to update.</summary>
        public int Version { get; private set; }
        public int Count { get { return records.Count; } }

        /// <summary>
        /// Adds a sighting, or extends the record of the same day. A new record is ignored
        /// while the history is full.
        /// </summary>
        public void Add(ConnectionRecord seen)
        {
            ConnectionRecord known;
            if (!records.TryGetValue(seen.Key, out known))
            {
                if (records.Count >= MaxRecords) return;
                records.Add(seen.Key, seen);
            }
            else
            {
                bool learnedDomain = known.Domain.Length == 0 && seen.Domain.Length > 0;
                bool confirmed = known.DirectionGuessed && !seen.DirectionGuessed;
                if (!learnedDomain && !confirmed && seen.LastSeen <= known.LastSeen) return;
                if (seen.LastSeen > known.LastSeen) known.LastSeen = seen.LastSeen;
                if (learnedDomain) known.Domain = seen.Domain;
                if (confirmed) known.DirectionGuessed = false;
            }
            Version++;
        }

        /// <summary>Adds counted bytes to a record. Ignored if there is no such record.</summary>
        public void AddBytes(string key, long sent, long received)
        {
            ConnectionRecord record;
            if (!records.TryGetValue(key, out record)) return;
            record.BytesSent += sent;
            record.BytesReceived += received;
            Version++;
        }

        /// <summary>Forgets the days before the last "days" days, today included.</summary>
        public void Prune(DateTime today, int days)
        {
            DateTime oldest = today.Date.AddDays(1 - days);
            var old = new List<string>();
            foreach (var pair in records)
                if (pair.Value.LastSeen < oldest) old.Add(pair.Key);
            foreach (var key in old) records.Remove(key);
            if (old.Count > 0) Version++;
        }

        public void Clear()
        {
            records.Clear();
            Version++;
        }

        /// <summary>
        /// The records whose program, address or domain contains the text, newest first.
        /// </summary>
        public List<ConnectionRecord> Find(string text)
        {
            var found = new List<ConnectionRecord>();
            foreach (var record in records.Values)
                if (string.IsNullOrEmpty(text) || Contains(record.Program, text) ||
                    Contains(record.Address, text) || Contains(record.Domain, text))
                    found.Add(record);
            found.Sort((a, b) => b.LastSeen.CompareTo(a.LastSeen));
            return found;
        }

        static bool Contains(string value, string part)
        {
            return value.IndexOf(part, StringComparison.OrdinalIgnoreCase) >= 0;
        }
    }
}
