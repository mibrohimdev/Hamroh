using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using NamozMonitor.Localization;

namespace NamozMonitor.UI.Main.Sections
{
    /// <summary>The azan files and their volume.</summary>
    sealed class AzanSection : SettingsSection
    {
        readonly List<Action> fileLabels = new List<Action>();

        public AzanSection(SettingsContext context) : base(context)
        {
            Toggle("AzanCheck", Settings.Azan, v =>
            {
                Settings.Azan = v;
                if (!v) Events.OnAzanStopRequested();
            });
            Toggle("FajrSilentCheck", Settings.FajrSilent, v => Settings.FajrSilent = v);
            BindFile("Azan", "AzanEmpty", () => Settings.AzanFile, v => Settings.AzanFile = v);
            BindFile("Fajr", "FajrEmpty", () => Settings.FajrAzanFile, v => Settings.FajrAzanFile = v);
            BindVolume();
            Find<Button>("AzanTest").Click += delegate { Events.OnAzanTestRequested(); };
            Find<Button>("AzanStop").Click += delegate { Events.OnAzanStopRequested(); };
        }

        public override void ApplyLanguage()
        {
            base.ApplyLanguage();
            foreach (var refresh in fileLabels) refresh();
        }

        void BindVolume()
        {
            var slider = Find<Slider>("VolumeSlider");
            var text = Find<TextBlock>("VolumeText");
            slider.Value = Settings.AzanVolume;
            text.Text = Settings.AzanVolume + "%";
            slider.ValueChanged += delegate
            {
                int value = (int)Math.Round(slider.Value);
                if (value == Settings.AzanVolume) return;
                Settings.AzanVolume = value;
                text.Text = value + "%";
                Commit();
            };
        }

        void BindFile(string prefix, string emptyKey, Func<string> get, Action<string> set)
        {
            var label = Find<TextBlock>(prefix + "Name");
            Action refresh = () =>
            {
                string file = get();
                if (string.IsNullOrEmpty(file)) label.Text = L.T(emptyKey);
                else label.Text = File.Exists(file) ? Path.GetFileName(file) : L.T("FileMissing");
                label.ToolTip = string.IsNullOrEmpty(file) ? null : file;
            };
            fileLabels.Add(refresh);
            Action<string> change = file =>
            {
                set(file);
                refresh();
                Commit();
            };
            Find<Button>(prefix + "Pick").Click += delegate
            {
                var dialog = new OpenFileDialog
                {
                    Title = L.T("PickAzanTitle"),
                    Filter = L.T("AudioFiles") + "|*.mp3;*.wav;*.m4a;*.wma"
                };
                if (dialog.ShowDialog(Window.GetWindow(label)) == true) change(dialog.FileName);
            };
            Find<Button>(prefix + "Clear").Click += delegate { change(""); };
        }
    }
}
