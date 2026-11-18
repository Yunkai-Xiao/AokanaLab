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
        private float exertion, turnLoad;
        private float gazeYaw, gazePitch, pitchLoad, hairTip, hairTipVelocity;

        public Vector4 Body => new Vector4(Speed, Bank, Climb, Brake);
        public Vector4 Flow => new Vector4(HairSide, HairLift, Phase, Reach);
        // Longitudinal load, hip follow-through, dash tuck and contact brace.
        public Vector4 Dynamics => new Vector4(acceleration, delayedBank, dashBlend, impactBlend);
        // Lateral load in a bank and longitudinal thrust. Straight flight loads both shoes equally.
        public Vector4 Propulsion => new Vector4(turnLoad, exertion, 0, 0);
        // Early horizontal/vertical gaze, trailing hair tip, and slower pitch through the torso.
        public Vector4 Turn => new Vector4(gazeYaw, gazePitch, hairTip, pitchLoad);

        internal void Reset(float initialSpeed = 0f, float initialPhase = 0f)
        {
            Speed = Bank = Climb = Brake = HairSide = HairLift = Reach = reachHold = 0;
            acceleration = delayedBank = dashBlend = impactBlend = 0;
            previousSpeed = initialSpeed;
            Phase = initialPhase;
            exertion = turnLoad = 0;
            gazeYaw = gazePitch = pitchLoad = hairTip = hairTipVelocity = 0;
        }

        internal void Step(Vector3 velocity, Vector3 right, float yawRate, FlightInput input, float dt,
            bool dashing, bool recoiling, Vector3 forward, float topSpeed, float pitchRate, Vector3 focus)
        {
            float speed = velocity.Length();
            float turn = yawRate / 94f + input.Roll * .58f + input.Strafe * .52f;
            float turnIntent = Clamp(turn, -1, 1);
            float pitchIntent = Clamp(pitchRate / 85f + input.Lift * .28f, -1, 1);
            float sideSlip = Vector3.Dot(right, velocity) / 13f;
            float climb = velocity.Y / Math.Max(speed, 2f);
            Speed = Follow(Speed, Clamp(speed / topSpeed, 0, 1.3f), 8f, dt);
            // The direction of the next leg can cue the eyes before the pilot banks.
            // While steering away from a marker, the head follows the chosen line.
            float yawAim = turnIntent, pitchAim = pitchIntent;
            float focusWeight = focus.Length();
            if (focusWeight > .001f)
            {
                Vector3 direction = focus / focusWeight;
                float aheadDot = Vector3.Dot(forward, direction);
                float side = Vector3.Dot(right, direction);
                float up = Vector3.Dot(Vector3.Cross(forward,right), direction);
                float visibility = Clamp((aheadDot + .48f) / .54f, 0, 1);
                yawAim = LookIntoTurn(turnIntent, (float)Math.Atan2(side, aheadDot) / .78f, focusWeight * visibility);
                pitchAim = LookIntoTurn(pitchIntent, (float)Math.Asin(Clamp(up,-1,1)) / .48f, focusWeight * visibility);
            }
            gazeYaw = Follow(gazeYaw, yawAim, 24f, dt);
            gazePitch = Follow(gazePitch, pitchAim, 24f, dt);
            Bank = Follow(Bank, turnIntent, 8f, dt);
            pitchLoad = Follow(pitchLoad, pitchIntent, 6f, dt);
            acceleration = Follow(acceleration, Clamp((speed - previousSpeed) / (12f * dt), -1, 1), 6f, dt);
            previousSpeed = speed;
            delayedBank = Follow(delayedBank, Bank, 3.8f, dt);
            dashBlend = Follow(dashBlend, dashing ? 1f : 0f, dashing ? 14f : 5f, dt);
            impactBlend = Follow(impactBlend, recoiling ? 1f : 0f, recoiling ? 16f : 6f, dt);
            float ahead = Clamp(Vector3.Dot(velocity, forward) / Math.Max(1f, speed), 0, 1);
            float push = !dashing && !recoiling && !input.Brake && input.Throttle > 0
                ? Clamp(acceleration * 1.65f, 0, 1) * ahead : 0f;
            exertion = Follow(exertion, push, push > exertion ? 10f : 8f, dt);
            turnLoad = Follow(turnLoad, Bank * Math.Min(1f, Speed), 12f, dt);
            Climb = Follow(Climb, climb, 6f, dt);
            Brake = Follow(Brake, input.Brake ? Math.Min(1f, speed / 7f) : 0, 9f, dt);
            // Hair trails lateral acceleration. Its settling time is longer than the pilot's lean.
            HairSide = Follow(HairSide, Clamp(-Bank + sideSlip * .15f, -1.2f, 1.2f), 3.8f, dt);
            // A damped tip keeps its travel on countersteer while the roots have already reversed.
            hairTipVelocity += ((HairSide - hairTip) * 110f - 13f * hairTipVelocity) * dt;
            hairTip = Clamp(hairTip + hairTipVelocity * dt, -1.2f, 1.2f);
            HairLift = Follow(HairLift, Clamp(-Climb + Brake * .75f, -1.2f, 1.4f), 3.1f, dt);
            if (input.Touch) reachHold = .27f;
            reachHold = Math.Max(0, reachHold - dt);
            Reach = Follow(Reach, reachHold > 0 ? 1 : 0, reachHold > 0 ? 19f : 7f, dt);
            Phase = (Phase + dt * (2.2f + 4.8f * Speed)) % 628.3185f;
        }

        private static float LookIntoTurn(float intent, float bearing, float weight)
        {
            if (intent * bearing < 0f) return intent;
            return Clamp(intent + Clamp(bearing, -1, 1) * weight * (1f - Math.Abs(intent)), -1, 1);
        }

        private static float Clamp(float value, float lo, float hi) => Math.Max(lo, Math.Min(hi, value));
        private static float Follow(float value, float target, float rate, float dt) =>
            value + (target - value) * (1 - (float)Math.Exp(-rate * dt));
    }
}
