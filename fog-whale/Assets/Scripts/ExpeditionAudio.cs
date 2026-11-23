using UnityEngine;

[DisallowMultipleComponent]
public sealed class ExpeditionAudio : MonoBehaviour
{
    AudioSource instrument;
    AudioSource response;
    AudioClip bearing, rangeRelay, whale, water, shutter, develops, page;
    bool muted;

    public bool Muted
    {
        get => muted;
        set
        {
            muted = value;
            if (muted && instrument != null)
            {
                instrument.Stop();
                response.Stop();
            }
        }
    }

    void Awake()
    {
        instrument = MakeSource();
        response = MakeSource();
        bearing = Load("BearingNeedle");
        rangeRelay = Load("RangeRelay");
        whale = Load("HumpbackWhup");
        water = Load("HydrophoneBed");
        shutter = Load("ShutterLeaf");
        develops = Load("PrintDevelops");
        page = Load("PaperTurn");
    }

    AudioSource MakeSource()
    {
        var source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        source.volume = 0.8f;
        return source;
    }

    static AudioClip Load(string name) => Resources.Load<AudioClip>("Audio/" + name);

    public void Ping(bool range, int stage)
    {
        if (muted) return;
        Play(instrument, range ? rangeRelay : bearing);
        Play(response, stage == 0 ? whale : water);
    }

    public void Shutter(bool found)
    {
        if (muted) return;
        Play(instrument, shutter);
        Play(response, found ? develops : null);
    }

    public void Paper()
    {
        if (!muted) Play(instrument, page);
    }

    static void Play(AudioSource source, AudioClip clip)
    {
        source.Stop();
        source.clip = clip;
        if (clip != null) source.Play();
    }
}
