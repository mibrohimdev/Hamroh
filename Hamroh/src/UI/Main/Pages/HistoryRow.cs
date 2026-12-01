namespace Hamroh.UI.Main.Pages
{
    /// <summary>One line of the history list.</summary>
    public sealed class HistoryRow
    {
        public string Program { get; private set; }
        public string Address { get; private set; }
        public string Time { get; private set; }
        public string Detail { get; private set; }

        public HistoryRow(string program, string address, string time, string detail)
        {
            Program = program;
            Address = address;
            Time = time;
            Detail = detail;
        }
    }
}
