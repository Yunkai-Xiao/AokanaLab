using System;
using System.Numerics;

namespace FC.Core
{
    internal sealed class FlightPartner
    {
        private const float OrbitRadius = 52f;
        internal const float RouteSpeed = 9f;
        private const float Acceleration = 6f;
        internal const float RearmDistance = FlightSession.BackTouchReach + 4f;
        private static readonly Vector3 Centre = new Vector3(0, 32, 30);
        private bool armed;
        private float gravitySpeed;
        public Pilot Pilot { get; set; } = Pilots.Get(0);
        internal FlightDash Burst;

        public Vector3 Position { get; private set; }
        public Vector3 Velocity { get; set; }
        public Vector3 Forward { get; private set; }
        public float CruiseSpeed { get; private set; }
        public int BackTouches { get; private set; }
        public bool NeedsSeparation => !armed;

        public void Reset()
        {
            Burst = default;
            Position = Centre - Vector3.UnitZ * OrbitRadius;
            Forward = Vector3.UnitX;
            CruiseSpeed = RouteSpeed;
            Velocity = Forward * CruiseSpeed;
            BackTouches = 0;
            armed = true;
        }

        public bool CanTouchBack(Vector3 pilot)
            => armed && CanReachBack(pilot, Position, Forward);

        public static bool CanReachBack(Vector3 attacker, Vector3 target, Vector3 targetForward)
        {
            Vector3 offset = attacker - target;
            float distance = offset.Length();
            return distance > 0.01f && distance <= FlightSession.BackTouchReach
                && Vector3.Dot(offset, targetForward) <= -.26f * distance;
        }

        public void CheckSeparation(Vector3 pilot)
        {
            if (Vector3.DistanceSquared(pilot, Position) >= RearmDistance * RearmDistance)
                armed = true;
        }

        public void Repel(Vector3 velocity, bool scored)
        {
            SetReboundVelocity(velocity);
            armed = false;
            if (scored) BackTouches++;
        }

        public void SetReboundVelocity(Vector3 velocity)
        {
            Burst.Cancel();
            Velocity = velocity;
            CruiseSpeed = gravitySpeed = 0;
        }

        internal void LaunchCornerExit(float speed)
        {
            CruiseSpeed = speed;
            Velocity = Forward * speed;
        }

        public void ResetMatch(Vector3 position, Vector3 forward)
        {
            Reset();
            Position = position;
            Forward = forward;
            SetReboundVelocity(Vector3.Zero);
        }

        public void FlyMatch(MatchOpponent guidance, Vector3 playerPosition, Vector3 playerForward,
            Vector3 playerVelocity, Vector3 nextBuoy, int buoyIndex, float dt, float raceLineSide = 0f,
            Vector3? maneuverTarget = null, bool allowRaceDash = false)
        {
            Vector3 target = maneuverTarget ?? guidance.Aim(Position, playerPosition, playerForward, playerVelocity,
                nextBuoy, buoyIndex, dt, raceLineSide);
            Vector3 offset = target - Position;
            // Leave room to flank or defend in a close duel. On separated race lanes
            // the two AIs can sprint alongside one another.
            if (allowRaceDash && (raceLineSide != 0f || Vector3.DistanceSquared(Position, playerPosition) > 60f * 60f))
                Burst.TryOnStraight(offset, Forward, CruiseSpeed, Pilot);
            if (!Burst.Active && offset.LengthSquared() > .0001f)
            {
                // Capped yaw and pitch allow a tight turn without instant reversals or a singular upright frame.
                float yaw = (float)Math.Atan2(Forward.X, Forward.Z);
                float targetYaw = (float)Math.Atan2(offset.X, offset.Z);
                float error = (float)Math.IEEERemainder(targetYaw - yaw, 2 * Math.PI);
                float turn = 2.9f * Pilot.Agility * dt;
                yaw += Math.Clamp(error, -turn, turn);
                float pitch = (float)Math.Asin(Math.Clamp(Forward.Y, -1f, 1f));
                float flatDistance = (float)Math.Sqrt(offset.X * offset.X + offset.Z * offset.Z);
                float targetPitch = Math.Clamp((float)Math.Atan2(offset.Y, flatDistance), -1.51f, 1.51f);
                pitch += Math.Clamp(targetPitch - pitch, -turn, turn);
                float horizontal = (float)Math.Cos(pitch);
                Forward = new Vector3((float)Math.Sin(yaw) * horizontal, (float)Math.Sin(pitch), (float)Math.Cos(yaw) * horizontal);
            }
            CruiseSpeed = Math.Min(Pilot.TopSpeed, CruiseSpeed + Pilot.Acceleration * dt);
            gravitySpeed = Math.Clamp(gravitySpeed + (-9.81f * Forward.Y - gravitySpeed) * dt,
                -.45f * CruiseSpeed, FlightSession.MaxDiveSpeed - FlightSession.MaxSpeed);
            float speed = CruiseSpeed + gravitySpeed;
            var powered = Forward * speed;
            var velocity = Burst.Active ? Forward * Burst.Speed(speed, Pilot)
                : Vector3.Lerp(Velocity, powered, 1f - (float)Math.Exp(-20f * Pilot.Agility * dt));
            Drift(velocity, dt);
        }

        internal void FollowClinch(Vector3 velocity, Vector3 targetForward, float dt)
        {
            Vector3 heading = Vector3.Normalize(Vector3.Lerp(Forward, targetForward, 1f - (float)Math.Exp(-4f * dt)));
            // The upright rival frame needs a horizontal axis even when the defender pitches vertically.
            if (Math.Abs(heading.Y) < .999f) Forward = heading;
            Drift(velocity, dt);
            CruiseSpeed = Math.Min(Pilot.TopSpeed, Velocity.Length());
            gravitySpeed = 0;
        }

        public void Drift(Vector3 velocity, float dt)
        {
            var next = Position + velocity * dt;
            Position = FlightSession.BoundFlight(next, ref velocity);
            if (Position != next) gravitySpeed = 0;
            Velocity = velocity;
        }

        public void Fly(float dt)
        {
            // Rejoin the orbit from the actual displaced position, using the same speed budget.
            Vector3 radial = new Vector3(Position.X - Centre.X, 0, Position.Z - Centre.Z);
            float radius = radial.Length();
            radial = radius > .001f ? radial / radius : -Vector3.UnitZ;
            Vector3 tangent = new Vector3(-radial.Z, 0, radial.X);
            Vector3 correction = radial * (OrbitRadius - radius) + Vector3.UnitY * (Centre.Y - Position.Y);
            Forward = Vector3.Normalize(tangent + correction * .075f);
            CruiseSpeed = Math.Min(RouteSpeed, CruiseSpeed + Acceleration * dt);
            Drift(Forward * CruiseSpeed, dt);
        }
    }
}
