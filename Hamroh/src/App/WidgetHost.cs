using System;
using System.Windows;
using System.Windows.Controls;
using Hamroh.Infrastructure.Audio;
using Hamroh.Infrastructure.Storage;
using Hamroh.Localization;
using Hamroh.UI.Widget;

namespace Hamroh.App
{
    /// <summary>Creates and closes the taskbar widget according to the settings.</summary>
    sealed class WidgetHost
    {
        readonly SettingsStore store;
        readonly AzanPlayer azan;
        readonly Action open, hide, exit;
        readonly Action<WidgetPart> clicked;
        TaskbarWidget widget;

        public WidgetHost(SettingsStore store, AzanPlayer azan, Action<WidgetPart> clicked, Action open, Action hide,
            Action exit)
        {
            this.store = store;
            this.azan = azan;
            this.clicked = clicked;
            this.open = open;
            this.hide = hide;
            this.exit = exit;
        }

        public void Apply()
        {
            if (!store.Settings.Widget) Close();
            else if (widget == null)
            {
                widget = new TaskbarWidget(store);
                widget.Clicked += clicked;
                widget.ContextMenu = Menu();
                widget.Show();
            }
        }

        public void ApplyLanguage()
        {
            if (widget != null) widget.ContextMenu = Menu();
        }

        public void Update(WidgetValues values)
        {
            if (widget == null) return;
            widget.SetValues(values);
            widget.Reposition();
        }

        public void Close()
        {
            if (widget == null) return;
            widget.Close();
            widget = null;
        }

        ContextMenu Menu()
        {
            var menu = new ContextMenu();
            menu.Items.Add(Item(L.T("Open"), open));
            menu.Items.Add(Item(L.T("HideWidget"), hide));
            menu.Items.Add(Item(L.T("ResetPosition"), ResetPosition));
            var stopItem = Item(L.T("StopAzan"), azan.Stop);
            menu.Items.Add(stopItem);
            menu.Opened += delegate { stopItem.Visibility = azan.IsPlaying ? Visibility.Visible : Visibility.Collapsed; };
            menu.Items.Add(Item(L.T("Exit"), exit));
            return menu;
        }

        void ResetPosition()
        {
            store.Settings.WidgetOffset = 0;
            store.Save();
            widget.Reposition();
        }

        static MenuItem Item(string header, Action action)
        {
            var item = new MenuItem { Header = header };
            item.Click += delegate { action(); };
            return item;
        }
    }
}
