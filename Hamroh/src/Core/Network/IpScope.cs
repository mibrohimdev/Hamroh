using System.Net;
using System.Net.Sockets;

namespace Hamroh.Core.Network
{
    public enum IpScope
    {
        /// <summary>No address, such as the remote end of a listening port.</summary>
        None,
        ThisComputer,
        /// <summary>The home or office network, and addresses that never leave it.</summary>
        LocalNetwork,
        Internet
    }

    public static class IpScopes
    {
        public static IpScope Of(IPAddress address)
        {
            if (address == null) return IpScope.None;
            byte[] b = address.GetAddressBytes();
            // ::ffff:a.b.c.d is an IPv4 connection made through an IPv6 socket
            if (address.AddressFamily == AddressFamily.InterNetworkV6 && address.IsIPv4MappedToIPv6)
            {
                b = new[] { b[12], b[13], b[14], b[15] };
                address = new IPAddress(b);
            }
            if (address.Equals(IPAddress.Any) || address.Equals(IPAddress.IPv6Any)) return IpScope.None;
            if (IPAddress.IsLoopback(address)) return IpScope.ThisComputer;
            return (b.Length == 4 ? IsLocal4(b) : IsLocal6(b)) ? IpScope.LocalNetwork : IpScope.Internet;
        }

        static bool IsLocal4(byte[] b)
        {
            return b[0] == 10 ||
                   (b[0] == 172 && b[1] >= 16 && b[1] <= 31) ||
                   (b[0] == 192 && b[1] == 168) ||
                   (b[0] == 169 && b[1] == 254) ||
                   // Shared address space of providers and some VPNs (100.64.0.0/10)
                   (b[0] == 100 && b[1] >= 64 && b[1] <= 127) ||
                   // Multicast and broadcast
                   b[0] >= 224;
        }

        static bool IsLocal6(byte[] b)
        {
            return (b[0] & 0xFE) == 0xFC ||                    // unique local, fc00::/7
                   (b[0] == 0xFE && (b[1] & 0xC0) == 0x80) ||  // link local, fe80::/10
                   b[0] == 0xFF;                               // multicast
        }
    }
}
