using System;
using NamozMonitor.Core.Configuration;
using NamozMonitor.Core.Notifications;
using NamozMonitor.Core.Prayers;
using NamozMonitor.Infrastructure.Audio;
using NamozMonitor.Localization;

namespace NamozMonitor.App
{
    /// <summary>Turns a due prayer event into a notification and the azan.</summary>
    public sealed class PrayerAnnouncer
    {
        // Prayer notifications share one tag: a new one replaces the outdated one
        const string Tag = "namoz";

        readonly Settings settings;
        readonly PrayerScheduler scheduler;
        readonly INotifier notifier;
        readonly IAudioPlayer azan;

        public PrayerAnnouncer(Settings settings, PrayerScheduler scheduler, INotifier notifier, IAudioPlayer azan)
        {
            this.settings = settings;
            this.scheduler = scheduler;
            this.notifier = notifier;
            this.azan = azan;
        }

        public void Announce(PrayerEvent due, DateTime now)
        {
            if (due.Reminder) Remind(due, now);
            else Begin(due, now);
        }

        void Remind(PrayerEvent due, DateTime now)
        {
            if (!settings.Notifications) return;
            string title = PrayerMessages.Title(due, PrayerTimeText.MinutesLeft(due.Time, now));
            string body = L.F(due.Sahar ? "SaharBody" : "ReminderBody", due.Time.ToString("HH:mm"));
            Show(title, body, settings.Sound, due.Time);
        }

        void Begin(PrayerEvent due, DateTime now)
        {
            // The azan plays even if notifications are off; when it plays, the toast is silent
            string file = AzanPlayer.FileFor(settings, due.Prayer);
            bool playing = file != null && azan.Play(file);
            if (!settings.Notifications) return;
            Show(PrayerMessages.Title(due, 0), L.CityName(settings.City) + " · " + due.Time.ToString("HH:mm"),
                settings.Sound && !playing, scheduler.Status(now).NextTime);
        }

        void Show(string title, string body, bool sound, DateTime expires)
        {
            notifier.Show(new Notification(title, body, sound) { Stay = true, Tag = Tag, Expires = expires });
        }
    }
}
