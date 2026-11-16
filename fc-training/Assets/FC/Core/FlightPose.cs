using System;
using System.Numerics;

namespace FC.Core
{
    /// <summary>Flight-driven articulation controls, sampled on the simulation clock.</summary>
    public sealed class FlightPose
    {
        public float Speed { get; private set; }
        public float Bank { get; private set; }
        public float Climb { get; private set; }
        public float Brake { get; private set; }
        public float HairSide { get; private set; }
        public float HairLift { get; private set; }
        public float Reach { get; private set; }
        public float Phase { get; private set; }
        private float reachHold;
        private float previousSpeed, acceleration, delayedBank, dashBlend, impactBlend;

        public Vector4 Body => new Vector4(Speed, Bank, Climb, Brake);
        public Vector4 Flow => new Vector4(HairSide, HairLift, Phase, Reach);
        // Longitudinal load, hip follow-through, dash tuck and contact brace.
        public Vector4 Dynamics => new Vector4(acceleration, delayedBank, dashBlend, impactBlend);

        internal void Reset(float initialSpeed = 0f, float initialPhase = 0f)
        {
            Speed = Bank = Climb = Brake = HairSide = HairLift = Reach = reachHold = 0;
            acceleration = delayedBank = dashBlend = impactBlend = 0;
            previousSpeed = initialSpeed;
            Phase = initialPhase;
        }

        internal void Step(Vector3 velocity, Vector3 right, float yawRate, FlightInput input, float dt,
            bool dashing, bool recoiling)
        {
            float speed = velocity.Length();
            float turn = yawRate / 94f + input.Roll * .58f + input.Strafe * .52f;
            float sideSlip = Vector3.Dot(right, velocity) / 13f;
            float climb = velocity.Y / Math.Max(speed, 2f);
            Speed = Follow(Speed, Clamp(speed / FlightSession.MaxSpeed, 0, 1.3f), 8f, dt);
            Bank = Follow(Bank, Clamp(turn, -1, 1), 7f, dt);
            acceleration = Follow(acceleration, Clamp((speed - previousSpeed) / (12f * dt), -1, 1), 6f, dt);
            previousSpeed = speed;
            delayedBank = Follow(delayedBank, Bank, 3.8f, dt);
            dashBlend = Follow(dashBlend, dashing ? 1f : 0f, dashing ? 14f : 5f, dt);
            impactBlend = Follow(impactBlend, recoiling ? 1f : 0f, recoiling ? 16f : 6f, dt);
            Climb = Follow(Climb, climb, 6f, dt);
            Brake = Follow(Brake, input.Brake ? Math.Min(1f, speed / 7f) : 0, 9f, dt);
            // Hair trails lateral acceleration. Its settling time is longer than the pilot's lean.
            HairSide = Follow(HairSide, Clamp(-Bank + sideSlip * .15f, -1.2f, 1.2f), 3.8f, dt);
            HairLift = Follow(HairLift, Clamp(-Climb + Brake * .75f, -1.2f, 1.4f), 3.1f, dt);
            if (input.Touch) reachHold = .27f;
            reachHold = Math.Max(0, reachHold - dt);
            Reach = Follow(Reach, reachHold > 0 ? 1 : 0, reachHold > 0 ? 19f : 7f, dt);
            Phase = (Phase + dt * (2.2f + 4.8f * Speed)) % 628.3185f;
        }

        private static float Clamp(float value, float lo, float hi) => Math.Max(lo, Math.Min(hi, value));
        private static float Follow(float value, float target, float rate, float dt) =>
            value + (target - value) * (1 - (float)Math.Exp(-rate * dt));
    }
}
