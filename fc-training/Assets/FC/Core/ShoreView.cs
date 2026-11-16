using System;
using System.Numerics;

namespace FC.Core
{
    public static class ShoreView
    {
        // A tripod on dry sand, at standing eye height. It pans without leaving the shore.
        public static readonly Vector3 Eye = new Vector3(-18f, Coast.GroundHeight(-18f, -101f) + 1.68f, -101f);

        private static Vector3 Midline(Vector3 pilotRay, Vector3 rivalRay)
            => Vector3.Normalize(Vector3.Normalize(pilotRay) + Vector3.Normalize(rivalRay));

        internal static Vector3 Heading(FlightSession flight)
        {
            var sum = Midline(flight.Position - Eye, flight.PartnerPosition - Eye) * 3f;
            // A tripod operator follows the developing turn; locking onto the instantaneous
            // midpoint would pan away much of a climb or a sudden change of pace.
            for (int seconds = 1; seconds <= 3; seconds++)
            {
                int first = Math.Max(0, flight.HeelTrail.Count - seconds * 30);
                int second = Math.Max(0, flight.PartnerTrail.Count - seconds * 24);
                sum += Midline(flight.HeelTrail[first] - Eye, flight.PartnerTrail[second] - Eye);
            }
            return Vector3.Normalize(sum);
        }

        public static void Frame(FlightSession flight, float aspect, float zoom, out Vector3 target, out float fov)
        {
            var a = flight.Position - Eye;
            var b = flight.PartnerPosition - Eye;
            var heading = Heading(flight);
            var right = Vector3.Normalize(Vector3.Cross(Vector3.UnitY, heading));
            var up = Vector3.Cross(heading, right);
            float spread = 0f;
            for (int i = 0; i < 2; i++)
            {
                Vector3 ray = i == 0 ? a : b;
                float depth = Math.Max(1f, Vector3.Dot(ray, heading));
                spread = Math.Max(spread, Math.Max(Math.Abs(Vector3.Dot(ray, right)) / Math.Max(.6f, aspect),
                    Math.Abs(Vector3.Dot(ray, up))) / depth);
            }
            float meanDistance = (a.Length() + b.Length()) * .5f;
            float angle = 2f * (float)Math.Atan(spread * 1.45f + 32f / meanDistance) * 180 / (float)Math.PI;
            float opening = Math.Clamp((flight.MatchSecondsLeft - 590f) / 6f, 0f, 1f);
            fov = Math.Clamp(Math.Max(30f + 31f * opening, angle) * zoom, 13f, 88f);
            target = Eye + heading - up * (float)Math.Tan(fov * .16f * Math.PI / 180);
        }
    }
}
