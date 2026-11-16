using System;
using System.Numerics;

namespace FC.Core
{
    public enum SpectatorManeuver { Race, ClimbingSpiral, Breakaway }

    public sealed partial class FlightSession
    {
        public SpectatorManeuver Maneuver { get; private set; }
        public Vector3 SpiralCenter { get; private set; }
        private const float SpiralRadius = 17f;
        private bool defenderIsPartner;
        private float turnSign, sweptAngle, phaseTime, maneuverCooldown;
        private float previousHeading, entryHeight;
        private int entryScore;
        private bool counterBurstAttempted;

        private void ResetManeuver()
        {
            Maneuver = SpectatorManeuver.Race;
            SpiralCenter = Vector3.Zero;
            maneuverCooldown = phaseTime = 0f;
        }

        private void UpdateManeuver(float dt)
        {
            phaseTime += dt;
            if (Maneuver == SpectatorManeuver.Race)
            {
                maneuverCooldown -= dt;
                if (Score == 0 || maneuverCooldown > 0 || Repelling || PartnerRepelling) return;
                var apart = Horizontal(PartnerPosition - Position);
                float distance = apart.Length();
                if (distance < 11f || distance > 48f || Math.Max(Position.Y, PartnerPosition.Y) > 185f) return;
                float nearestBuoy = Math.Min(Vector3.Distance(Position, NextBuoy), Vector3.Distance(PartnerPosition, NextBuoy));
                if (nearestBuoy < 90f || Math.Abs(Position.Y - PartnerPosition.Y) > 25f) return;

                // The pilot with the inside line guards it; the other climbs after their back.
                defenderIsPartner = Vector3.DistanceSquared(PartnerPosition, NextBuoy) < Vector3.DistanceSquared(Position, NextBuoy);
                Vector3 mid = (Position + PartnerPosition) * .5f;
                Vector3 side = new Vector3(-apart.Z, 0, apart.X) / distance;
                // Choose the side of the encounter that opens towards the current course leg.
                if (Vector3.Dot(side, NextBuoy - mid) < 0) side = -side;
                float offset = (float)Math.Sqrt(Math.Max(25f, SpiralRadius * SpiralRadius - .25f * distance * distance));
                SpiralCenter = mid + side * offset;
                var defender = defenderIsPartner ? PartnerPosition : Position;
                var chaser = defenderIsPartner ? Position : PartnerPosition;
                float gap = SignedAngle(PolarAngle(chaser), PolarAngle(defender));
                turnSign = gap >= 0 ? 1f : -1f;
                previousHeading = PolarAngle(defender);
                entryHeight = mid.Y;
                entryScore = PlayerPoints + OpponentPoints;
                sweptAngle = phaseTime = 0f;
                Maneuver = SpectatorManeuver.ClimbingSpiral;
                return;
            }

            if (Repelling || PartnerRepelling || entryScore != PlayerPoints + OpponentPoints)
            {
                FinishManeuver();
                return;
            }
            if (Maneuver == SpectatorManeuver.ClimbingSpiral)
            {
                float heading = PolarAngle(defenderIsPartner ? PartnerPosition : Position);
                sweptAngle += SignedAngle(previousHeading, heading) * turnSign;
                previousHeading = heading;
                // Wait until the defender has flown around the column and built a height advantage.
                if ((sweptAngle < 10.2f || Math.Min(Position.Y, PartnerPosition.Y) < entryHeight + 39f) && phaseTime < 14f) return;
                Maneuver = SpectatorManeuver.Breakaway;
                phaseTime = 0;
                counterBurstAttempted = false;
                StartSpectatorBurst(defenderIsPartner);
            }
            else
            {
                // The pursuer can counter once the escaping pilot opens a gap.
                if (!counterBurstAttempted && phaseTime > .9f && Vector3.DistanceSquared(Position, PartnerPosition) > 16f * 16f)
                {
                    counterBurstAttempted = true;
                    StartSpectatorBurst(!defenderIsPartner);
                }
                if (phaseTime > 5f) FinishManeuver();
            }
        }

        private void FinishManeuver()
        {
            Maneuver = SpectatorManeuver.Race;
            maneuverCooldown = 18f;
            spectatorPilot.BreakOff();
            opponent.BreakOff();
        }

        private static Vector3 Horizontal(Vector3 value) => new Vector3(value.X, 0f, value.Z);

        private float PolarAngle(Vector3 position)
            => (float)Math.Atan2(position.Z - SpiralCenter.Z, position.X - SpiralCenter.X);

        private static float SignedAngle(float from, float to)
            => (float)Math.IEEERemainder(to - from, 2 * Math.PI);

        private Vector3 ManeuverTarget(bool isPartner)
        {
            bool pursuing = isPartner != defenderIsPartner;
            var position = isPartner ? PartnerPosition : Position;
            var other = isPartner ? Position : PartnerPosition;
            if (Maneuver == SpectatorManeuver.Breakaway)
            {
                if (!pursuing) return NextBuoy;
                var velocity = isPartner ? Velocity : PartnerVelocity;
                var forward = isPartner ? Forward : PartnerForward;
                return other + velocity * .42f - forward * 4f;
            }

            var radial = Horizontal(position - SpiralCenter);
            float radius = Math.Max(.01f, radial.Length());
            radial /= radius;
            var tangent = turnSign * new Vector3(-radial.Z, 0, radial.X);
            float desiredRadius = SpiralRadius;
            float lift = .48f;
            if (pursuing)
            {
                // Cut inside if the defender pulls away; open the turn when close behind.
                float gap = SignedAngle(PolarAngle(position), PolarAngle(other)) * turnSign;
                float defenderSpeed = (isPartner ? Pilots.Get(pilotIndex) : partner.Pilot).TopSpeed;
                float ownSpeed = (isPartner ? partner.Pilot : Pilots.Get(pilotIndex)).TopSpeed;
                desiredRadius *= ownSpeed / defenderSpeed;
                desiredRadius -= Math.Clamp((gap - 1.25f) * 5f, -6f, 6f);
                lift += Math.Clamp((other.Y - 5f - position.Y) * .037f, -.25f, .35f);
            }
            // Steer the real motors towards a tangent, correcting radius from measured position.
            return position + tangent * 16f + radial * ((desiredRadius - radius) * 2.5f) + Vector3.UnitY * (16f * lift);
        }

        private bool ManeuverSeeksBack(bool isPartner)
            => isPartner != defenderIsPartner;
    }
}
