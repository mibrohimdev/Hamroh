namespace Hamroh.Core.Reminders
{
    /// <summary>A reminder that should be shown now.</summary>
    public sealed class ReminderAlert
    {
        public Reminder Reminder;
        public Occurrence Occurrence;
        /// <summary>It came due a while ago, for example while the computer was asleep.</summary>
        public bool Missed;
    }
}
