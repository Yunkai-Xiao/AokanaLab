using FC.Core;
using UnityEngine;

namespace FC.UnityClient
{
    internal sealed class RaceAudio
    {
        private readonly AudioSource points, wind;
        private readonly AudioClip buoy, back, rebound;

        public RaceAudio(Camera camera)
        {
            var view = camera.gameObject;
            view.AddComponent<AudioListener>();
            points = view.AddComponent<AudioSource>();
            points.playOnAwake = false;
            wind = view.AddComponent<AudioSource>();
            wind.playOnAwake = false;
            wind.loop = true;
            wind.clip = Resources.Load<AudioClip>("Audio/Wind");
            buoy = Resources.Load<AudioClip>("Audio/Buoy");
            back = Resources.Load<AudioClip>("Audio/Back");
            rebound = Resources.Load<AudioClip>("Audio/Rebound");
        }

        public void Update(FlightSession flight)
        {
            if (flight.MatchOver) { Silence(); return; }
            var mix = new FlightSoundMix(flight);
            if (mix.Cue != FlightCue.None)
            {
                var clip = mix.Cue == FlightCue.Buoy ? buoy : mix.Cue == FlightCue.Back ? back : rebound;
                points.pitch = mix.CuePitch;
                points.panStereo = mix.CuePan;
                points.PlayOneShot(clip, mix.CueVolume);
            }
            wind.volume = mix.WindVolume;
            wind.pitch = mix.WindPitch;
            wind.panStereo = mix.WindPan;
            if (!wind.isPlaying) wind.Play();
        }

        public void Silence()
        {
            if (points.isPlaying) points.Stop();
            if (wind.isPlaying) wind.Stop();
        }
    }
}
