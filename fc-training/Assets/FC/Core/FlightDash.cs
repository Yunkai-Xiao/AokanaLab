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
        public float Cooldown { get; private set; }
        public bool Active => remaining > 0f;

        public void TryStart()
        {
            if (Cooldown > 0f) return;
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
            remaining = Math.Max(0f, remaining - dt);
            Cooldown = Math.Max(0f, Cooldown - dt);
        }

        public void Cancel() => remaining = 0f;

        public float Speed(float normalSpeed, Pilot pilot)
        {
            float t = Math.Min(1f, Math.Min((Duration - remaining) / Rise, remaining / Release));
            float peak = 1.95f * pilot.TopSpeed;
            return normalSpeed + (peak - normalSpeed) * (t * t * (3f - 2f * t));
        }
    }
}
