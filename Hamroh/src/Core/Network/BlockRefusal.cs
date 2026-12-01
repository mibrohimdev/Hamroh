namespace Hamroh.Core.Network
{
    /// <summary>Why something must not be blocked. The numbers are exit codes of the helper.</summary>
    public enum BlockRefusal
    {
        None = 0,
        /// <summary>Not an IP address, or not a full path to an .exe file on this computer.</summary>
        Invalid = 10,
        /// <summary>This computer itself, or an address shared by many devices.</summary>
        OwnOrSpecialAddress = 11,
        /// <summary>The router, a DNS server or the DHCP server: blocking it cuts the connection.</summary>
        NetworkService = 12,
        /// <summary>A program of Windows.</summary>
        SystemProgram = 13,
        /// <summary>Hamroh or its helper.</summary>
        OwnProgram = 14
    }
}
