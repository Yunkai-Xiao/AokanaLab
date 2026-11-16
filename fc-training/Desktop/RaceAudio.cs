using FC.Core;
using Raylib_cs;

namespace CoastalFlight;

internal sealed class RaceAudio : IDisposable
{
    private readonly Dictionary<FlightCue, Sound> cues = new();
    private readonly Sound wind;
    private readonly bool ready;
    private bool playing;

    public RaceAudio(bool enable)
    {
        if (!enable) return;
        Raylib.InitAudioDevice();
        ready = Raylib.IsAudioDeviceReady();
        if (!ready) return;
        foreach (var cue in new[] { FlightCue.Buoy, FlightCue.Back, FlightCue.Rebound })
            cues.Add(cue, Load(cue.ToString()));
        wind = Load("Wind");
    }

    private static Sound Load(string name)
    {
        using var source = typeof(RaceAudio).Assembly.GetManifestResourceStream($"CoastalFlight.Audio.{name}.wav")
            ?? throw new FileNotFoundException($"Missing race sound {name}.");
        using var bytes = new MemoryStream();
        source.CopyTo(bytes);
        var wave = Raylib.LoadWaveFromMemory(".wav", bytes.ToArray());
        try { return Raylib.LoadSoundFromWave(wave); }
        finally { Raylib.UnloadWave(wave); }
    }

    public void Update(FlightSession flight)
    {
        if (!ready) return;
        if (flight.MatchOver) { Silence(); return; }
        playing = true;
        var mix = new FlightSoundMix(flight);
        if (mix.Cue != FlightCue.None)
        {
            var sound = cues[mix.Cue];
            Raylib.SetSoundPitch(sound, mix.CuePitch);
            // Raylib's mixer puts a pan of zero on the right channel.
            Raylib.SetSoundPan(sound, .5f - .5f * mix.CuePan);
            Raylib.SetSoundVolume(sound, mix.CueVolume);
            Raylib.PlaySound(sound);
        }
        Raylib.SetSoundVolume(wind, mix.WindVolume);
        Raylib.SetSoundPitch(wind, mix.WindPitch);
        Raylib.SetSoundPan(wind, .5f - .5f * mix.WindPan);
        if (!Raylib.IsSoundPlaying(wind)) Raylib.PlaySound(wind);
    }

    public void Silence()
    {
        if (!playing) return;
        foreach (var sound in cues.Values) Raylib.StopSound(sound);
        Raylib.StopSound(wind);
        playing = false;
    }

    public void Dispose()
    {
        if (!ready) return;
        Silence();
        foreach (var sound in cues.Values) Raylib.UnloadSound(sound);
        Raylib.UnloadSound(wind);
        Raylib.CloseAudioDevice();
    }
}
