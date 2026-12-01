using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;

namespace Hamroh.Core.Network
{
    /// <summary>
    /// What may be blocked. The app checks it before asking, and the elevated helper checks it
    /// again, because the helper must not trust its arguments.
    /// </summary>
    public sealed class BlockPolicy
    {
        readonly HashSet<IPAddress> own = new HashSet<IPAddress>();
        readonly HashSet<IPAddress> services = new HashSet<IPAddress>();
        readonly string windowsFolder, appFolder;

        /// <param name="ownAddresses">The addresses of this computer's network adapters.</param>
        /// <param name="serviceAddresses">Routers, DNS servers and DHCP servers.</param>
        public BlockPolicy(IEnumerable<IPAddress> ownAddresses, IEnumerable<IPAddress> serviceAddresses,
            string windowsFolder, string appFolder)
        {
            foreach (var address in ownAddresses) own.Add(Normalize(address));
            foreach (var address in serviceAddresses) services.Add(Normalize(address));
            this.windowsFolder = windowsFolder;
            this.appFolder = appFolder;
        }

        /// <summary>
        /// One spelling per address: no IPv6 zone, and IPv4 inside IPv6 is written as IPv4.
        /// </summary>
        public static IPAddress Normalize(IPAddress address)
        {
            byte[] b = address.GetAddressBytes();
            if (address.AddressFamily == AddressFamily.InterNetworkV6 && address.IsIPv4MappedToIPv6)
                return new IPAddress(new[] { b[12], b[13], b[14], b[15] });
            return new IPAddress(b);
        }

        /// <param name="target">On success, the address in its normal spelling.</param>
        public BlockRefusal CheckAddress(string text, out string target)
        {
            target = null;
            IPAddress address;
            // TryParse also accepts shorthand such as "1" for 0.0.0.1, so IPv4 needs all four parts
            if (string.IsNullOrEmpty(text) || !IPAddress.TryParse(text, out address) ||
                (address.AddressFamily == AddressFamily.InterNetwork && text.Split('.').Length != 4))
                return BlockRefusal.Invalid;
            address = Normalize(address);
            byte[] b = address.GetAddressBytes();
            var scope = IpScopes.Of(address);
            bool shared = b.Length == 4 ? b[0] >= 224 || b[0] == 0 : b[0] == 0xFF;
            if (scope == IpScope.None || scope == IpScope.ThisComputer || shared || own.Contains(address))
                return BlockRefusal.OwnOrSpecialAddress;
            if (services.Contains(address)) return BlockRefusal.NetworkService;
            target = address.ToString();
            return BlockRefusal.None;
        }

        /// <summary>Whether the file exists is not checked: a blocked program may be removed later.</summary>
        public BlockRefusal CheckProgram(string path, out string target)
        {
            target = null;
            if (!IsLocalExePath(path)) return BlockRefusal.Invalid;
            string full = Path.GetFullPath(path);
            if (IsInside(full, windowsFolder)) return BlockRefusal.SystemProgram;
            string file = Path.GetFileName(full);
            if (IsInside(full, appFolder) && file.StartsWith("Hamroh", StringComparison.OrdinalIgnoreCase))
                return BlockRefusal.OwnProgram;
            target = full;
            return BlockRefusal.None;
        }

        /// <summary>A full path with a drive letter, such as C:\Apps\app.exe.</summary>
        static bool IsLocalExePath(string path)
        {
            return path != null && path.Length > 3 && char.IsLetter(path[0]) && path[1] == ':' && path[2] == '\\' &&
                   path.IndexOfAny(Path.GetInvalidPathChars()) < 0 &&
                   path.IndexOfAny(new[] { '*', '?', '"', '|', '<', '>' }) < 0 &&
                   path.IndexOf(':', 2) < 0 &&
                   path.EndsWith(".exe", StringComparison.OrdinalIgnoreCase);
        }

        static bool IsInside(string path, string folder)
        {
            return !string.IsNullOrEmpty(folder) &&
                   path.StartsWith(folder.TrimEnd('\\') + "\\", StringComparison.OrdinalIgnoreCase);
        }
    }
}
