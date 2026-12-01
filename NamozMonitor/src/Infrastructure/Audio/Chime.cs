using System;
using System.IO;
using System.Media;
using System.Text;
using NamozMonitor.Infrastructure.Diagnostics;

namespace NamozMonitor.Infrastructure.Audio
{
    /// <summary>
    /// The app's own notification sound: a short bell melody generated in code, so no audio file is needed.
    /// Toasts of an unpackaged app can only use Windows system sounds, so the app plays this one itself.
    /// </summary>
    public static class Chime
    {
        const int SampleRate = 44100;
        const double NoteGap = 0.28;    // seconds between note starts
        const double Length = 2.6;
        // E5, G#5, B5, E6
        static readonly double[] Notes = { 659.25, 830.61, 987.77, 1318.51 };

        // Kept alive because playback is asynchronous
        static SoundPlayer player;

        public static void Play()
        {
            try
            {
                if (player == null)
                {
                    var created = new SoundPlayer(new MemoryStream(BuildWav()));
                    created.Load();
                    player = created;
                }
                player.Play();
            }
            // A missing or broken audio device must not stop the notification
            catch (InvalidOperationException ex) { ErrorLog.Write(ex); }
            catch (TimeoutException ex) { ErrorLog.Write(ex); }
        }

        public static void Stop()
        {
            if (player != null) player.Stop();
        }

        /// <summary>16-bit mono PCM WAV.</summary>
        public static byte[] BuildWav()
        {
            var mix = new double[(int)(SampleRate * Length)];
            for (int n = 0; n < Notes.Length; n++)
            {
                int start = (int)(SampleRate * NoteGap * n);
                for (int i = start; i < mix.Length; i++)
                {
                    double t = (double)(i - start) / SampleRate;
                    // A short attack avoids a click; the overtone fades faster, like a bell
                    double envelope = Math.Min(1, t / 0.005) * Math.Exp(-3.2 * t);
                    double phase = 2 * Math.PI * Notes[n] * t;
                    mix[i] += envelope * (Math.Sin(phase) + 0.35 * Math.Exp(-4 * t) * Math.Sin(2.76 * phase));
                }
            }

            double peak = 0;
            foreach (double v in mix) peak = Math.Max(peak, Math.Abs(v));
            int fade = SampleRate / 10;

            var stream = new MemoryStream();
            using (var w = new BinaryWriter(stream))
            {
                int dataBytes = mix.Length * 2;
                w.Write(Encoding.ASCII.GetBytes("RIFF"));
                w.Write(36 + dataBytes);
                w.Write(Encoding.ASCII.GetBytes("WAVEfmt "));
                w.Write(16);                // format chunk size
                w.Write((short)1);          // PCM
                w.Write((short)1);          // mono
                w.Write(SampleRate);
                w.Write(SampleRate * 2);    // bytes per second
                w.Write((short)2);          // bytes per sample frame
                w.Write((short)16);         // bits per sample
                w.Write(Encoding.ASCII.GetBytes("data"));
                w.Write(dataBytes);
                for (int i = 0; i < mix.Length; i++)
                {
                    // The end fades to silence
                    double tail = Math.Min(1.0, (double)(mix.Length - 1 - i) / fade);
                    w.Write((short)(mix[i] / peak * 0.85 * tail * short.MaxValue));
                }
            }
            return stream.ToArray();
        }
    }
}
