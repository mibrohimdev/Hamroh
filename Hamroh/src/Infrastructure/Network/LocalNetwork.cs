using System;
using System.Collections.Generic;
using System.Net;
using System.Net.NetworkInformation;
using Hamroh.Core.Network;

namespace Hamroh.Infrastructure.Network
{
    /// <summary>The addresses that this computer's network depends on.</summary>
    public static class LocalNetwork
    {
        /// <summary>A policy built from the current network adapters.</summary>
        public static BlockPolicy Policy(string appFolder)
        {
            var own = new List<IPAddress>();
            var services = new List<IPAddress>();
            foreach (var adapter in NetworkInterface.GetAllNetworkInterfaces())
            {
                var properties = adapter.GetIPProperties();
                foreach (var address in properties.UnicastAddresses) own.Add(address.Address);
                foreach (var gateway in properties.GatewayAddresses) services.Add(gateway.Address);
                services.AddRange(properties.DnsAddresses);
                services.AddRange(properties.DhcpServerAddresses);
            }
            return new BlockPolicy(own, services,
                Environment.GetFolderPath(Environment.SpecialFolder.Windows), appFolder);
        }
    }
}
