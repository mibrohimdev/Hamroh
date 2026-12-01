namespace Hamroh.Core.Network
{
    /// <summary>
    /// TCP states with the numbers that Windows uses (MIB_TCP_STATE).
    /// UDP has no states; its sockets are reported as None.
    /// </summary>
    public enum ConnectionState
    {
        None = 0,
        Closed = 1,
        Listening = 2,
        SynSent = 3,
        SynReceived = 4,
        Established = 5,
        FinWait1 = 6,
        FinWait2 = 7,
        CloseWait = 8,
        Closing = 9,
        LastAck = 10,
        TimeWait = 11,
        DeleteTcb = 12
    }
}
