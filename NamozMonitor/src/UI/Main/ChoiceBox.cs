using System;
using System.Windows.Controls;

namespace NamozMonitor.UI.Main
{
    /// <summary>
    /// A drop-down list whose items are translated. Selection events are ignored while the
    /// list is being refilled, so only the user's choices are reported.
    /// </summary>
    sealed class ChoiceBox
    {
        readonly ComboBox box;
        readonly Func<string[]> items;
        readonly Func<int> selected;
        bool refreshing;

        public ChoiceBox(ComboBox box, Func<string[]> items, Func<int> selected, Action<int> chosen)
        {
            this.box = box;
            this.items = items;
            this.selected = selected;
            box.SelectionChanged += delegate
            {
                if (!refreshing && box.SelectedIndex >= 0) chosen(box.SelectedIndex);
            };
        }

        /// <summary>Fills the list in the current language.</summary>
        public void Refresh()
        {
            // Read first: clearing the list also clears its selection
            int index = selected();
            var texts = items();
            refreshing = true;
            box.Items.Clear();
            foreach (var text in texts) box.Items.Add(text);
            box.SelectedIndex = index;
            refreshing = false;
        }
    }
}
