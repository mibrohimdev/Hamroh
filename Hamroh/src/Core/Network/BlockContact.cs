using System;
using System.Collections.Generic;
using System.Net;

namespace Hamroh.Core.Network
{
    /// <summary>
    /// What the history knows about one program's connections that a block covers. It never
    /// tells what was sent; the bytes are only what was counted.
    /// </summary>
    public sealed class BlockContact
    {
        public string Program = "";
        public DateTime FirstSeen, LastSeen;
        /// <summary>The ports and addresses of the records, without repeats.</summary>
        public readonly List<int> Ports = new List<int>();
        public readonly List<string> Addresses = new List<string>();
        /// <summary>Empty if no record has one.</summary>
        public string Domain = "";
        public bool Incoming, Outgoing;
        public long BytesSent, BytesReceived;

        /// <summary>
        /// Still in the connection table after the block was added. This doesn't show that data
        /// got through: Windows can keep a blocked connection listed for a while.
        /// </summary>
        public bool SeenAfter(DateTime blocked)
        {
            // The rule only stores the minute it was added in, so that whole minute is left out
            return blocked != DateTime.MinValue && LastSeen >= blocked.AddMinutes(1);
        }

        /// <summary>One entry per program, the latest first.</summary>
        public static List<BlockContact> Find(Block block, IEnumerable<ConnectionRecord> records)
        {
            var byProgram = new Dictionary<string, BlockContact>(StringComparer.OrdinalIgnoreCase);
            foreach (var r in records)
            {
                if (!Covers(block, r)) continue;
                string key = r.Path.Length > 0 ? r.Path : r.Program;
                BlockContact contact;
                if (!byProgram.TryGetValue(key, out contact))
                {
                    contact = new BlockContact { Program = r.Program, FirstSeen = r.FirstSeen, LastSeen = r.LastSeen };
                    byProgram.Add(key, contact);
                }
                if (r.FirstSeen < contact.FirstSeen) contact.FirstSeen = r.FirstSeen;
                if (r.LastSeen > contact.LastSeen) contact.LastSeen = r.LastSeen;
                if (!contact.Ports.Contains(r.Port) && !r.Incoming) contact.Ports.Add(r.Port);
                if (!contact.Addresses.Contains(r.Address)) contact.Addresses.Add(r.Address);
                if (contact.Domain.Length == 0) contact.Domain = r.Domain;
                contact.BytesSent += r.BytesSent;
                contact.BytesReceived += r.BytesReceived;
                if (r.Incoming) contact.Incoming = true;
                else contact.Outgoing = true;
            }
            var found = new List<BlockContact>(byProgram.Values);
            found.Sort((a, b) => b.LastSeen.CompareTo(a.LastSeen));
            return found;
        }

        static bool Covers(Block block, ConnectionRecord record)
        {
            // A block of one direction leaves the other one open
            if ((block.Direction & (record.Incoming ? BlockDirection.In : BlockDirection.Out)) == 0) return false;
            if (block.Program) return string.Equals(record.Path, block.Target, StringComparison.OrdinalIgnoreCase);
            IPAddress target, address;
            return IPAddress.TryParse(block.Target, out target) &&
                   IPAddress.TryParse(record.Address, out address) && target.Equals(address);
        }
    }
}
