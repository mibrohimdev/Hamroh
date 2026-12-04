using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using Hamroh.Core.Network;

namespace Hamroh.Infrastructure.Network
{
    /// <summary>
    /// Reads the TCP and UDP tables of Windows. No administrator rights are needed,
    /// and nothing is sent over the network.
    /// </summary>
    public static class ConnectionReader
    {
        [DllImport("iphlpapi.dll")]
        static extern uint GetExtendedTcpTable(IntPtr table, ref int size, bool order, int family, int tableClass, uint reserved);
        [DllImport("iphlpapi.dll")]
        static extern uint GetExtendedUdpTable(IntPtr table, ref int size, bool order, int family, int tableClass, uint reserved);
        [DllImport("iphlpapi.dll")]
        static extern uint GetPerTcpConnectionEStats(byte[] row, int type, IntPtr rw, uint rwVersion, uint rwSize,
            [Out] byte[] ros, uint rosVersion, uint rosSize, IntPtr rod, uint rodVersion, uint rodSize);
        [DllImport("iphlpapi.dll")]
        static extern uint GetPerTcp6ConnectionEStats(byte[] row, int type, IntPtr rw, uint rwVersion, uint rwSize,
            [Out] byte[] ros, uint rosVersion, uint rosSize, IntPtr rod, uint rodVersion, uint rodSize);

        // TCP_ESTATS_TYPE.TcpConnectionEstatsSynOpts. Its TCP_ESTATS_SYN_OPTS_ROS_v0 starts with
        // ActiveOpen, which is true if this computer opened the connection. Windows keeps it for
        // every connection, so nothing has to be switched on and no rights are needed
        const int SynOptions = 0;
        const int SynOptionsSize = 12;
        // Row sizes of the MIB_TCPROW and MIB_TCP6ROW structures that identify a connection
        const int Tcp4KeySize = 20, Tcp6KeySize = 52;

        const int IPv4 = 2, IPv6 = 23;
        const int TcpOwnerPidAll = 5, UdpOwnerPid = 1;
        const uint Success = 0, InsufficientBuffer = 122;

        // Row sizes of the MIB_*ROW_OWNER_PID structures
        const int Tcp4Size = 24, Tcp6Size = 56, Udp4Size = 12, Udp6Size = 28;

        public static List<Connection> Read()
        {
            var list = new List<Connection>();
            Parse(list, Table(true, IPv4), Tcp4Size, Tcp4);
            Parse(list, Table(true, IPv6), Tcp6Size, Tcp6);
            Parse(list, Table(false, IPv4), Udp4Size, Udp4);
            Parse(list, Table(false, IPv6), Udp6Size, Udp6);
            return list;
        }

        /// <summary>A copy of one table: a row count followed by the rows. Null if it can't be read.</summary>
        static byte[] Table(bool tcp, int family)
        {
            int size = 0;
            IntPtr buffer = IntPtr.Zero;
            try
            {
                // The table can grow between asking for its size and reading it
                for (int attempt = 0; attempt < 5; attempt++)
                {
                    uint result = tcp
                        ? GetExtendedTcpTable(buffer, ref size, false, family, TcpOwnerPidAll, 0)
                        : GetExtendedUdpTable(buffer, ref size, false, family, UdpOwnerPid, 0);
                    if (result == Success && buffer != IntPtr.Zero)
                    {
                        var bytes = new byte[size];
                        Marshal.Copy(buffer, bytes, 0, size);
                        return bytes;
                    }
                    if (result != InsufficientBuffer) return null;
                    if (buffer != IntPtr.Zero) Marshal.FreeHGlobal(buffer);
                    buffer = IntPtr.Zero;
                    size += 4096;
                    buffer = Marshal.AllocHGlobal(size);
                }
                return null;
            }
            finally
            {
                if (buffer != IntPtr.Zero) Marshal.FreeHGlobal(buffer);
            }
        }

        static void Parse(List<Connection> list, byte[] table, int rowSize, Func<byte[], int, Connection> row)
        {
            if (table == null || table.Length < 4) return;
            int count = BitConverter.ToInt32(table, 0);
            for (int i = 0; i < count && 4 + (i + 1) * rowSize <= table.Length; i++)
                list.Add(row(table, 4 + i * rowSize));
        }

        static Connection Tcp4(byte[] t, int at)
        {
            var state = (ConnectionState)BitConverter.ToInt32(t, at);
            var connection = Tcp(state,
                Address(t, at + 4, 4), Port(t, at + 8),
                Address(t, at + 12, 4), Port(t, at + 16),
                BitConverter.ToInt32(t, at + 20));
            if (HasDirection(state))
            {
                // MIB_TCPROW is the start of the table row
                var key = new byte[Tcp4KeySize];
                Array.Copy(t, at, key, 0, key.Length);
                var answer = new byte[SynOptionsSize];
                uint result = GetPerTcpConnectionEStats(key, SynOptions, IntPtr.Zero, 0, 0,
                    answer, 0, SynOptionsSize, IntPtr.Zero, 0, 0);
                connection.ReportedDirection = Direction(result, answer);
                connection.WindowsRow = key;
            }
            return connection;
        }

        static Connection Tcp6(byte[] t, int at)
        {
            var state = (ConnectionState)BitConverter.ToInt32(t, at + 48);
            var connection = Tcp(state,
                Address(t, at, 16), Port(t, at + 20),
                Address(t, at + 24, 16), Port(t, at + 44),
                BitConverter.ToInt32(t, at + 52));
            if (HasDirection(state))
            {
                // MIB_TCP6ROW is the state followed by both ends, which start the table row
                var key = new byte[Tcp6KeySize];
                Array.Copy(t, at + 48, key, 0, 4);
                Array.Copy(t, at, key, 4, 48);
                var answer = new byte[SynOptionsSize];
                uint result = GetPerTcp6ConnectionEStats(key, SynOptions, IntPtr.Zero, 0, 0,
                    answer, 0, SynOptionsSize, IntPtr.Zero, 0, 0);
                connection.ReportedDirection = Direction(result, answer);
                connection.WindowsRow = key;
            }
            return connection;
        }

        /// <summary>A listening port has no direction; Windows can't answer for a finished connection.</summary>
        static bool HasDirection(ConnectionState state)
        {
            return state != ConnectionState.Listening && state != ConnectionState.TimeWait;
        }

        /// <summary>The call fails if the connection closed after the table was read.</summary>
        static ConnectionDirection Direction(uint result, byte[] answer)
        {
            if (result != Success) return ConnectionDirection.None;
            return answer[0] != 0 ? ConnectionDirection.Outgoing : ConnectionDirection.Incoming;
        }

        static Connection Tcp(ConnectionState state, IPAddress local, int localPort, IPAddress remote, int remotePort, int pid)
        {
            // A listening port has no other end; Windows leaves meaningless values there
            bool listening = state == ConnectionState.Listening;
            return new Connection
            {
                State = state,
                LocalAddress = local,
                LocalPort = localPort,
                RemoteAddress = listening ? null : remote,
                RemotePort = listening ? 0 : remotePort,
                ProcessId = pid
            };
        }

        static Connection Udp4(byte[] t, int at)
        {
            return new Connection
            {
                Udp = true,
                LocalAddress = Address(t, at, 4),
                LocalPort = Port(t, at + 4),
                ProcessId = BitConverter.ToInt32(t, at + 8)
            };
        }

        static Connection Udp6(byte[] t, int at)
        {
            return new Connection
            {
                Udp = true,
                LocalAddress = Address(t, at, 16),
                LocalPort = Port(t, at + 20),
                ProcessId = BitConverter.ToInt32(t, at + 24)
            };
        }

        static IPAddress Address(byte[] t, int at, int length)
        {
            var bytes = new byte[length];
            Array.Copy(t, at, bytes, 0, length);
            var address = new IPAddress(bytes);
            return address.AddressFamily == AddressFamily.InterNetworkV6 && address.IsIPv4MappedToIPv6
                ? new IPAddress(new[] { bytes[12], bytes[13], bytes[14], bytes[15] })
                : address;
        }

        /// <summary>The port is stored in network byte order in the first two bytes.</summary>
        static int Port(byte[] t, int at)
        {
            return (t[at] << 8) | t[at + 1];
        }
    }
}
