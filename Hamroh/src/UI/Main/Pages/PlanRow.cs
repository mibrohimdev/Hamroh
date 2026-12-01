namespace Hamroh.UI.Main.Pages
{
    /// <summary>One line of a list on the plans page.</summary>
    public sealed class PlanRow
    {
        public string Left { get; private set; }
        public string Title { get; private set; }
        public string Detail { get; private set; }
        public string Right { get; private set; }
        /// <summary>The reminder or task behind the line; null for a prayer time.</summary>
        public readonly object Item;

        public PlanRow(string left, string title, string detail, string right, object item)
        {
            Left = left;
            Title = title;
            Detail = detail;
            Right = right;
            Item = item;
        }
    }
}
