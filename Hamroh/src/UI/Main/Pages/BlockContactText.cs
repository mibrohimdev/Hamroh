using System;
using System.Collections.Generic;
using System.Globalization;
using Hamroh.Core.Monitoring;
using Hamroh.Core.Network;
using Hamroh.Localization;

namespace Hamroh.UI.Main.Pages
{
    /// <summary>A block's connections from the history in words.</summary>
    static class BlockContactText
    {
        const int Listed = 3;

        public static string Describe(Block block, List<BlockContact> contacts)
        {
            if (contacts.Count == 0) return L.T("ContactNone");
            var lines = new List<string>();
            DateTime after = DateTime.MinValue;
            for (int i = 0; i < contacts.Count; i++)
            {
                var c = contacts[i];
                if (c.SeenAfter(block.Added) && c.LastSeen > after) after = c.LastSeen;
                if (i < Listed) lines.Add(Line(block, c));
            }
            if (contacts.Count > Listed) lines.Add(L.F("AndMore", contacts.Count - Listed));
            if (after != DateTime.MinValue) lines.Add(L.F("ContactAfter", ReminderText.DayAndTime(after)));
            return string.Join("\n", lines);
        }

        public static string Bytes(long sent, long received)
        {
            return "↑ " + ByteFormat.Size(sent) + "  ↓ " + ByteFormat.Size(received);
        }

        static string Line(Block block, BlockContact c)
        {
            var parts = new List<string> { c.Program };
            // For a blocked program the addresses are the news; for a blocked address they are known
            if (block.Program)
                parts.Add(c.Addresses.Count == 1 ? c.Addresses[0] : L.F("ContactAddresses", c.Addresses.Count));
            if (c.Domain.Length > 0 && (!block.Program || c.Addresses.Count == 1)) parts.Add(c.Domain);
            if (c.Ports.Count > 0)
                parts.Add(L.F("ContactPorts",
                    string.Join(", ", c.Ports.ConvertAll(p => p.ToString(CultureInfo.InvariantCulture)))));
            if (c.Outgoing) parts.Add(L.T("DirectionOutgoing"));
            if (c.Incoming) parts.Add(L.T("DirectionIncoming"));
            if (c.BytesSent > 0 || c.BytesReceived > 0) parts.Add(Bytes(c.BytesSent, c.BytesReceived));
            parts.Add(ReminderText.DayAndTime(c.FirstSeen) + " – " + ReminderText.DayAndTime(c.LastSeen));
            return string.Join(" · ", parts);
        }
    }
}
