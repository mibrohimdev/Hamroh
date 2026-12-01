using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Hamroh.Core.Reminders;
using Hamroh.Localization;

namespace Hamroh.UI.Main.Pages
{
    /// <summary>Tasks without a time: open ones by priority, then the finished ones.</summary>
    sealed class TaskListView : ILocalized
    {
        readonly Planner planner;
        readonly ListBox list;
        readonly TextBox title;
        readonly CheckBox showDone;
        readonly TextBlock status;
        readonly Button done, delete, clearDone;
        readonly ChoiceBox priorityBox;
        TaskPriority priority = TaskPriority.Normal;

        public TaskListView(FrameworkElement root, Planner planner)
        {
            this.planner = planner;
            list = (ListBox)root.FindName("TaskRows");
            title = (TextBox)root.FindName("TaskTitleBox");
            showDone = (CheckBox)root.FindName("ShowDoneCheck");
            status = (TextBlock)root.FindName("TaskStatus");
            done = (Button)root.FindName("TaskDoneButton");
            delete = (Button)root.FindName("DeleteTaskButton");
            clearDone = (Button)root.FindName("ClearDoneButton");
            priorityBox = new ChoiceBox((ComboBox)root.FindName("TaskPriorityBox"),
                () => new[] { L.T("PriorityLow"), L.T("PriorityNormal"), L.T("PriorityHigh") },
                () => (int)priority,
                index => priority = (TaskPriority)index);

            ((Button)root.FindName("AddTaskButton")).Click += delegate { Add(); };
            title.KeyDown += (s, e) => { if (e.Key == Key.Enter) Add(); };
            showDone.Checked += delegate { Show(); };
            showDone.Unchecked += delegate { Show(); };
            list.SelectionChanged += delegate { EnableButtons(); };
            done.Click += delegate
            {
                var task = Selected;
                if (task == null) return;
                planner.SetDone(task, !task.Done, DateTime.Now);
                Show();
            };
            delete.Click += delegate
            {
                var task = Selected;
                if (task == null || !ReminderList.Confirm(root, L.F("ConfirmDelete", task.Title))) return;
                planner.Remove(task);
                Show();
            };
            clearDone.Click += delegate
            {
                if (!ReminderList.Confirm(root, L.T("ConfirmClearDone"))) return;
                planner.RemoveDoneTasks();
                Show();
            };
        }

        TaskItem Selected
        {
            get
            {
                var row = list.SelectedItem as PlanRow;
                return row == null ? null : row.Item as TaskItem;
            }
        }

        void Add()
        {
            string text = title.Text.Trim();
            if (text.Length == 0) return;
            planner.Add(new TaskItem { Title = text, Priority = priority, Created = DateTime.Now });
            title.Text = "";
            Show();
        }

        public void ApplyLanguage()
        {
            priorityBox.Refresh();
            Show();
        }

        public void Show()
        {
            var selected = Selected;
            var tasks = new List<TaskItem>(planner.Tasks);
            tasks.Sort(Compare);
            int open = 0;
            list.Items.Clear();
            foreach (var task in tasks)
            {
                if (!task.Done) open++;
                else if (showDone.IsChecked != true) continue;
                string detail = task.Done
                    ? L.F("DoneOn", ReminderText.Date(task.DoneAt))
                    : L.T("Priority" + task.Priority);
                var row = new PlanRow(null, task.Title, detail, task.Done ? L.T("StateDone") : "", task);
                list.Items.Add(row);
                if (task == selected) list.SelectedItem = row;
            }
            status.Text = planner.Tasks.Count == 0 ? L.T("TasksEmpty") : L.F("TasksLeft", open);
            EnableButtons();
        }

        /// <summary>Open before done; important first; then the older first.</summary>
        static int Compare(TaskItem a, TaskItem b)
        {
            if (a.Done != b.Done) return a.Done ? 1 : -1;
            if (a.Done) return b.DoneAt.CompareTo(a.DoneAt);
            return a.Priority != b.Priority ? b.Priority.CompareTo(a.Priority) : a.Created.CompareTo(b.Created);
        }

        void EnableButtons()
        {
            var task = Selected;
            done.IsEnabled = delete.IsEnabled = task != null;
            done.Content = L.T(task != null && task.Done ? "TaskReopen" : "ReminderDone");
            clearDone.IsEnabled = planner.Tasks.Exists(t => t.Done);
        }
    }
}
