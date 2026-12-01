using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using Hamroh.Core.Network;
using Hamroh.Infrastructure.Network;

namespace Hamroh.Tests
{
    static class ConnectionTests
    {
        static void Scope(string address, IpScope expected)
        {
            Assert.Equal(expected, IpScopes.Of(IPAddress.Parse(address)), address);
        }

        [Test]
        static void AddressesAreSortedIntoScopes()
        {
            Scope("0.0.0.0", IpScope.None);
            Scope("::", IpScope.None);
            Scope("127.0.0.1", IpScope.ThisComputer);
            Scope("::1", IpScope.ThisComputer);
            Scope("192.168.1.1", IpScope.LocalNetwork);
            Scope("10.1.2.3", IpScope.LocalNetwork);
            Scope("172.31.0.1", IpScope.LocalNetwork);
            Scope("100.64.0.1", IpScope.LocalNetwork);
            Scope("224.0.0.251", IpScope.LocalNetwork);
            Scope("fe80::1", IpScope.LocalNetwork);
            Scope("fd00::1", IpScope.LocalNetwork);
            Scope("::ffff:192.168.0.2", IpScope.LocalNetwork);
            Scope("172.32.0.1", IpScope.Internet);
            Scope("100.128.0.1", IpScope.Internet);
            Scope("8.8.8.8", IpScope.Internet);
            Scope("2001:4860:4860::8888", IpScope.Internet);
            Assert.Equal(IpScope.None, IpScopes.Of(null));
        }

        static Connection Tcp(ConnectionState state, int localPort, string remote)
        {
            return new Connection
            {
                State = state,
                ProcessId = 10,
                LocalAddress = IPAddress.Parse("192.168.1.5"),
                LocalPort = localPort,
                RemoteAddress = remote == null ? null : IPAddress.Parse(remote),
                RemotePort = remote == null ? 0 : 443
            };
        }

        [Test]
        static void TrackerKeepsFirstSeenAndGuessesDirection()
        {
            var tracker = new ConnectionTracker();
            var start = new DateTime(2026, 12, 1, 10, 0, 0);
            var first = tracker.Update(new List<Connection>
            {
                Tcp(ConnectionState.Listening, 8080, null),
                Tcp(ConnectionState.Established, 8080, "192.168.1.7"),
                Tcp(ConnectionState.SynSent, 50000, "8.8.8.8")
            }, start);
            Assert.Equal(ConnectionDirection.None, first[0].Direction);
            Assert.Equal(ConnectionDirection.Incoming, first[1].Direction);
            Assert.Equal(ConnectionDirection.Outgoing, first[2].Direction);

            var later = tracker.Update(new List<Connection> { Tcp(ConnectionState.Established, 50000, "8.8.8.8") },
                start.AddSeconds(2));
            Assert.Equal(start, later[0].FirstSeen);
            Assert.Equal(ConnectionState.Established, later[0].Connection.State);

            // A connection that was gone starts over
            tracker.Update(new List<Connection>(), start.AddSeconds(4));
            var again = tracker.Update(new List<Connection> { Tcp(ConnectionState.Established, 50000, "8.8.8.8") },
                start.AddSeconds(6));
            Assert.Equal(start.AddSeconds(6), again[0].FirstSeen);
        }

        [Test]
        static void ViewsFilterByScopeAndState()
        {
            var internet = Tcp(ConnectionState.Established, 1, "8.8.8.8");
            var local = Tcp(ConnectionState.Established, 2, "192.168.1.1");
            var port = Tcp(ConnectionState.Listening, 3, null);
            var finished = Tcp(ConnectionState.TimeWait, 4, "8.8.8.8");

            Assert.True(ConnectionViews.Includes(ConnectionView.Internet, internet), "internet");
            Assert.True(!ConnectionViews.Includes(ConnectionView.Internet, local), "local in internet");
            Assert.True(ConnectionViews.Includes(ConnectionView.Local, local), "local");
            Assert.True(ConnectionViews.Includes(ConnectionView.OpenPorts, port), "port");
            Assert.True(!ConnectionViews.Includes(ConnectionView.Internet, port), "port in internet");
            Assert.True(!ConnectionViews.Includes(ConnectionView.All, finished), "finished");
        }

        /// <summary>Opens real sockets on this computer and looks for them in the tables.</summary>
        [Test]
        static void RealSocketsAppearWithTheirProcess()
        {
            int self;
            using (var process = Process.GetCurrentProcess()) self = process.Id;
            var listener = new TcpListener(IPAddress.Loopback, 0);
            listener.Start();
            try
            {
                int port = ((IPEndPoint)listener.LocalEndpoint).Port;
                using (var client = new TcpClient())
                using (var udp = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0)))
                {
                    client.Connect(IPAddress.Loopback, port);
                    using (listener.AcceptTcpClient())
                    {
                        int udpPort = ((IPEndPoint)udp.Client.LocalEndPoint).Port;
                        var all = ConnectionReader.Read();
                        Assert.True(all.Exists(c => !c.Udp && c.State == ConnectionState.Listening &&
                            c.LocalPort == port && c.ProcessId == self && c.RemoteAddress == null), "listener");
                        Assert.True(all.Exists(c => c.State == ConnectionState.Established && c.RemotePort == port &&
                            c.ProcessId == self && IPAddress.Loopback.Equals(c.RemoteAddress)), "connection");
                        Assert.True(all.Exists(c => c.Udp && c.LocalPort == udpPort && c.ProcessId == self), "udp");
                    }
                }
            }
            finally
            {
                listener.Stop();
            }

            var info = ProgramReader.Read(new[] { self })[self];
            Assert.True(info.Name.Length > 0, "dastur nomi yo'q");
            Assert.True(info.Path.EndsWith("Tests.exe", StringComparison.OrdinalIgnoreCase), "yo'l: " + info.Path);
        }

        [Test]
        static void DnsCacheCanBeRead()
        {
            // The cache may be empty, so only the call itself and its time are reported
            var clock = Stopwatch.StartNew();
            var names = DnsCacheReader.Read();
            Console.WriteLine("        DNS keshida " + names.Count + " ta manzil, " + clock.ElapsedMilliseconds + " ms");
        }
    }
}
