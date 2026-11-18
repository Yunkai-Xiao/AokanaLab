using System;
using System.Numerics;
using FC.Core;

internal static partial class Program
{
    private static FlightSession OpeningClinch()
    {
        var flight = new FlightSession();
        flight.SelectPilot(Pilots.IndexOf("misaki"));
        flight.StartMatch();
        Check(flight.HasClinch && !flight.ClinchReady && flight.ClinchSetupState == ClinchSetup.GainSpeed,
            "Stationary opening accepted clinch");
        for (int i = 0; i < 180 && !flight.ClinchReady; i++)
            flight.Step(new FlightInput { Throttle = 1 }, Frame);
        Check(flight.ClinchReady && !flight.PartnerHasClinch, "Misaki's parallel opening did not qualify");
        return flight;
    }

    private static void ManualClinch()
    {
        var f = OpeningClinch();
        var velocity = f.Velocity;
        var position = f.Position;
        var bystander = OpeningClinch();
        bystander.Step(new FlightInput { Throttle = 1 }, Frame);
        f.Step(new FlightInput { Throttle = 1, Skill = true }, Frame);
        Check(f.Clinching && f.LastClinch && !f.ClinchReady && f.ClinchCooldown > 8.9f &&
            new FlightSoundMix(f).Cue == FlightCue.Clinch, "Activation or its one-shot sound missing");
        Check(Vector3.Distance(f.Position, position) <= (velocity.Length() + 1) * Frame &&
            Vector3.Distance(f.Velocity, velocity) <= 32.05f * Frame, "Clinch jumped to the target");
        Check(Vector3.Distance(f.PartnerPosition, bystander.PartnerPosition) < .001f,
            "Attacker displaced rival on entry");
        bool fullRoll = false;
        int tick = 0;
        while (tick++ < 120 && !(fullRoll && f.BackTouchReady))
        {
            f.Step(new FlightInput { Throttle = 1 }, Frame);
            fullRoll |= f.ClinchRoll > .999f;
            Check(f.Clinching && !f.LastClinch && new FlightSoundMix(f).Cue != FlightCue.Clinch &&
                f.PlayerPoints + f.OpponentPoints == 0, "Skill replayed, scored passively or ended before a reach");
        }
        Check(fullRoll && f.BackTouchReady && f.PartnerVelocity.Length() > 6,
            "Inversion didn't produce a reachable moving rear sector");
        var heel = PracticeFlyer.ActiveHeel(Pilots.IndexOf("misaki"), f.Pose.Body, f.Pose.Flow,
            f.Pose.Propulsion, f.Pose.Dynamics, f.Pose.Turn);
        var invertedHeel = f.Position - f.Right * heel.X - f.Up * heel.Y + f.Forward * heel.Z;
        Check(Vector3.Distance(invertedHeel, f.ActiveHeel) < .002f, "Shoe trail detached during inversion");
        Console.WriteLine($"  Misaki opening: rear touch ready {tick * Frame:F2}s after X; separation {Vector3.Distance(f.Position, f.PartnerPosition):F1} m");
        f.Step(new FlightInput { Touch = true }, Frame);
        Check(f.LastBackTouched && f.LastPointAwarded == PracticePoint.Back && f.PlayerPoints == 1 &&
            f.Repelling && f.PartnerRepelling && !f.Clinching, "Clinch F bypassed ordinary scoring/rebound");
        Check(f.ClinchRoll > .9f, "Cancelling snapped the pilot upright");
        Advance(f, default, 30);
        Check(f.ClinchRoll == 0 && !f.ClinchReady && f.ClinchCooldown > 0, "Recovery ignored roll/cooldown");
        f.ToggleDrill();
        Check(!f.Clinching && f.ClinchCooldown == 0 && !f.ClinchReady && f.HasClinch, "Stale skill after mode change");
    }

    private static void ClinchDefense()
    {
        var f = new FlightSession();
        f.StartMatch();
        Check(!f.HasClinch && f.PartnerHasClinch, "Roster ownership incorrect");
        for (int i = 0; i < 200 && !f.PartnerClinching; i++)
            f.Step(new FlightInput { Skill = true, Throttle = 1 }, Frame);
        Check(f.PartnerClinching && f.LastPartnerClinch && !f.Clinching &&
            new FlightSoundMix(f).Cue == FlightCue.Clinch, "Rival did not take the same close opening");
        Advance(f, new FlightInput { Throttle = 1 }, 24);
        Check(f.PartnerClinchRoll > .99f && !f.LastPartnerClinch && !f.Repelling, "Rival inversion missing");
        f.Step(new FlightInput { Dash = true, Throttle = 1 }, Frame);
        Check(f.Dashing && !f.PartnerClinching && f.PartnerClinchCooldown > 0 &&
            f.PartnerClinchRoll > .9f, "Defender's dash did not escape immediately");
        Advance(f, new FlightInput { Throttle = 1 }, 36);
        Check(f.PartnerClinchRoll == 0 && f.Speed > 30 && f.OpponentPoints == 0, "Escape froze or rewarded the attacker");

        f = OpeningClinch();
        f.Step(new FlightInput { Skill = true, Throttle = 1 }, Frame);
        f.Step(new FlightInput { YawDelta = 100, Throttle = 1 }, Frame);
        Check(!f.Clinching && f.ClinchCooldown > 0 && f.Speed > 5f, "Hard turn failed to break formation");
        f = OpeningClinch();
        f.Step(new FlightInput { YawDelta = 100, Throttle = 1 }, Frame);
        Check(!f.ClinchReady, "Misaligned headings qualified");
        f.Step(new FlightInput { Skill = true }, Frame);
        Check(!f.Clinching && f.ClinchCooldown == 0, "Invalid press consumed cooldown");

        foreach (int player in new[] { 0, 1 })
        {
            f = new FlightSession();
            f.SelectPilot(player);
            f.StartSpectatorMatch();
            bool inverted = false, reached = false;
            for (int i = 0; i < 1800 && !reached; i++)
            {
                f.Step(default, Frame);
                inverted |= Math.Max(f.ClinchRoll, f.PartnerClinchRoll) > .99f;
                reached = inverted && f.LastPointAwarded == PracticePoint.Back && f.OpponentScored == (player == 0);
            }
            Check(inverted && reached, "Spectator Misaki did not invert and earn a normal rear touch on side " + player);
        }
    }

    private static void FullSpeedClinch()
    {
        Vector3? reference = null;
        foreach (int hz in new[] { 30, 60, 144 })
        {
            float dt = 1f / hz;
            var f = new FlightSession();
            f.SelectPilot(Pilots.IndexOf("misaki"));
            f.StartMatch();
            // Let the speeder establish a lead, then catch her shoulder at Misaki's full cruise.
            for (int n = 0; n < hz / 2; n++) f.Step(default, dt);
            for (int n = 0; n < 3 * hz && f.CruiseSpeed < 21.49f; n++)
                f.Step(new FlightInput { Throttle = 1 }, dt);
            Check(f.Speed > 20f && f.ClinchReady, "Full-speed match approach didn't qualify at " + hz + " Hz");
            for (int n = 0; n < hz / 2; n++)
            {
                var before = f.Velocity;
                var position = f.Position;
                f.Step(new FlightInput { Throttle = 1, Skill = n == 0 }, dt);
                Check(f.Clinching && Vector3.Distance(before, f.Velocity) <= 32.05f * dt &&
                    Vector3.Distance(position, f.Position) <= 1.35f * 21.5f * dt + .001f &&
                    f.Speed <= 1.35f * 21.5f, "Full-speed track exceeded finite acceleration/speed budget");
            }
            Check(f.ClinchRoll > .999f, "Slow frame rate prevented full inversion");
            var offset = f.Position - f.PartnerPosition;
            if (reference.HasValue)
                Check(Vector3.Distance(reference.Value, offset) < .25f, "Refresh rate changed the moving slot");
            else reference = offset;
        }
    }
}
