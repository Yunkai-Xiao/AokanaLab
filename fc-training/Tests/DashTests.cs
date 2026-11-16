using System;
using System.Numerics;
using FC.Core;
using static FC.Verification.PracticeCapture;

internal static partial class Program
{
    private static void StraightDash()
    {
        for (int i = 0; i < Pilots.Count; i++)
        {
            var f = new FlightSession();
            f.SelectPilot(i);
            // Start with lateral velocity to check the thrust takes over immediately.
            Advance(f, new FlightInput { Strafe = -1 }, 18);
            var start = f.Position;
            var heading = f.Forward;
            f.Step(new FlightInput { Dash = true }, Frame);
            Advance(f, new FlightInput { YawDelta = 6, PitchDelta = 2, Strafe = 1, Lift = 1 }, 16);
            Check(f.Dashing && f.Speed > 1.9f * Pilots.Get(i).TopSpeed, "Missing dash peak for pilot " + i);
            Check(Vector3.Cross(f.Position - start, heading).Length() < .001f &&
                Vector3.Dot(heading, f.Forward) > .9999f, "Steered off dash heading");
            f.Step(new FlightInput { FreeLook = true, YawDelta = 90 }, Frame);
            Check(Vector3.Dot(f.ViewForward, heading) < .1f, "Dash locked free look");
            Advance(f, default, 45);
            Check(!f.Dashing && f.DashCooldown > 4 && f.Speed < 1f, "Thrust did not release to hover");
            f.Step(new FlightInput { Dash = true }, Frame);
            Check(!f.Dashing, "Skipped recharge");
            Advance(f, default, 320);
            f.Step(new FlightInput { Dash = true }, Frame);
            Check(f.Dashing, "Recharge did not restore dash");
            f.Step(new FlightInput { Brake = true }, Frame);
            Check(!f.Dashing && f.DashCooldown > 5, "Brake cancellation refunded dash");
            f.Reset();
            Check(!f.Dashing && f.DashCooldown == 0, "Restart retained a dash");
        }
    }

    private static void DashContact()
    {
        var f = new FlightSession();
        for (int i = 0; i < 1800 && f.DistanceToBuoy > 24; i++)
            f.Step(SteerToward(f, f.NextBuoy - f.Position), Frame);
        f.Step(new FlightInput { Dash = true }, Frame);
        Check(f.Dashing, "Dash failed before buoy");
        for (int i = 0; i < 45 && f.Score == 0; i++)
            f.Step(new FlightInput { Touch = true }, Frame);
        Check(f.Score == 1 && f.Repelling && !f.Dashing, "Boost skipped scoring or ignored recoil");
        f.Step(new FlightInput { Dash = true }, Frame);
        Check(!f.Dashing && f.CruiseSpeed == 0, "Dash overrode contact recovery");

        f.StartMatch();
        bool rivalDashed = false;
        for (int i = 0; i < 90 * 60 && !rivalDashed; i++)
        {
            f.Step(default, Frame);
            rivalDashed = f.PartnerBursting && f.PartnerVelocity.Length() > 1.75f * Pilots.Get(1).TopSpeed;
        }
        Check(rivalDashed, "Rival never used dash in the playable match");
    }
}
