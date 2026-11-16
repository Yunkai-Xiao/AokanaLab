using System;
using System.Numerics;
using FC.Core;

internal static partial class Program
{
    private static void SpectatorMatch()
    {
        for (int pilot = 0; pilot < Pilots.Count; pilot++)
        {
            var flight = new FlightSession();
            flight.SelectPilot(pilot);
            flight.StartSpectatorMatch();
            int playerBuoys = 0, rivalBuoys = 0, playerBacks = 0, rivalBacks = 0;
            float verticalSpread = 0;
            float minWind = 1f, maxWind = 0f;
            while (!flight.MatchOver)
            {
                int points = flight.PlayerPoints + flight.OpponentPoints;
                flight.Step(default, 1f/30);
                ShoreView.Frame(flight, 16f/9f, 1, out var target, out var fov);
                var audio = new FlightSoundMix(flight);
                minWind = Math.Min(minWind, audio.WindVolume);
                maxWind = Math.Max(maxWind, audio.WindVolume);
                Check(InShoreView(flight.Position, target, fov) && InShoreView(flight.PartnerPosition, target, fov),
                    "A competitor left the auto-framed shore view");
                verticalSpread = Math.Max(verticalSpread, Math.Abs(flight.Position.Y - flight.PartnerPosition.Y));
                if (points == flight.PlayerPoints + flight.OpponentPoints) continue;
                var right = Vector3.Normalize(Vector3.Cross(Vector3.UnitY, target - ShoreView.Eye));
                float side = Vector3.Dot(flight.PointPosition - ShoreView.Eye, right);
                Check(Math.Abs(side) < .01f || side * audio.CuePan > 0f, "Score chime came from the wrong side of the beach view");
                if (flight.PointKind == PracticePoint.Buoy)
                {
                    if (flight.OpponentScored) rivalBuoys++; else playerBuoys++;
                }
                else if (flight.PointKind == PracticePoint.Back)
                {
                    if (flight.OpponentScored) rivalBacks++; else playerBacks++;
                }
            }
            Console.WriteLine($"  pairing {pilot}: buoys {playerBuoys}/{rivalBuoys}, back tags {playerBacks}/{rivalBacks}, vertical separation {verticalSpread:F1}m");
            Check(playerBuoys > 0 && rivalBuoys > 0 && playerBacks > 0 && rivalBacks > 0,
                "A spectator race did not produce competitive buoy and back scoring");
            Check(playerBuoys + rivalBuoys == flight.Score && verticalSpread > 4f, "Course progress or flight lanes missing");
            Check(flight.HeelTrail.Count > 150 && flight.PartnerTrail.Count > 150, "A spectator trail lost its long history");
            Check(maxWind - minWind > .05f, "Flybys did not change the wind level at the beach");
        }
        var a = new FlightSession();
        var b = new FlightSession();
        a.StartSpectatorMatch();
        b.StartSpectatorMatch();
        for (int i = 0; i < 300; i++)
        {
            a.Step(new FlightInput { Throttle = -1, YawDelta = 8, Lift = 1, Touch = true }, Frame);
            b.Step(default, Frame);
        }
        Check(a.Position == b.Position && a.PartnerPosition == b.PartnerPosition, "Spectator input moved a pilot");
        a.Reset();
        Check(a.Spectating && a.PlayerPoints + a.OpponentPoints == 0 && a.MatchSecondsLeft == 600f, "Spectator reset lost mode");
        a.StartMatch();
        a.Step(default, Frame);
        Check(!a.Spectating && a.Velocity == Vector3.Zero && a.MatchActive, "Leaving the beach did not restore pilot controls");
    }

    private static bool InShoreView(Vector3 position, Vector3 target, float fov)
    {
        var forward = Vector3.Normalize(target - ShoreView.Eye);
        var right = Vector3.Normalize(Vector3.Cross(Vector3.UnitY, forward));
        var ray = position - ShoreView.Eye;
        float halfHeight = Vector3.Dot(ray, forward) * MathF.Tan(fov * MathF.PI / 360f);
        return MathF.Abs(Vector3.Dot(ray, right)) < halfHeight * 16f / 9f
            && MathF.Abs(Vector3.Dot(ray, Vector3.Cross(forward, right))) < halfHeight;
    }
}
