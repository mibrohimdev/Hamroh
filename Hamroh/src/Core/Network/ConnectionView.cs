namespace Hamroh.Core.Network
{
    /// <summary>The filters of the connection list, in the order of its drop-down.</summary>
    public enum ConnectionView
    {
        Internet,
        Local,
        OpenPorts,
        All
    }

    public static class ConnectionViews
    {
        public static bool Includes(ConnectionView view, Connection c)
        {
            if (c.IsOpenPort) return view == ConnectionView.OpenPorts || view == ConnectionView.All;
            // Finished connections linger for a while and no longer belong to a process
            if (c.State == ConnectionState.TimeWait || c.State == ConnectionState.Closed ||
                c.State == ConnectionState.DeleteTcb) return false;
            switch (view)
            {
                case ConnectionView.Internet: return c.Scope == IpScope.Internet;
                case ConnectionView.Local:
                    return c.Scope == IpScope.LocalNetwork || c.Scope == IpScope.ThisComputer;
                case ConnectionView.All: return true;
                default: return false;
            }
        }
    }
}
