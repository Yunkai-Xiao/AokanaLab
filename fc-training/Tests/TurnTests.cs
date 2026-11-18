using System;
using System.Numerics;
using FC.Core;
using static FC.Verification.PracticeCapture;

internal static partial class Program
{
    private static void TurnResponse()
    {
        var pose = new FlightPose();
        void Turn(float yaw, float pitch, Vector3 focus, int ticks)
        {
            for (int i = 0; i < ticks; i++)
                pose.Step(Vector3.UnitZ * 24f, Vector3.UnitX, yaw, default, 1f/120f,
                    false, false, Vector3.UnitZ, 24f, pitch, focus);
        }
        Turn(18, 24, Vector3.Zero, 8);
        Check(pose.Turn.X > pose.Bank && pose.Bank > pose.Dynamics.Y && pose.Dynamics.Y > 0,
            "Gentle turn must appear first in the head, then shoulders, then waist");
        Check(pose.Turn.Y > pose.Turn.W && pose.Turn.W > 0, "Pilot did not look up before pitching up");
        float small = pose.Bank;
        Turn(115, -80, Vector3.Zero, 90);
        Check(pose.Bank > small * 3 && pose.Turn.Y < -.8f && pose.Turn.Z < -.55f,
            "Sharp diving turn should build deeper lean and draw hair out of the turn");
        Turn(-115, 0, Vector3.UnitX, 9);
        Check(pose.Turn.X < 0 && pose.Dynamics.Y > 0 && pose.Turn.Z < -.65f,
            "Head must reverse before the hips and trailing hair even with a buoy to the right");
        Turn(0, 0, Vector3.Zero, 240);
        Check(Math.Abs(pose.Turn.X) + Math.Abs(pose.Turn.Z) + Math.Abs(pose.Dynamics.Y) < .025f,
            "Pose failed to settle back into straight flight");
        pose.Reset();
        Check(pose.Turn == Vector4.Zero, "New flight inherited the previous turn");
        var f = new FlightSession();
        Advance(f, new FlightInput { Throttle = 1 }, 150);
        Advance(f, new FlightInput { Roll = -.6f }, 18);
        Check(f.Pose.Bank < -.15f && f.Pose.Turn.X < -.15f, "Manual left roll should bank the pilot");
        f.Reset();
        Advance(f, new FlightInput { Strafe = 1f }, 24);
        Check(f.Pose.Bank > .25f && f.Pose.Turn.X > .25f, "Lateral correction should engage the shoulders");
        f.Reset();
        Advance(f, new FlightInput { FreeLook = true, YawDelta = 1f }, 15);
        Check(f.Pose.Bank == 0f, "Looking around must not initiate a bank");
    }

    private static void CornerSightline()
    {
        var f = new FlightSession();
        float lookAhead = 0;
        for (int i = 0; i < 3600 && f.NextBuoyIndex != 2; i++)
        {
            var input = SteerToward(f, f.NextBuoy - f.Position);
            input.Touch = f.BuoyTouchReady;
            f.Step(input, Frame);
            if (f.NextBuoyIndex == 1 && f.DistanceToBuoy < 30 && Math.Abs(f.Pose.Bank) < .12f)
                lookAhead = Math.Max(lookAhead, f.Pose.Turn.X);
        }
        Check(f.Score == 2 && lookAhead > .45f, $"No early look into the right-hand corner ({lookAhead:F2})");
    }
}
