using System;
using System.Numerics;
using FC.Core;
using static FC.Verification.PracticeCapture;

internal static partial class Program
{
    private static void MatchBuoys()
    {
        foreach (bool race in new[] { false, true })
        {
            var f = new FlightSession();
            // A fighter can win this short opening sprint against a speeder.
            f.SelectPilot(Pilots.IndexOf("misaki"));
            f.StartMatch();
            int oldPlayer = 0, oldRival = 0;
            for (int i = 0; i < 1200 && f.Score == 0; i++)
            {
                var input = race ? SteerToward(f, f.NextBuoy - f.Position) : default;
                oldPlayer = f.PlayerPoints;
                oldRival = f.OpponentPoints;
                input.Touch = race;
                f.Step(input, Frame);
            }
            Check(f.PointKind == PracticePoint.Buoy && f.PointPosition == FlightSession.Buoys[0] &&
                f.OpponentScored == !race && f.NextBuoyIndex == 1, "Opening buoy winner/target incorrect");
            Check(f.PlayerPoints - oldPlayer == (race ? 1 : 0) && f.OpponentPoints - oldRival == (race ? 0 : 1),
                "Unexpected opening score " + f.PlayerPoints + "-" + f.OpponentPoints);
            Check(f.Repelling == race && f.PartnerRepelling == !race, "Post rebound applied to wrong flyer");
            var sound = new FlightSoundMix(f);
            Check(sound.Cue == FlightCue.Buoy && sound.CuePitch == (race ? 1f : .83f),
                "Buoy sound or scoring side incorrect");
            float DistanceFromPost() => Vector3.Distance(race ? f.Position : f.PartnerPosition, f.PointPosition);
            float startDistance = DistanceFromPost();
            float otherCruise = race ? f.PartnerCruiseSpeed : f.CruiseSpeed;
            Advance(f, new FlightInput { Throttle = 1 }, 24);
            Check(new FlightSoundMix(f).Cue == FlightCue.None && f.PointKind == PracticePoint.Buoy,
                "Score chime repeated over the visual effect");
            Check(DistanceFromPost() - startDistance > 1.7f && (race ? f.CruiseSpeed : f.PartnerCruiseSpeed) == 0,
                "Scoring touch should briefly separate the winner and clear their motor");
            if (race)
            {
                f.GetView(true, 4f, false, out var recoilCamera, out _);
                f.GetView(true, 4f, true, out var normalCamera, out _);
                Check(Vector3.Distance(recoilCamera, normalCamera) < 1.6f, "Buoy tap swung the camera like a full collision");
            }
            Check((race ? f.PartnerCruiseSpeed : f.CruiseSpeed) >= otherCruise, "Post kick stopped the other flyer");
            int recoilFrames = 24;
            while (race ? f.Repelling : f.PartnerRepelling)
            {
                f.Step(default, Frame);
                recoilFrames++;
                Check(recoilFrames <= 32, "Scorer remained locked out too long");
            }
            float displacement = DistanceFromPost() - startDistance;
            Check(recoilFrames >= 29 && displacement >= 1.8f && displacement <= 3.1f,
                $"Unexpected scoring recoil: {displacement:F2}m in {recoilFrames * Frame:F2}s");
            Advance(f, new FlightInput { Throttle = 1 }, 10);
            float motor = race ? f.CruiseSpeed : f.PartnerCruiseSpeed;
            Check(motor > .5f && motor < 2f, "Post winner did not rebuild speed from hover");
        }
        float early = FlightSession.ReachEntry(new Vector3(0,0,13), Vector3.Zero, Vector3.Zero);
        float late = FlightSession.ReachEntry(new Vector3(0,0,16), Vector3.Zero, Vector3.Zero);
        Check(early >= 0 && early < late && late < 1f, "Swept reach did not order competing arrivals");
    }

    private static void MatchFlow()
    {
        var f = new FlightSession();
        f.StartMatch();
        bool playerBack = false, rivalBack = false, post = false;
        for (int i = 0; i < 60 * 120 && !(playerBack && rivalBack && post); i++)
        {
            var target = post ? f.PartnerPosition - f.PartnerForward * 4f : f.NextBuoy;
            var input = SteerToward(f, target - f.Position);
            input.Touch = !playerBack;
            if (playerBack && Vector3.Distance(f.Position, f.PartnerPosition) < 33f)
            {
                input = new FlightInput { Throttle = Math.Clamp(6f - f.CruiseSpeed, -1f, 1f) };
            }
            int oldPlayer = f.PlayerPoints, oldRival = f.OpponentPoints, oldPost = f.NextBuoyIndex;
            f.Step(input, Frame);
            if (oldPlayer == f.PlayerPoints && oldRival == f.OpponentPoints) continue;
            if (f.PointKind == PracticePoint.Buoy) post = true;
            if (f.PointKind != PracticePoint.Back) continue;
            Check(new FlightSoundMix(f).Cue == FlightCue.Back, "Scored back touch played a collision sound");
            Check(f.NextBuoyIndex == oldPost && f.Repelling && f.PartnerRepelling, "Rear touch changed buoy or missed recoil");
            Vector3 victim = f.OpponentScored ? f.Position : f.PartnerPosition;
            Check(Vector3.Distance(victim, f.PointPosition) < 1, "Back field attached to wrong victim");
            rivalBack |= f.OpponentScored;
            playerBack |= !f.OpponentScored;
        }
        Check(post && playerBack && rivalBack, $"Missing actions post {post}, player back {playerBack}, rival back {rivalBack} ({f.PlayerPoints}-{f.OpponentPoints})");
        while (!f.MatchOver) f.Step(default, .25f);
        int finalScore = f.PlayerPoints + f.OpponentPoints;
        Vector3 stopped = f.PartnerPosition;
        f.Step(new FlightInput { Touch = true, Throttle = 1 }, .25f);
        Check(f.MatchSecondsLeft == 0 && stopped == f.PartnerPosition && finalScore == f.PlayerPoints + f.OpponentPoints, "Match continued after time");
        f.Reset();
        Check(f.MatchActive && !f.MatchOver && f.MatchSecondsLeft == 600 && f.PlayerPoints + f.OpponentPoints == 0 &&
            f.PointKind == PracticePoint.None && !f.Repelling && !f.PartnerRepelling && f.NextBuoyIndex == 0,
            "Reset did not restart clean match");
    }

    private static void MissedBuoy()
    {
        var f = new FlightSession();
        for (int i = 0; i < 1800 && !f.Repelling; i++)
            f.Step(SteerToward(f, f.NextBuoy - f.Position), Frame);
        Check(f.Repelling && f.CruiseSpeed == 0 && f.Score == 0 && f.PointKind == PracticePoint.None,
            "Physical post contact should recoil without awarding a point");
        Check(new FlightSoundMix(f).Cue == FlightCue.Rebound, "No impact sound for a physical post hit");
        Vector3 impact = f.Position;
        Advance(f, default, 35);
        Check(f.Repelling && Vector3.Distance(f.Position, impact) > 6f,
            "Flying bodily into a post should still have a full collision response");
    }
}
