using System;
using System.Numerics;
using FC.Core;

internal static partial class Program
{
    private static void SpectatorAerobatics()
    {
        for (int pilot = 0; pilot < Pilots.Count; pilot++)
        {
            var race = new FlightSession();
            race.SelectPilot(pilot);
            race.StartSpectatorMatch();
            float limitA = Pilots.Get(pilot).TopSpeed, limitB = Pilots.Get((pilot + 1) % Pilots.Count).TopSpeed;
            float entryA = 0, entryB = 0, winding = 0;
            // Compare against speed three quarters of a second ago to measure the acceleration itself.
            var speedHistory = new Vector2[45];
            bool wasSpiralling = false, climbed = false, sprinted = false, recovered = false, scoredAfter = false;
            for (int tick = 0; tick < 120 * 60; tick++)
            {
                Vector3 player = race.Position, rival = race.PartnerPosition;
                race.Step(default, Frame);

                Check(Vector3.Distance(player, race.Position) < 80f * Frame &&
                    Vector3.Distance(rival, race.PartnerPosition) < 80f * Frame, "Abrupt position jump");
                bool spiralling = race.Maneuver == SpectatorManeuver.ClimbingSpiral;
                if (spiralling && !wasSpiralling)
                {
                    entryA = player.Y; entryB = rival.Y; winding = 0;
                }
                if (spiralling || wasSpiralling)
                {
                    var before = player - rival;
                    var after = race.Position - race.PartnerPosition;
                    float cross = before.X * after.Z - before.Z * after.X;
                    float dot = before.X * after.X + before.Z * after.Z;
                    winding += MathF.Atan2(cross, dot);
                    if (MathF.Abs(winding) > MathF.PI * 1.5f && race.Position.Y > entryA + 18 && race.PartnerPosition.Y > entryB + 18)
                        climbed = true;
                }
                wasSpiralling = spiralling;

                float speedA = race.Velocity.Length(), speedB = race.PartnerVelocity.Length();
                int slot = tick % speedHistory.Length;
                Vector2 earlier = speedHistory[slot];
                speedHistory[slot] = new Vector2(speedA, speedB);
                if (climbed && ((race.SpectatorBursting && speedA > limitA * 1.55f && speedA - earlier.X > 10f) ||
                                (race.PartnerBursting && speedB > limitB * 1.55f && speedB - earlier.Y > 10f)))
                    sprinted = true;
                if (sprinted && !race.SpectatorBursting && !race.PartnerBursting &&
                    speedA < limitA + 9f && speedB < limitB + 9f) recovered = true;
                if (sprinted && race.LastPointAwarded != PracticePoint.None) scoredAfter = true;
                if (recovered && scoredAfter) break;
            }
            Check(climbed, $"Pair {pilot} never wound most of a turn around each other while both climbing");
            Check(sprinted && recovered, $"Pair {pilot} did not reach and recover from breakaway speed");
            Check(scoredAfter, $"Pair {pilot} did not return to scoring play after its breakaway");
            race.StartMatch();
            Check(race.Maneuver == SpectatorManeuver.Race && !race.SpectatorBursting && !race.PartnerBursting,
                "Returning to the playable match retained a spectator maneuver");
        }
    }
}
