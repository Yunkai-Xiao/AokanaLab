using System;
using System.Numerics;
using FC.Core;

internal static class RivalTests
{
    private const float Step = 1f / 120f;

    internal static void RaceAndFlank()
    {
        var rival = new FlightPartner();
        var guidance = new MatchOpponent();
        guidance.Reset();
        Vector3 buoy = FlightSession.Buoys[0];
        Vector3 player = buoy + new Vector3(-7, 0, -66);
        rival.ResetMatch(buoy + new Vector3(7, 0, -66), Vector3.UnitZ);
        int tick = 0;
        while (Vector3.Distance(rival.Position, buoy) > FlightSession.TouchReach && tick++ < 1200)
            rival.FlyMatch(guidance, player, Vector3.UnitZ, Vector3.Zero, buoy, 0, Step);
        Check(tick < 1200 && !guidance.HuntingBack, "The rival failed to take the opening buoy against a hovering player");
        Check(rival.CruiseSpeed > 18, "The rival never built speed on approach");
        Vector3 bounce = -Vector3.UnitZ * 18f;
        rival.SetReboundVelocity(bounce);
        Check(rival.CruiseSpeed == 0 && rival.Velocity == bounce, "Buoy contact did not reset rival thrust");
        rival.Drift(bounce, Step);
        for (int i = 0; i < 60; i++)
            rival.FlyMatch(guidance, player, Vector3.UnitZ, Vector3.Zero, FlightSession.Buoys[1], 1, Step);
        Check(rival.CruiseSpeed > 3 && rival.CruiseSpeed < 5, "The rival failed to rebuild speed gradually");

        foreach (int side in new[] { -1, 1 })
        {
            player = new Vector3(0, 55, 0);
            Vector3 playerVelocity = Vector3.UnitZ * 6;
            rival.ResetMatch(player + new Vector3(side * 7, 0, 18), Vector3.UnitZ);
            guidance.Reset();
            bool rearTouch = false;
            for (int i = 0; i < 960; i++)
            {
                player += playerVelocity * Step;
                rival.FlyMatch(guidance, player, Vector3.UnitZ, playerVelocity, player + Vector3.UnitZ * 200, 1, Step);
                Check(Vector3.Distance(player, rival.Position) > FlightSession.BodyContactDistance,
                    "The rival crossed through the player instead of flanking");
                if (guidance.HuntingBack && FlightPartner.CanReachBack(rival.Position, player, Vector3.UnitZ))
                {
                    rearTouch = true;
                    break;
                }
            }
            Check(rearTouch, "The rival failed to get from a lead position to the player's back");
            guidance.BreakOff(scoredBack: true);
            Vector3 nextPost = player + Vector3.UnitZ * 200;
            for (int i = 0; i < 600; i++)
            {
                var aim = guidance.Aim(rival.Position, player, Vector3.UnitZ, playerVelocity, nextPost, 1, Step);
                Check(!guidance.HuntingBack && aim == nextPost, "Rival farmed the same rear touch without racing the post");
            }
        }
    }

    private static void Check(bool passed, string message)
    {
        if (!passed) throw new InvalidOperationException(message);
    }
}
