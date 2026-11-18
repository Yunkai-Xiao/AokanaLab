using System;
using System.Numerics;

namespace FC.Core
{
    internal struct FlightDash
    {
        private const float Duration = .85f;
        private const float Rise = .10f;
        private const float Release = .24f;
        private float remaining;
        private float airRelease;
        public float Cooldown { get; private set; }
        public bool Active => remaining > 0f;
        internal bool StartedThisStep;
        internal float AirEnvelope => Math.Max(airRelease, Envelope);
        internal float Envelope
        {
            get
            {
                float t = Math.Min(1f, Math.Min((Duration - remaining) / Rise, remaining / Release));
                return t * t * (3f - 2f * t);
            }
        }

        public void TryStart()
        {
            if (Cooldown > 0f) return;
            StartedThisStep = true;
            remaining = Duration;
            Cooldown = 6f;
        }

        public void TryOnStraight(Vector3 offset, Vector3 forward, float cruise, Pilot pilot)
        {
            if (Cooldown > 0f || cruise < .75f * pilot.TopSpeed) return;
            float distance = offset.Length();
            if (distance > 75f && Vector3.Dot(forward, offset) > .985f * distance) TryStart();
        }

        public void Step(float dt)
        {
            airRelease = Math.Max(0f, airRelease - dt / .11f);
            remaining = Math.Max(0f, remaining - dt);
            Cooldown = Math.Max(0f, Cooldown - dt);
        }

        public void Cancel()
        {
            airRelease = AirEnvelope;
            remaining = 0f;
        }

        public float Speed(float normalSpeed, Pilot pilot)
        {
            float peak = 1.95f * pilot.TopSpeed;
            return normalSpeed + (peak - normalSpeed) * Envelope;
        }
    }
}
