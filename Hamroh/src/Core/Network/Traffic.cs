namespace Hamroh.Core.Network
{
    /// <summary>Downloaded and uploaded bytes.</summary>
    public struct Traffic
    {
        public long Down, Up;

        public long Total { get { return Down + Up; } }
    }
}
