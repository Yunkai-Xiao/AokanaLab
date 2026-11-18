using System;
using System.Numerics;

namespace FC.Core
{
    public sealed partial class FlightSession
    {
        private static Vector3 Recoil(Vector3 impulse, float age, float duration, float dt)
        {
            float moving = Math.Min(dt, duration - age);
            return impulse * ((1f - (age + .5f * moving) / duration) * moving / dt);
        }

        private bool ResolveEncounter(Vector3 start, Vector3 rivalStart, bool tryTouch, bool canTag)
        {
            Vector3 offset = Position - PartnerPosition;
            if (offset.LengthSquared() > (BodyContactDistance + .6f) * (BodyContactDistance + .6f))
                bodiesSeparated = true;

            bool playerTag = canTag && tryTouch && partner.CanTouchBack(Position);
            bool rivalTag = canTag && OpponentHuntingBack && !partner.NeedsSeparation &&
                FlightPartner.CanReachBack(PartnerPosition, Position, Forward);
            // Opposing headings can overlap both rear sectors. Award the more centred reach.
            bool byOpponent = rivalTag && (!playerTag || Vector3.Dot(offset, Forward) > -Vector3.Dot(offset, PartnerForward));
            Vector3 normal;
            if (playerTag || rivalTag)
                normal = Vector3.Normalize(offset);
            else if (!bodiesSeparated || !BodyContactNormal(start - rivalStart, offset, -PartnerForward, out normal))
                return false;

            float approachSpeed = Math.Max(0, -Vector3.Dot(Velocity - PartnerVelocity, normal));
            Vector3 impulse = normal * Clamp(17f + approachSpeed * .30f, 17f, 24f);
            playerExit = rivalExit = default;
            BeginPlayerRebound(impulse, false, RepelDuration);
            partnerImpulse = -impulse;
            partnerReboundDuration = RepelDuration;
            partnerRepelAge = 0;
            partner.Repel(partnerImpulse, playerTag && !byOpponent);
            if (MatchActive) opponent.BreakOff(byOpponent);
            if (Spectating) spectatorPilot.BreakOff(playerTag && !byOpponent);
            bodiesSeparated = false;
            if (playerTag || rivalTag)
            {
                PointNormal = byOpponent ? -normal : normal;
                Vector3 up = Math.Abs(normal.Y) < .98f ? Vector3.UnitY : Vector3.UnitZ;
                PointUp = Vector3.Normalize(up - normal * Vector3.Dot(up, normal));
                AwardPoint(PracticePoint.Back, byOpponent);
                LastBackTouched |= !byOpponent;
            }
            return true;
        }

        private void ResolveBuoy(Vector3 start, Vector3 rivalStart, bool playerFree, bool rivalFree, bool tryTouch)
        {
            Vector3 buoy = NextBuoy;
            float playerEntry = playerFree && tryTouch ? ReachEntry(start, Position, buoy) : float.PositiveInfinity;
            float rivalEntry = rivalFree ? ReachEntry(rivalStart, PartnerPosition, buoy) : float.PositiveInfinity;
            if (!float.IsPositiveInfinity(playerEntry) || !float.IsPositiveInfinity(rivalEntry))
            {
                bool byOpponent = rivalEntry < playerEntry || (rivalEntry == playerEntry &&
                    Vector3.DistanceSquared(rivalStart, buoy) < Vector3.DistanceSquared(start, buoy));
                touchedBuoy = buoy;
                Score++;
                LastTouchScored |= !byOpponent;
                AwardPoint(PracticePoint.Buoy, byOpponent);
                ReboundFromBuoy(buoy, byOpponent, scored: true);
            }
            else if (playerFree)
            {
                // A missed reach can still run the pilot physically into the narrow active post.
                var axisPoint = buoy + Vector3.UnitY * Clamp(Position.Y - buoy.Y,
                    -PracticeCourse.MarkerHeight * .5f, PracticeCourse.MarkerHeight * .5f);
                float radius = PracticeCourse.MarkerRadius + .65f;
                if (Vector3.DistanceSquared(Position, axisPoint) <= radius * radius)
                    ReboundFromBuoy(axisPoint, byOpponent: false, scored: false);
            }
        }

        // Earliest entry along the swept centre segment, so substep ordering does not favour a pilot.
        internal static float ReachEntry(Vector3 start, Vector3 end, Vector3 target)
        {
            Vector3 offset = start - target;
            float c = offset.LengthSquared() - TouchReach * TouchReach;
            if (c <= 0f) return 0f;
            Vector3 travel = end - start;
            float b = Vector3.Dot(offset, travel);
            float discriminant = b * b - travel.LengthSquared() * c;
            if (b >= 0f || discriminant < 0f) return float.PositiveInfinity;
            float t = c / (-b + (float)Math.Sqrt(discriminant));
            return t <= 1f ? t : float.PositiveInfinity;
        }

        private void ReboundFromBuoy(Vector3 buoy, bool byOpponent, bool scored)
        {
            clinchRemaining = 0;
            // The active course leg changes on a score. A missed reach interrupts only its pilot.
            if (scored) playerExit = rivalExit = default;
            if (byOpponent) rivalExit.Arm(scored ? PartnerVelocity.Length() : 0f, partner.Pilot);
            else playerExit.Arm(scored ? Speed : 0f, Pilots.Get(pilotIndex));
            Vector3 offset = (byOpponent ? PartnerPosition : Position) - buoy;
            Vector3 outward = offset.LengthSquared() > .000001f ? Vector3.Normalize(offset)
                : -(byOpponent ? PartnerForward : Forward);
            float approach = -Vector3.Dot(byOpponent ? PartnerVelocity : Velocity, outward);
            float speed = scored ? Clamp(8f + approach * .16f, 8f, 12f) : Clamp(19f + approach * .3f, 19f, 26f);
            Vector3 impulse = outward * speed;
            float duration = scored ? BuoyTouchReboundDuration : RepelDuration;
            if (byOpponent)
            {
                partnerImpulse = impulse;
                partnerReboundDuration = duration;
                partnerRepelAge = 0;
                partner.SetReboundVelocity(impulse);
            }
            else
            {
                reboundBuoy = buoy;
                BeginPlayerRebound(impulse, true, duration);
            }
        }

        private void BeginPlayerRebound(Vector3 impulse, bool fromBuoy, float duration)
        {
            clinchRemaining = 0;
            dash.Cancel();
            repelImpulse = Velocity = impulse;
            cruiseSpeed = gravitySpeed = touchTime = 0;
            RepelAge = 0;
            playerReboundDuration = duration;
            LastRepelled = true;
            playerHitBuoy = fromBuoy;
        }
    }
}
