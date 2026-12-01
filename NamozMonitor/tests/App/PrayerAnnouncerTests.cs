using System;
using System.Collections.Generic;
using NamozMonitor.App;
using NamozMonitor.Core.Configuration;
using NamozMonitor.Core.Notifications;
using NamozMonitor.Core.Prayers;

namespace NamozMonitor.Tests
{
    static class PrayerAnnouncerTests
    {
        sealed class FakeNotifier : INotifier
        {
            public readonly List<Notification> Shown = new List<Notification>();
            public void Show(Notification notification) { Shown.Add(notification); }
        }

        sealed class FakeAudio : IAudioPlayer
        {
            public string Played;
            public bool Play(string file) { Played = file; return true; }
        }

        static readonly DateTime Date = new DateTime(2026, 11, 30);

        /// <summary>Announces Asr and returns what was shown and played.</summary>
        static FakeNotifier Announce(Settings settings, bool reminder, FakeAudio audio)
        {
            var notifier = new FakeNotifier();
            var scheduler = new PrayerScheduler(settings, d => 5.0);
            scheduler.Update(Date);
            var asr = scheduler.Today[PrayerSlot.Asr];
            var due = new PrayerEvent { Prayer = PrayerSlot.Asr, Time = asr, Reminder = reminder };
            new PrayerAnnouncer(settings, scheduler, notifier, audio)
                .Announce(due, reminder ? asr.AddMinutes(-10) : asr);
            return notifier;
        }

        [Test]
        static void ReminderStaysUntilThePrayerAndDoesNotPlayTheAzan()
        {
            var audio = new FakeAudio();
            var shown = Announce(new Settings(), true, audio).Shown;
            Assert.Equal(1, shown.Count);
            Assert.Equal("Asr namoziga 10 daqiqa qoldi", shown[0].Title);
            Assert.True(shown[0].Stay && shown[0].Sound, "ovozli va ekranda qoladigan bo'lishi kerak");
            Assert.Equal<string>(null, audio.Played);
        }

        [Test]
        static void NotificationIsSilentWhileTheAzanPlays()
        {
            using (var temp = new TempFolder())
            {
                var settings = new Settings { AzanFile = temp.File("azon.mp3") };
                System.IO.File.WriteAllText(settings.AzanFile, "");
                var audio = new FakeAudio();
                var shown = Announce(settings, false, audio).Shown;
                Assert.Equal(settings.AzanFile, audio.Played);
                Assert.Equal(false, shown[0].Sound);
                Assert.True(shown[0].Expires > Date, "keyingi vaqtda eskirishi kerak");
            }
        }

        [Test]
        static void AzanPlaysEvenWhenNotificationsAreOff()
        {
            using (var temp = new TempFolder())
            {
                var settings = new Settings { Notifications = false, AzanFile = temp.File("azon.mp3") };
                System.IO.File.WriteAllText(settings.AzanFile, "");
                var audio = new FakeAudio();
                Assert.Equal(0, Announce(settings, false, audio).Shown.Count);
                Assert.Equal(settings.AzanFile, audio.Played);
            }
        }
    }
}
