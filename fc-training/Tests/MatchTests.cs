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
            Check(f.PlayerBuoyPoints == (race ? 1 : 0) && f.OpponentBuoyPoints == (race ? 0 : 1),
                "Match report assigned the opening buoy to the wrong flyer");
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
            if (!race && f.PartnerCornerExitFlash > 0)
                Check(motor >= .55f * Pilots.Get((Pilots.IndexOf("misaki") + 1) % Pilots.Count).TopSpeed,
                    "The rival's aligned relaunch failed to restore cruise");
            else
                Check(motor > .5f && motor < 2f, "Post winner did not rebuild speed from hover");
            f.Reset();
            Check(f.PlayerBuoyPoints == 0 && f.OpponentBuoyPoints == 0, "Buoy breakdown survived a restart");
        }
        float early = FlightSession.ReachEntry(new Vector3(0,0,13), Vector3.Zero, Vector3.Zero);
        float late = FlightSession.ReachEntry(new Vector3(0,0,16), Vector3.Zero, Vector3.Zero);
        Check(early >= 0 && early < late && late < 1f, "Swept reach did not order competing arrivals");
    }

    private static void CornerExits()
    {
        var f = new FlightSession();
        Contact(f, true);
        Check(f.CornerExitAvailable && !f.CornerExitReady, "Fast touch must arm the exit but respect recoil");
        while (f.Repelling) f.Step(default, Frame);
        var away = SteerToward(f, f.Position - f.NextBuoy);
        away.Touch = true;
        away.Throttle = 0;
        f.Step(away, Frame);
        Check(f.CornerExitFlash == 0 && f.CornerExitAvailable, "Wrong heading received a boost");
        var aim = SteerToward(f, f.NextBuoy - f.Position);
        aim.Throttle = 0;
        f.Step(aim, Frame);
        Check(f.CornerExitReady && f.CornerExitFlash == 0, "Heading alone should not launch the player");
        int score = f.Score;
        f.Step(new FlightInput { Touch = true }, Frame);
        Check(f.CornerExitFlash > .8f && !f.CornerExitAvailable && f.CruiseSpeed >= .54f * FlightSession.MaxSpeed &&
            f.Score == score && !f.Dashing, "Aligned exit must restore cruise without spending dash or adding a point");
        Check(new FlightSoundMix(f).Cue == FlightCue.CornerExit, "Local relaunch did not play its pickup sound");
        f.Step(default, Frame);
        Check(new FlightSoundMix(f).Cue == FlightCue.None && f.CornerExitFlash > 0, "Exit sound retriggered on its HUD flash");

        f.Reset();
        Contact(f, true);
        Advance(f, default, 95);
        aim = SteerToward(f, f.NextBuoy - f.Position);
        aim.Touch = true;
        f.Step(aim, Frame);
        Check(!f.CornerExitAvailable && f.CornerExitFlash == 0 && f.CruiseSpeed < 1, "Expired exit still usable");

        f.Reset();
        for (int i = 0; i < 3600 && f.Score == 0; i++)
        {
            var slow = SteerToward(f, f.NextBuoy - f.Position);
            slow.Throttle = f.CruiseSpeed < 7 ? 1 : 0;
            slow.Touch = true;
            f.Step(slow, Frame);
        }
        Check(f.Score == 1 && !f.CornerExitAvailable, "Slow taps should still score normally");
    }

    private static void CornerExitAudio()
    {
        var f = new FlightSession();
        Check(new FlightSoundMix(f).DashAirVolume == 0, "Idle shoes emitted dash airflow");
        var thrust = new FlightInput { Dash = true, Throttle = 1f };
        f.Step(thrust,Frame);
        var onset = new FlightSoundMix(f);
        Check(onset.Cue == FlightCue.Dash && onset.DashAirVolume > 0 && onset.DashAirPan == 0,
            "Local dash onset did not start at the pilot");
        for (int n=0;n<10;n++)
        {
            f.Step(thrust,Frame);
            Check(new FlightSoundMix(f).Cue == FlightCue.None, "Holding dash repeated the shoe onset");
        }
        float peak = new FlightSoundMix(f).DashAirVolume;
        f.Step(new FlightInput { Brake=true },Frame);
        float release = new FlightSoundMix(f).DashAirVolume;
        Check(peak > onset.DashAirVolume && release > 0 && release < peak, "Dash air did not attack and release smoothly");
        for (int n=0;n<12;n++) f.Step(default,Frame);
        Check(new FlightSoundMix(f).DashAirVolume == 0,"Cancelled dash air lingered");
        bool heardFirst = false, heardRival = false;
        bool dashFirst = false, dashRival = false;
        for (int pilot = 0; pilot < Pilots.Count && !(heardFirst && heardRival && dashFirst && dashRival); pilot++)
        {
            f.SelectPilot(pilot);
            f.StartSpectatorMatch();
            while (!f.MatchOver && !(heardFirst && heardRival && dashFirst && dashRival))
            {
                f.Step(default, Frame);
                var mix = new FlightSoundMix(f);
                if (mix.Cue == FlightCue.Dash && f.LastDash != f.LastPartnerDash)
                {
                    var source = (f.LastPartnerDash ? f.PartnerPosition : f.Position) - ShoreView.Eye;
                    var cameraRight = Vector3.Normalize(Vector3.Cross(Vector3.UnitY, ShoreView.Heading(f)));
                    float pan = Math.Clamp(2.6f*Vector3.Dot(source,cameraRight)/source.Length(),-.82f,.82f);
                    Check(Math.Abs(pan-mix.CuePan)<.0001f,"Dash onset panned away from its flyer");
                    dashFirst |= f.LastDash;
                    dashRival |= f.LastPartnerDash;
                }
                if (mix.Cue != FlightCue.CornerExit) continue;
                bool rival = f.LastPartnerCornerExit;
                var ray = (rival ? f.PartnerPosition : f.Position) - ShoreView.Eye;
                var right = Vector3.Normalize(Vector3.Cross(Vector3.UnitY, ShoreView.Heading(f)));
                float expected = Math.Clamp(2.6f * Vector3.Dot(ray, right) / ray.Length(), -.82f, .82f);
                Check(Math.Abs(mix.CuePan - expected) < .0001f, "Shore sound panned away from its skater");
                heardFirst |= f.LastCornerExit;
                heardRival |= rival;
            }
        }
        Check(heardFirst && heardRival && dashFirst && dashRival, "A spectator did not hear both pilots' exits and shoe bursts");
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
