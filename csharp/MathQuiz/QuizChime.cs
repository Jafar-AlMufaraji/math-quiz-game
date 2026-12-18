using System.Media;

namespace MathQuiz;

internal sealed class QuizChime : IDisposable
{
    private readonly MemoryStream wave = new();
    private readonly SoundPlayer player;

    public QuizChime(double gain, double spacing, params double[] notes)
    {
        const int rate = 22050;
        int samples = (int)(rate * (0.42 + spacing * (notes.Length - 1)));
        using (var writer = new BinaryWriter(wave, System.Text.Encoding.UTF8, leaveOpen: true))
        {
            writer.Write("RIFF"u8);
            writer.Write(36 + samples * 2);
            writer.Write("WAVEfmt "u8);
            writer.Write(16);
            writer.Write((short)1); // PCM
            writer.Write((short)1); // Mono
            writer.Write(rate);
            writer.Write(rate * 2);
            writer.Write((short)2);
            writer.Write((short)16);
            writer.Write("data"u8);
            writer.Write(samples * 2);
            for (int i = 0; i < samples; i++)
            {
                double value = 0;
                for (int j = 0; j < notes.Length; j++)
                {
                    double t = (double)i / rate - j * spacing;
                    if (t <= 0) continue;
                    double phase = Math.Tau * notes[j] * t;
                    double envelope = (1 - Math.Exp(-260 * t)) * Math.Exp(-12 * t);
                    value += envelope * (Math.Sin(phase) + 0.16 * Math.Sin(2 * phase) * Math.Exp(-14 * t));
                }
                double fade = Math.Min(1, (samples - i - 1) / 900.0);
                writer.Write((short)(short.MaxValue * Math.Clamp(value * gain * fade, -1, 1)));
            }
        }
        wave.Position = 0;
        player = new SoundPlayer(wave);
        player.Load();
    }

    public void Play() => player.Play();
    public void Stop() => player.Stop();

    public void Dispose()
    {
        player.Dispose();
        wave.Dispose();
    }
}