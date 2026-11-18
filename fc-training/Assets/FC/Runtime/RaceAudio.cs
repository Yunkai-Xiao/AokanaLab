using FC.Core;
using UnityEngine;

namespace FC.UnityClient
{
    internal sealed class RaceAudio
    {
        private readonly AudioSource points, wind, dashAir;
        private readonly AudioClip buoy, back, rebound, cornerExit, dash, clinch;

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
            dashAir = view.AddComponent<AudioSource>();
            dashAir.playOnAwake = false;
            dashAir.loop = true;
            dashAir.clip = Resources.Load<AudioClip>("Audio/DashAir");
            dash = Resources.Load<AudioClip>("Audio/Dash");
            clinch = Resources.Load<AudioClip>("Audio/Clinch");
            buoy = Resources.Load<AudioClip>("Audio/Buoy");
            back = Resources.Load<AudioClip>("Audio/Back");
            rebound = Resources.Load<AudioClip>("Audio/Rebound");
            cornerExit = Resources.Load<AudioClip>("Audio/CornerExit");
        }

        public void Update(FlightSession flight)
        {
            if (flight.MatchOver) { Silence(); return; }
            var mix = new FlightSoundMix(flight);
            if (mix.Cue != FlightCue.None)
            {
                AudioClip clip;
                switch (mix.Cue)
                {
                    case FlightCue.Buoy: clip = buoy; break;
                    case FlightCue.Back: clip = back; break;
                    case FlightCue.CornerExit: clip = cornerExit; break;
                    case FlightCue.Dash: clip = dash; break;
                    case FlightCue.Clinch: clip = clinch; break;
                    default: clip = rebound; break;
                }
                points.pitch = mix.CuePitch;
                points.panStereo = mix.CuePan;
                points.PlayOneShot(clip, mix.CueVolume);
            }
            wind.volume = mix.WindVolume;
            wind.pitch = mix.WindPitch;
            wind.panStereo = mix.WindPan;
            if (!wind.isPlaying) wind.Play();
            dashAir.volume = mix.DashAirVolume;
            dashAir.panStereo = mix.DashAirPan;
            if (mix.DashAirVolume > .0001f) { if (!dashAir.isPlaying) dashAir.Play(); }
            else if (dashAir.isPlaying) dashAir.Stop();
        }

        public void Silence()
        {
            if (points.isPlaying) points.Stop();
            if (wind.isPlaying) wind.Stop();
            if (dashAir.isPlaying) dashAir.Stop();
        }
    }
}
