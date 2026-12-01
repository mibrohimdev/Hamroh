using NamozMonitor.Infrastructure.Audio;
using NamozMonitor.Infrastructure.Notifications;

namespace NamozMonitor.Tests
{
    static class NotificationTests
    {
        [Test]
        static void ToastXmlIsValidAndKeepsText()
        {
            var xml = new System.Xml.XmlDocument();
            xml.LoadXml(WindowsToast.BuildXml("Bo'sh <&>", "\"Shom\" · 17:00"));
            var texts = xml.GetElementsByTagName("text");
            Assert.Equal("Bo'sh <&>", texts[0].InnerText);
            Assert.Equal("\"Shom\" · 17:00", texts[1].InnerText);
        }

        [Test]
        static void ToastIsSilentBecauseTheAppPlaysItsOwnSound()
        {
            var xml = new System.Xml.XmlDocument();
            xml.LoadXml(WindowsToast.BuildXml("a", "b"));
            var audio = (System.Xml.XmlElement)xml.GetElementsByTagName("audio")[0];
            Assert.Equal("true", audio.GetAttribute("silent"));
        }

        [Test]
        static void ChimeIsAPlayableWav()
        {
            using (var player = new System.Media.SoundPlayer(new System.IO.MemoryStream(Chime.BuildWav())))
                player.Load();  // throws if the WAV is malformed
        }
    }
}
