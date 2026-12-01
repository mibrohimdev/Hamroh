using System;

namespace Hamroh.Core.Reminders
{
    /// <summary>Something to do without a set time.</summary>
    public sealed class TaskItem
    {
        public string Id = Guid.NewGuid().ToString("N");
        public string Title = "";
        public TaskPriority Priority = TaskPriority.Normal;
        public DateTime Created;
        /// <summary>DateTime.MinValue while it is not done.</summary>
        public DateTime DoneAt;

        public bool Done { get { return DoneAt != DateTime.MinValue; } }
    }
}
