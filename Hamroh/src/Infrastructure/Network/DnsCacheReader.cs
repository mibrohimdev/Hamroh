using System;
using System.Collections.Generic;
using System.Management;
using System.Net;
using System.Runtime.InteropServices;
using Hamroh.Infrastructure.Diagnostics;

namespace Hamroh.Infrastructure.Network
{
    /// <summary>
    /// Domain names that Windows has already looked up, from its local DNS cache. No DNS
    /// query is sent. Programs with their own resolver don't appear in the cache.
    /// </summary>
    public static class DnsCacheReader
    {
        // DNS record types of IPv4 and IPv6 addresses
        const int A = 1, Aaaa = 28;

        /// <summary>Address to name. Empty if the cache can't be read. Takes a while.</summary>
        public static Dictionary<IPAddress, string> Read()
        {
            var names = new Dictionary<IPAddress, string>();
            try
            {
                using (var search = new ManagementObjectSearcher(@"root\StandardCimv2",
                    "SELECT Entry, Data, Type FROM MSFT_DNSClientCache"))
                using (var records = search.Get())
                {
                    foreach (ManagementBaseObject record in records)
                    {
                        using (record)
                        {
                            int type = Convert.ToInt32(record["Type"]);
                            var name = record["Entry"] as string;
                            IPAddress address;
                            if ((type == A || type == Aaaa) && !string.IsNullOrEmpty(name) &&
                                IPAddress.TryParse(record["Data"] as string, out address) &&
                                !names.ContainsKey(address))
                                names.Add(address, name);
                        }
                    }
                }
            }
            // Domain names are optional: the list works without them
            catch (ManagementException ex) { ErrorLog.Write(ex); }
            catch (COMException ex) { ErrorLog.Write(ex); }
            catch (UnauthorizedAccessException ex) { ErrorLog.Write(ex); }
            return names;
        }
    }
}
