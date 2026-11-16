using System;
using System.Numerics;

namespace FC.Core
{
    public enum FlightCue { None, Buoy, Back, Rebound }

    public readonly struct FlightSoundMix
    {
        public readonly FlightCue Cue;
        public readonly float CuePitch;
        public readonly float CueVolume;
        // Signed stereo position, positive on the camera's right.
        public readonly float CuePan;
        public readonly float WindVolume;
        public readonly float WindPitch;
        public readonly float WindPan;

        public FlightSoundMix(FlightSession flight)
        {
            Cue = flight.LastPointAwarded == PracticePoint.Buoy ? FlightCue.Buoy
                : flight.LastPointAwarded == PracticePoint.Back ? FlightCue.Back
                : flight.LastRepelled ? FlightCue.Rebound : FlightCue.None;
            CuePitch = flight.LastPointAwarded != PracticePoint.None && flight.OpponentScored ? .83f : 1f;
            float speed = Math.Min(flight.Dashing ? 1.45f : 1f, flight.Speed / 32f);
            WindVolume = .21f * speed * speed;
            WindPitch = .72f + .40f * speed;
            CueVolume = .8f;
            CuePan = WindPan = 0f;
            if (!flight.Spectating) return;

            var a = flight.Position - ShoreView.Eye;
            var b = flight.PartnerPosition - ShoreView.Eye;
            var right = Vector3.Normalize(Vector3.Cross(Vector3.UnitY, ShoreView.Heading(flight)));
            float airA = Flyby(a, flight.Velocity, out float pitchA);
            float airB = Flyby(b, flight.PartnerVelocity, out float pitchB);
            float air = airA + airB;
            WindVolume = .026f + .23f * Math.Max(airA, airB) + .07f * Math.Min(airA, airB);
            WindPitch = (.68f * .016f + airA * pitchA + airB * pitchB) / (.016f + air);
            WindPan = (ScreenPan(a, right) * airA + ScreenPan(b, right) * airB) / (.016f + air);
            if (Cue == FlightCue.None) return;
            var impact = Cue == FlightCue.Rebound ? (a + b) * .5f : flight.PointPosition - ShoreView.Eye;
            CuePan = ScreenPan(impact, right);
            // Keep the score announcement audible even at the far corners of the course.
            CueVolume = .62f + .24f / (1f + impact.LengthSquared() / (220f * 220f));
        }

        private static float ScreenPan(Vector3 ray, Vector3 right)
            => Math.Clamp(2.6f * Vector3.Dot(ray, right) / Math.Max(1f, ray.Length()), -.82f, .82f);

        private static float Flyby(Vector3 ray, Vector3 velocity, out float pitch)
        {
            // Leave headroom above cruise so a fast breakaway across the shore has a distinct flyby.
            float speed = Math.Min(1.65f, velocity.Length() / 32f);
            float closing = -Vector3.Dot(ray, velocity) / Math.Max(1f, ray.Length());
            pitch = .73f + .27f * speed + .10f * Math.Clamp(closing / 30f, -1f, 1f);
            return speed * speed / (1f + ray.LengthSquared() / (165f * 165f));
        }
    }
}
