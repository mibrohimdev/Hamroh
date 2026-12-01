using System.ComponentModel;
using Hamroh.Core.Network;

namespace Hamroh.UI.Main.Pages
{
    /// <summary>
    /// One line of the connection list. A row is updated in place, so the selection and the
    /// scroll position survive a refresh.
    /// </summary>
    public sealed class ConnectionRow : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        public readonly string Key;
        public Connection Connection;
        public string Path = "";

        public string Program { get; private set; }
        public string Address { get; private set; }
        public string State { get; private set; }
        public string Detail { get; private set; }
        public string Info { get; private set; }

        public ConnectionRow(string key)
        {
            Key = key;
        }

        public void Set(string program, string address, string state, string detail, string info)
        {
            if (program == Program && address == Address && state == State && detail == Detail && info == Info) return;
            Program = program;
            Address = address;
            State = state;
            Detail = detail;
            Info = info;
            // An empty name means that every property may have changed
            if (PropertyChanged != null) PropertyChanged(this, new PropertyChangedEventArgs(""));
        }
    }
}
