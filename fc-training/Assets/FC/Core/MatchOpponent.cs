using System;
using System.Numerics;

namespace FC.Core
{
    internal sealed class MatchOpponent
    {
        private float raceTime;
        private float attackTime;
        private float flankSide;
        private int previousBuoy;
        private int committedBuoy;
        public bool HuntingBack => attackTime > 0;

        public void Reset()
        {
            previousBuoy = -1;
            committedBuoy = 0;
            raceTime = 1.5f;
            attackTime = 0;
        }

        public void BreakOff(bool scoredBack = false)
        {
            if (scoredBack) committedBuoy = previousBuoy;
            attackTime = 0;
            raceTime = 3.5f;
        }

        public Vector3 Aim(Vector3 position, Vector3 playerPosition, Vector3 playerForward,
            Vector3 playerVelocity, Vector3 nextBuoy, int buoyIndex, float dt, float raceLineSide = 0f)
        {
            var offset = position - playerPosition;
            float distance = offset.Length();
            float attackRange = raceLineSide == 0 ? 36f : 60f;
            float along = Vector3.Dot(offset, playerForward);
            float buoyDistance = Vector3.Distance(position, nextBuoy);
            if (previousBuoy >= 0 && previousBuoy != buoyIndex)
            {
                BreakOff();
                // On separate racing lines a recovering flyer is briefly exposed near the post.
                if (raceLineSide != 0f) raceTime = 1.3f;
            }
            // Contest the opening post and alternate a successful back pass with a race leg.
            if (committedBuoy != buoyIndex) committedBuoy = -1;
            previousBuoy = buoyIndex;
            raceTime = Math.Max(0, raceTime - dt);

            // A nearby post is a better bet. Give up a failed pass so the opponent can race again.
            if (HuntingBack)
            {
                attackTime -= dt;
                if (attackTime <= 0 || distance > attackRange + 12f || buoyDistance < FlightSession.TouchReach + 4)
                    BreakOff();
            }

            var right = Vector3.Cross(Vector3.UnitY, playerForward);
            if (right.LengthSquared() < .0001f) right = Vector3.UnitX;
            else right = Vector3.Normalize(right);
            if (!HuntingBack && committedBuoy < 0 && raceTime <= 0 && distance < attackRange && buoyDistance > distance + 17f)
            {
                attackTime = 3.4f;
                flankSide = Vector3.Dot(offset, right) < 0 ? -1f : 1f;
            }
            if (!HuntingBack)
            {
                if (raceLineSide == 0f) return nextBuoy;
                // Two distinct approach lanes bend towards the same scoring point. The offset
                // tapers at both ends of the leg, leaving close-range contact unassisted.
                float leg = Math.Clamp(buoyDistance / 300f, 0f, 1f);
                float arc = (float)Math.Sin(Math.PI * leg);
                var course = nextBuoy - position;
                var lateral = new Vector3(course.Z, 0f, -course.X);
                if (lateral.LengthSquared() > .001f) lateral = Vector3.Normalize(lateral);
                return nextBuoy + raceLineSide * arc * (lateral * 10f + Vector3.UnitY * 18f);
            }

            // Approach from the nearer shoulder, then cut in once clear of the player's body.
            float prediction = Math.Min(.55f, distance / 50f);
            var back = playerPosition + playerVelocity * prediction - playerForward * 5.5f;
            float sideClearance = Math.Clamp((along + 3f) / 8f, 0f, 1f) * 12f;
            return back + right * (flankSide * sideClearance);
        }
    }
}
