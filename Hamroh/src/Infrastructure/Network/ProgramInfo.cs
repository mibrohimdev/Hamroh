namespace Hamroh.Infrastructure.Network
{
    /// <summary>The program behind a process id.</summary>
    public struct ProgramInfo
    {
        public string Name;
        /// <summary>Empty when Windows doesn't allow reading it, as for some system processes.</summary>
        public string Path;
    }
}
