namespace Hamroh.Core.Reminders
{
    /// <summary>How often a reminder comes back, in the order of the editor's drop-down.</summary>
    public enum Repeat
    {
        Once,
        Daily,
        /// <summary>On chosen days of the week.</summary>
        Weekly,
        Monthly,
        Yearly
    }
}
