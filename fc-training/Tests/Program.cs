using System;
using System.Numerics;
using FC.Core;
using static FC.Verification.PracticeCapture;

internal static partial class Program
{
    private const float Frame = 1f / 60f;

    private static void Main()
    {
        Run("Misaki follows an inverted moving slot and must reach to score", ManualClinch);
        Run("Either AI pilots Misaki and defenders can dash away from her clinch", ClinchDefense);
        Run("Full-speed inverted pursuit has bounded acceleration at 30, 60 and 144 Hz", FullSpeedClinch);
        Run("All four pilots dash on a fixed heading, brake out and recharge", StraightDash);
        Run("A dash can claim a buoy and the rebound interrupts its thrust", DashContact);
        Run("The four flight profiles power player and rival acceleration, cornering and level speed", PilotPerformance);
        Run("Both pilots can claim a shared buoy and only its winner rebounds", MatchBuoys);
        Run("A fast buoy touch opens a timed, directional corner exit for the scorer", CornerExits);
        Run("Corner exit audio fires once and follows both AI pilots across the shore", CornerExitAudio);
        Run("Beach spectators watch autonomous pilots race and tag throughout a regulation match", SpectatorMatch);
        Run("Spectators see both pilots wind upwards and break away at sprint speed", SpectatorAerobatics);
        Run("Rear touches and post scores share one match and clock", MatchFlow);
        Run("Flying into the post without reaching repels without scoring", MissedBuoy);
        Run("Free look can look backwards without changing flight or second's bearing", FreeLook);
        Run("Flight turns sharply while retaining speed, brakes to hover and permits lateral movement", Steering);
        Run("Pitch can cross vertical and roll rotates the camera horizon", Attitude);
        Run("Clearance and world bounds contain movement", Bounds);
        Run("Low-altitude flight clears the beach and climbs over the offshore island", Ground);
        Run("Sea reflections reconstruct island heights without filling open water", ReflectionTerrain);
        Run("Only requested touches in order count, four complete a lap, reset clears the session", Course);
        Run("Common refresh rates produce similar trajectories", FrameRates);
        Run("Flyer back touches reject front and side, require separation before scoring again", BackContact);
        Run("Training reach and brief input buffering forgive fast buoy passes", BufferedContact);
        Run("Chase drill follows its target, counts a back touch, and resets without changing mode", Chase);
        Run("Body collisions repel both flyers without a touch and require fresh acceleration", Collision);
        Run("A moving partner repels a hovering pilot on frontal contact without awarding a point", HoverCollision);
        Run("Training throttle, coast, deceleration and brake have distinct predictable speeds", TrainingSpeed);
        Run("Trail preserves the flown turn, ages out old samples, and clears on restart", Trail);
        Run("Contrail follows the moving skate without moving the map trace", HeelTrail);
        Run("Camera follows the current view and stays clear of terrain", Camera);
        Run("Equal throttle gains speed in a dive, loses speed in a climb, and recovers on level flight", Gravity);
        Run("Gravity respects hover, pure lift, braking, dive cap and floor/ceiling contact", GravityLimits);
        Run("Dive gain is stable at different frame rates", GravityFrameRates);
        Run("Pilot articulation banks into turns, accelerates, lags hair, reaches and braces for braking", PilotArticulation);
        Run("Pilot and rival poses track acceleration, weight transfer, dash and recoil on the simulation clock", PilotMotionDynamics);
        Run("Straight thrust stays balanced across both shoes and shifts only in a bank", FlightThrust);
        Run("Gaze leads the shoulders, hips and hair through turns and reversals", TurnResponse);
        Run("A flyer sights the outgoing buoy before turning at a course corner", CornerSightline);
        Run("Each pilot has distinct human-scale geometry, a registered face and anchored wind surfaces", PilotMeshes);
        Run("Match rival races a buoy, rebuilds thrust and flanks a moving player for a rear touch", RivalTests.RaceAndFlank);
    }

    private static void FreeLook()
    {
        var session = new FlightSession();
        string report = session.GetCallout();
        session.Step(new FlightInput { FreeLook = true, YawDelta = 180 }, Frame);
        Check(Vector3.Dot(session.ViewForward, session.Forward) < -0.99f, "View did not turn");
        Check(session.Forward == Vector3.UnitZ && report == session.GetCallout(), "Pilot or callout rotated");
        session.Step(default, Frame);
        Check(Vector3.Dot(session.ViewForward, session.Forward) > 0.999f, "View did not recenter");
    }

    private static void Steering()
    {
        var session = new FlightSession();
        Advance(session, new FlightInput { Throttle = 1 }, 240);
        session.Step(new FlightInput { YawDelta = 120f }, Frame);
        Advance(session, default, 10);
        Check(Vector3.Dot(Vector3.Normalize(session.Velocity), session.Forward) > 0.99f, "Turn lagged");
        Check(session.Speed > FlightSession.MaxSpeed * 0.95f, "Turn lost too much speed");
        Advance(session, new FlightInput { Brake = true }, 90);
        Check(session.Speed < 0.01f, "Brake did not stop at hover");
        Advance(session, new FlightInput { Strafe = 1, Lift = 1 }, 10);
        Check(Vector3.Dot(session.Velocity, session.Right) > 9 && session.Velocity.Y > 9,
            "Lateral and vertical control unavailable at hover");
    }

    private static void Attitude()
    {
        var session = new FlightSession();
        session.Step(new FlightInput { PitchDelta = 120 }, Frame);
        Check(session.Forward.Y > 0.8f && session.Forward.Z < -0.4f, "Pitch stopped at vertical");
        session.Reset();
        Advance(session, new FlightInput { Roll = 1 }, 36);
        Check(session.Right.Y < -0.99f && Math.Abs(session.ViewUp.X) > 0.99f, "Bank did not affect view");
        Check(Vector3.Dot(session.Forward, Vector3.UnitZ) > 0.99f, "Roll drifted off heading");
    }

    private static void Bounds()
    {
        var session = new FlightSession();
        Advance(session, new FlightInput { Lift = -1 }, 120);
        Check(session.Position.Y >= 2 && session.Velocity.Y == 0f, "Below floor");
        Advance(session, new FlightInput { Lift = 1, Throttle = 1 }, 3000);
        Check(session.Position.Y == 320 && session.Position.Z == 700, "Escaped practice volume");
        Check(session.Velocity.Z == 0f && session.Velocity.Y == 0f, "Outward velocity at boundary");
    }

    private static void Course()
    {
        var session = new FlightSession();
        session.Step(new FlightInput { Touch = true }, Frame);
        Check(session.Score == 0 && !session.LastTouchScored, "Scored at spawn");
        FlyTo(session, FlightSession.Buoys[3]);
        session.Step(new FlightInput { Touch = true }, Frame);
        Check(session.Score == 0, "Out-of-order buoy counted");
        for (int i = 0; i < FlightSession.Buoys.Count; i++)
        {
            FlyTo(session, session.NextBuoy);
            Check(session.Score == i && session.GetCallout().Contains("In reach"), "Passive/faulty touch");
            session.Step(new FlightInput { Touch = true }, Frame);
            Check(session.Score == i + 1 && session.LastTouchScored, "Could not touch target " + i);
            Check(session.PointKind == PracticePoint.Buoy && session.PointPosition == FlightSession.Buoys[i],
                "Buoy effect followed the next target");
        }
        Check(session.Laps == 1 && session.NextBuoyIndex == 0, "Lap did not wrap");
        session.Reset();
        Check(session.Score == 0 && session.Laps == 0 && session.Speed == 0 && !session.LastTouchScored,
            "Reset did not clear session");
        Check(session.Position == new Vector3(0, 6, -100), "Reset missed spawn");
    }

    private static void Ground()
    {
        var session = new FlightSession();
        Advance(session, new FlightInput { Lift = -1 }, 120);
        Check(Coast.GroundHeight(0, -100) > 0f, "Starting beach has no raised sand");
        Check(Math.Abs(session.Position.Y - Coast.GroundHeight(0, -100) - 2f) < 0.01f,
            "Could descend under the beach");
        float yaw = (float)(Math.Atan2(-490, 560) * 180 / Math.PI);
        session.Step(new FlightInput { YawDelta = yaw }, Frame);
        float peak = 0f;
        for (int i = 0; i < 2400; i++)
        {
            session.Step(new FlightInput { Throttle = 1, Lift = -0.2f }, Frame);
            Vector3 position = session.Position;
            float surface = Coast.GroundHeight(position.X, position.Z);
            Check(position.Y >= surface + 1.99f, "Pilot clipped terrain");
            peak = Math.Max(peak, surface);
        }
        Check(peak > 45f, "Pilot did not cross raised terrain");
    }

    private static void ReflectionTerrain()
    {
        Check(Coast.GroundHeight(110,95) > 19 && Coast.GroundHeight(116,95) < 8,
            "The reef navigation light needs local collision clearance up to its roof");
        byte[] map = Coast.BuildReflectionMap();
        int size = Coast.ReflectionSize;
        var bounds = Coast.ReflectionProjection;
        Check(map.Length == 4 * size * size, "Reflection map dimensions changed");
        foreach (var p in new[] { new Vector2(-490,460), new Vector2(670,680), new Vector2(0,240) })
        {
            int x = (int)((p.X - bounds.X) * bounds.Z * size);
            int z = (int)((p.Y - bounds.Y) * bounds.W * size);
            float worldX = bounds.X + (x + .5f) / (size * bounds.Z);
            float worldZ = bounds.Y + (z + .5f) / (size * bounds.W);
            int height = map[(z * size + x) * 4 + 3];
            Check(Math.Abs(height - Coast.GroundHeight(worldX,worldZ)) <= 1f,
                "Reflected coast differs from the visible island at " + p);
        }
    }

    private static void FlyTo(FlightSession session, Vector3 target)
    {
        // Exercise the public controls, rather than teleporting to touch targets.
        for (int i = 0; i < 1800; i++)
        {
            Vector3 delta = target - session.Position;
            if (delta.Length() <= FlightSession.TouchReach - 1) return;
            session.Step(SteerToward(session, delta), Frame);
        }
        throw new Exception("Could not fly to " + target);
    }

    private static void FrameRates()
    {
        Vector3 AtRate(int frames)
        {
            var session = new FlightSession();
            for (int i = 0; i < frames; i++)
                session.Step(new FlightInput { Throttle = 1, YawDelta = 90f / frames }, 1f / frames);
            return session.Position;
        }
        Check(Vector3.Distance(AtRate(30), AtRate(144)) < 0.4f, "Steering depends on refresh rate");
    }

    private static void BackContact()
    {
        var partner = new FlightPartner();
        partner.Reset();
        Vector3 front = partner.Position + 2 * partner.Forward;
        Check(!partner.CanTouchBack(front), "Front touch counted");
        Check(!partner.CanTouchBack(partner.Position + 3 * Vector3.UnitY), "Side touch counted");
        Vector3 behind = partner.Position - 3 * partner.Forward;
        Check(partner.CanTouchBack(behind), "Rear touch rejected");
        partner.Repel(partner.Forward * 20f, true);
        Check(!partner.CanTouchBack(behind) && partner.BackTouches == 1, "Double counted one approach");
        partner.CheckSeparation(partner.Position - 7 * partner.Forward);
        Check(!partner.CanTouchBack(behind), "Rearmed before separation");
        partner.CheckSeparation(partner.Position - (FlightPartner.RearmDistance + 1) * partner.Forward);
        var oblique = partner.Position - 4 * partner.Forward + 8 * Vector3.UnitY;
        Check(partner.CanTouchBack(oblique), "Wider trailing touch failed");

        Check(FlightSession.BodyContactNormal(-Vector3.UnitX*3, Vector3.UnitX*3, Vector3.UnitZ, out var normal)
            && normal.X < -.99f, "Fast crossing lost the impact or reversed its normal");
        Check(!FlightSession.BodyContactNormal(new Vector3(-3,2,0), new Vector3(3,2,0), Vector3.UnitZ, out _),
            "Near miss triggered bodily contact");
    }

    private static void BufferedContact()
    {
        var flight = new FlightSession();
        var target = flight.NextBuoy;
        float distance;
        do
        {
            flight.Step(SteerToward(flight, target - flight.Position), Frame);
            distance = Vector3.Distance(flight.Position, target);
        } while (distance > FlightSession.TouchReach + 2f && flight.Position.Z < target.Z);
        Check(distance > FlightSession.TouchReach, "Approach did not start outside touch range");
        flight.Step(new FlightInput { Touch = true },Frame);
        Check(flight.Score == 0, "Early input scored from outside reach");
        Advance(flight,default,9);
        Check(flight.Score == 1 && flight.PointKind == PracticePoint.Buoy &&
            flight.PointAge < .18f, "Slightly early press failed");
        Advance(flight,default,100);
        Check(flight.PointKind == PracticePoint.None, "Stale point effect");
    }

    private static void Chase()
    {
        var session = new FlightSession();
        string buoyReport = session.GetCallout();
        session.ToggleDrill();
        Vector3 start = session.PartnerPosition;
        Check(session.ChaseDrill && session.TrainingTarget == start && session.GetCallout() != buoyReport,
            "Second still reports buoy");
        for (int i = 0; i < 1800 && session.BackTouches == 0; i++)
        {
            // Approach a trailing point, then request contact when the second calls it.
            Vector3 delta = session.PartnerPosition - session.PartnerForward * 3 - session.Position;
            var input = SteerToward(session, delta);
            input.Touch = session.GetCallout() == "Reach the back";
            session.Step(input, Frame);
        }
        Check(session.PartnerPosition != start && session.LastBackTouched && session.BackTouches == 1,
            "Could not catch moving flyer through the pilot controls");
        Check(session.Score == 0 && !session.LastTouchScored, "Back touch incorrectly counted as buoy");
        var field = session.PointPosition;
        Check(session.PointKind == PracticePoint.Back && Vector3.Distance(field, session.PartnerPosition) < 1f,
            "Back field not at the receiver");
        Vector3 fieldNormal = session.PointNormal, fieldUp = session.PointUp;
        Check(Vector3.Dot(fieldNormal, Vector3.Normalize(session.Position - session.PartnerPosition)) > .97f &&
            Math.Abs(fieldNormal.Length() - 1f) < .001f && Math.Abs(fieldUp.Length() - 1f) < .001f &&
            Math.Abs(Vector3.Dot(fieldNormal, fieldUp)) < .001f, "Back field has no valid contact plane");
        Advance(session, new FlightInput { FreeLook = true, YawDelta = 6 }, 12);
        Check(session.PointPosition != field && session.PointAge > 0f,
            "Point field did not move with the struck flyer");
        Check(fieldNormal == session.PointNormal && fieldUp == session.PointUp,
            "Orbiting the camera rotated the back field");
        session.ToggleDrill();
        Check(session.TrainingTarget == session.NextBuoy && session.PointKind == PracticePoint.None,
            "Returning to buoys did not clear the target/effect");
        session.ToggleDrill();
        Check(session.BackTouches == 1, "Toggle erased chase score");
        session.Reset();
        Check(session.ChaseDrill && session.BackTouches == 0 && session.PartnerPosition == start,
            "Restart lost drill or retained prior orbit");
    }

    private static void Collision()
    {
        var f = new FlightSession();
        f.ToggleDrill();
        for (int i=0; i<1800 && !f.LastRepelled; i++)
        {
            var input = SteerToward(f, f.PartnerPosition - f.Position);
            f.Step(input, Frame);
        }
        Check(f.LastRepelled && f.Repelling, "Passive collision passed through moving flyer");
        Check(f.BackTouches == 0 && f.PointKind == PracticePoint.None, "Body collision awarded a point");
        Check(f.CruiseSpeed == 0 && f.PartnerCruiseSpeed == 0, "Old powered cruise survived contact");
        Vector3 playerAtHit = f.Position, partnerAtHit = f.PartnerPosition;
        Vector3 normal = Vector3.Normalize(playerAtHit - partnerAtHit);
        Check(Vector3.Dot(f.Velocity, normal) > 15 && Vector3.Dot(f.PartnerVelocity, normal) < -15,
            "Bilateral impulse not directed outwards");
        for (int i=0; i<25; i++)
        {
            f.Step(new FlightInput { Throttle = 1, Touch = true }, Frame);
            Check(!f.LastRepelled && f.BackTouches == 0, "Contact retriggered during separation");
        }
        float playerTravel = Vector3.Dot(f.Position - playerAtHit, normal);
        float partnerTravel = Vector3.Dot(partnerAtHit - f.PartnerPosition, normal);
        f.GetView(true, 4f, false, out var reboundCamera, out _);
        f.GetView(true, 4f, true, out var orbitCamera, out _);
        f.GetView(false, 4f, false, out var firstPersonCamera, out _);
        Check(Vector3.Distance(reboundCamera, orbitCamera) > 2f && firstPersonCamera == f.Position,
            "Impact framing should open the chase view and respect free look and first person");
        Check(f.PartnerTrail.Count > 4 && Vector3.Distance(f.PartnerTrail[f.PartnerTrail.Count-1], f.PartnerHeel) < 1f,
            "Partner's sampled trail detached from the rebounding skate");
        Check(playerTravel > 5 && partnerTravel > 5 && Math.Abs(playerTravel-partnerTravel)<.1f,
            "Impulse did not move both bodies apart");
        while (f.Repelling) f.Step(default,Frame);
        Advance(f,default,30);
        Check(f.Speed<.01f && f.CruiseSpeed == 0, "Player automatically restored stored cruise");
        Check(f.PartnerCruiseSpeed > 2.8f && f.PartnerCruiseSpeed < 3.3f,
            "Partner did not accelerate back to its route from rest");
        Advance(f,new FlightInput { Throttle=1 },30);
        Check(f.CruiseSpeed > 3.9f && f.CruiseSpeed < 4.1f, "W did not rebuild speed from rest");
        Check(f.PartnerCruiseSpeed < FlightPartner.RouteSpeed, "Partner snapped back to cruise");
        Console.WriteLine($"  contact: {playerTravel:F2}m / {partnerTravel:F2}m of opposite travel in 0.42s");
    }

    private static void HoverCollision()
    {
        var f = new FlightSession();
        // Park on the partner's future path while the buoy drill is active.
        var waitHere = new Vector3(52, 32, 30);
        for (int i = 0; i < 1800; i++)
        {
            var delta = waitHere - f.Position;
            if (delta.Length() < .15f && f.Speed < .35f) break;
            var input = SteerToward(f, delta);
            float targetSpeed = Math.Min(16, delta.Length() * 1.5f);
            input.Throttle = Math.Clamp((targetSpeed - f.CruiseSpeed) * 4, -1, 1);
            f.Step(input, Frame);
        }
        Advance(f, new FlightInput { Brake = true }, 60);
        Check(Vector3.Distance(f.Position, waitHere) < .5f && f.Speed < .01f, "Failed to park on circuit");
        f.ToggleDrill();
        for (int i = 0; i < 750 && !f.LastRepelled; i++)
            f.Step(new FlightInput { Touch = true }, Frame);
        Check(f.LastRepelled && f.Repelling && f.BackTouches == 0 && f.PointKind == PracticePoint.None,
            "Frontal hit was skipped or counted as a back point");
        Check(Vector3.Dot(f.PartnerForward, f.Velocity) > 15f &&
            Vector3.Dot(f.PartnerForward, f.PartnerVelocity) < -15f, "Head-on hit did not reverse partner motion");
    }

    private static void TrainingSpeed()
    {
        var session = new FlightSession();
        Advance(session, new FlightInput { Throttle = 1 }, 60);
        Check(session.Speed > 7 && session.Speed < 8.1f, "W accelerates too fast or too slowly");
        Advance(session, new FlightInput { Throttle = 1 }, 180);
        Check(Math.Abs(session.Speed - 24f) < 0.01f, "Unexpected training speed cap");
        Advance(session, default, 90);
        Check(Math.Abs(session.Speed - 24f) < 0.01f, "Releasing W did not cruise");
        Advance(session, new FlightInput { Throttle = -1 }, 30);
        Check(session.Speed > 15.9f && session.Speed < 17f, "S deceleration has unexpected rate");
        Advance(session, new FlightInput { Brake = true }, 15);
        Check(session.Speed < 7.5f && session.Speed > 4, "Shift did not brake at the stronger rate");
        Advance(session, new FlightInput { Brake = true }, 40);
        Check(session.Speed < 0.01f, "Shift did not settle at hover");
    }

    private static void Trail()
    {
        var session = new FlightSession();
        Vector3 start = session.Position;
        Advance(session, new FlightInput { Throttle = 1 }, 120);
        Vector3 beforeTurn = session.Position;
        session.Step(new FlightInput { YawDelta = 90 }, Frame);
        Advance(session, default, 59);
        Check(session.Trail.Count == 91 && session.Trail[0] == start, "Trail cadence or start is wrong");
        Check(Vector3.Distance(session.Trail[60], beforeTurn) < 0.001f, "Trail missed actual turn location");
        Check(session.Trail[90].X > beforeTurn.X + 10, "Trail missed second leg");
        Advance(session, default, 360);
        Check(session.Trail.Count == 241, "Trail duration exceeded eight seconds");
        Check(session.Trail[0].Z > start.Z + 1 && session.Trail[1].Z > session.Trail[0].Z,
            "Expired sample retained or trail order reversed");
        Advance(session, new FlightInput { Brake = true }, 650);
        Check(session.Trail.Count == 1 && Vector3.Distance(session.Trail[0], session.Position) < 0.001f,
            "Hover retained stale motion or accumulated stationary samples");
        session.Reset();
        Check(session.Trail.Count == 1 && session.Trail[0] == session.Position, "Restart left stale trail");
    }

    private static void HeelTrail()
    {
        // A streamline holds the skates aft. Breathing alone must not swing the heel.
        for (int pilot = 0; pilot < Pilots.Count; pilot++)
        {
            var cruise = new Vector4(1, 0, 0, 0);
            Vector3 HeelAt(float phase) => PracticeFlyer.ActiveHeel(pilot, cruise, new Vector4(0, 0, phase, 0));
            float quarterCycle = (float)(Math.PI * .5 - pilot * 1.3) / .20f;
            float travel = Vector3.Distance(HeelAt(quarterCycle), HeelAt(quarterCycle + (float)Math.PI / .20f));
            Check(travel < .012f, "A steady glide should hold the emitting heel within 12 mm");
        }
        var flight = new FlightSession();
        flight.SelectPilot(0);
        Advance(flight, new FlightInput { Throttle = 1 }, 120);
        int sample = flight.HeelTrail.Count - 1;
        var historicHeel = flight.HeelTrail[sample];
        var offset = historicHeel - flight.Trail[sample];
        Check(Vector3.Distance(historicHeel, flight.ActiveHeel) < .01f && offset.Z < -.65f &&
            Math.Abs(offset.X) > .06f, $"Contrail was emitted at the torso: {offset}, heel sampling error {Vector3.Distance(historicHeel, flight.ActiveHeel):F4}");
        Advance(flight, new FlightInput { YawDelta = 3, Roll = .6f }, 30);
        Check(flight.HeelTrail[sample] == historicHeel && flight.HeelTrail.Count == flight.Trail.Count,
            "Bank rotated previously emitted points");
        Check(Vector3.Distance(flight.HeelTrail[flight.HeelTrail.Count-1], flight.ActiveHeel) < .02f &&
            Vector3.Distance(offset, flight.ActiveHeel-flight.Position) > .3f,
            "Emitter did not follow the new pose");
        flight.Reset();
        Advance(flight, new FlightInput { YawDelta = 4 }, 100);
        Check(flight.HeelTrail.Count == 1 && flight.HeelTrailTip == flight.HeelTrail[0],
            "A stationary turn emitted a false contrail");
    }

    private static void Camera()
    {
        var session = new FlightSession();
        Vector3 start = session.Position;
        Check(session.GetCameraPosition(false) == start, "First-person camera detached");
        session.GetView(true, 4, false, out var chase, out _);
        session.GetView(true, 4, false, out var shoulder, out _, .3f);
        Check(Vector3.Dot(shoulder - chase, session.Right) > 1f, "Skates overlap in the fast chase view");
        session.GetView(true, 4, true, out var free, out _, .3f);
        session.GetView(false, 4, false, out var cockpit, out _, .3f);
        Check(free == chase && cockpit == start, "Over-shoulder framing leaked into free look or first person");
        float close = FlightSession.ZoomFollowCamera(FlightSession.DefaultFollowDistance, 50);
        float wide = FlightSession.ZoomFollowCamera(close, -60);
        Check(close >= 1.8f && wide <= 9f && wide > close * 3, "Follow-camera zoom limits failed");
        Check(session.GetCameraPosition(true, close).Z > session.GetCameraPosition(true, wide).Z,
            "Zoom did not bring the camera closer");
        Check(Vector3.Distance(session.GetCameraPosition(true), start + new Vector3(0, 2.4f, -8)) < 0.01f,
            "Third-person camera is not behind and above pilot");
        session.Step(new FlightInput { FreeLook = true, YawDelta = 90 }, Frame);
        Vector3 camera = session.GetCameraPosition(true);
        Check(camera.X < start.X - 7.9f && session.Position == start, "Free look did not orbit pilot");
        Advance(session, new FlightInput { Lift = -1 }, 60);
        session.Step(new FlightInput { PitchDelta = 90 }, Frame);
        camera = session.GetCameraPosition(true);
        Check(camera.Y >= Coast.GroundHeight(camera.X, camera.Z) + 0.49f, "Camera went underground");
    }

    private static FlightSession AtCruise()
    {
        var session = new FlightSession();
        Advance(session, new FlightInput { Lift = 1 }, 1700);
        Advance(session, new FlightInput { Throttle = 1 }, 240);
        return session;
    }

    private static void Gravity()
    {
        var dive = AtCruise();
        var climb = AtCruise();
        var level = AtCruise();
        const float pitch = 45f;
        dive.Step(new FlightInput { PitchDelta = -pitch }, Frame);
        climb.Step(new FlightInput { PitchDelta = pitch }, Frame);
        float earlyGain = dive.Speed;
        var fullThrottle = new FlightInput { Throttle = 1 };
        Advance(dive, fullThrottle, 119);
        Advance(climb, fullThrottle, 119);
        Advance(level, fullThrottle, 120);
        Check(dive.Speed > level.Speed + 5 && climb.Speed < level.Speed - 5,
            "Equal throttle produced no meaningful slope effect");
        Check(earlyGain < dive.Speed - 2 && dive.Position.Y < level.Position.Y && climb.Position.Y > level.Position.Y,
            "Gravity failed to develop over actual vertical travel");
        Console.WriteLine($"  2s at cruise throttle: dive {dive.Speed:F2}, level {level.Speed:F2}, climb {climb.Speed:F2} m/s");
        dive.Step(new FlightInput { PitchDelta = pitch }, Frame);
        climb.Step(new FlightInput { PitchDelta = -pitch }, Frame);
        Advance(dive, default, 300);
        Advance(climb, default, 300);
        Check(Math.Abs(dive.Speed - FlightSession.MaxSpeed) < 0.1f
            && Math.Abs(climb.Speed - FlightSession.MaxSpeed) < 0.1f, "Level flight failed to recover cruise");
    }

    private static void GravityLimits()
    {
        var hover = new FlightSession();
        Vector3 spawn = hover.Position;
        hover.Step(new FlightInput { PitchDelta = -85 }, Frame);
        Advance(hover, default, 360);
        Check(hover.Speed == 0 && hover.Position == spawn, "Looking down started a dive from hover");
        Advance(hover, new FlightInput { Lift = 1 }, 1200);
        float climb = hover.Speed;
        Advance(hover, new FlightInput { Lift = -1 }, 120);
        Check(hover.Speed > climb + 5f, "Vertical flight without forward throttle ignored gravity");
        Advance(hover, new FlightInput { Brake = true }, 100);
        Check(hover.Speed < 0.01f, "Brake did not arrest descent");

        var dive = AtCruise();
        dive.Step(new FlightInput { PitchDelta = -90 }, Frame);
        Advance(dive, default, 150);
        Check(Math.Abs(dive.Speed - FlightSession.MaxDiveSpeed) < 0.1f, "Steep dive cap incorrect");
        Advance(dive, default, 850);
        Check(dive.Speed < 0.01f, "Downward speed accumulated on the floor");
        dive.Step(new FlightInput { PitchDelta = 90 }, Frame);
        Advance(dive, default, 25);
        Check(dive.Speed <= FlightSession.MaxSpeed + 0.01f, "Floor contact banked an unearned dive boost");

        var ceiling = AtCruise();
        ceiling.Step(new FlightInput { PitchDelta = 90 }, Frame);
        Advance(ceiling, default, 1200);
        Check(ceiling.Position.Y == 320 && ceiling.Speed < 0.01f, "Outward speed accumulated at the ceiling");
        ceiling.Step(new FlightInput { PitchDelta = -90 }, Frame);
        Advance(ceiling, default, 30);
        Check(Math.Abs(ceiling.Speed - FlightSession.MaxSpeed) < 0.05f, "Ceiling stored a climb penalty");
    }

    private static void GravityFrameRates()
    {
        FlightSession Simulate(int fps)
        {
            var flight = AtCruise();
            float dt = 1f / fps;
            for (int i = 0; i < fps; i++)
                flight.Step(new FlightInput { PitchDelta = -50f / fps }, dt);
            for (int i = 0; i < fps; i++) flight.Step(default, dt);
            return flight;
        }
        var low = Simulate(30);
        var high = Simulate(144);
        Check(Math.Abs(low.Speed - high.Speed) < 0.05f && Vector3.Distance(low.Position, high.Position) < 0.4f,
            "Dive trajectory or acceleration depends on refresh rate");
    }

    private static void Advance(FlightSession session, FlightInput input, int frames)
    {
        for (int i = 0; i < frames; i++) session.Step(input, Frame);
    }

    private static void PilotArticulation()
    {
        var flight = new FlightSession();
        Advance(flight, new FlightInput { Throttle = 1, Lift = 1 }, 150);
        Check(flight.Pose.Speed > .6f && flight.Pose.Climb > .35f, "Pose ignores speed or ascent");
        Advance(flight, new FlightInput { YawDelta = 2f }, 30);
        Check(flight.Pose.Bank > .8f && flight.Pose.HairSide < -.5f, "Rapid turn has no counterflow");
        flight.Step(new FlightInput { YawDelta = -2 }, Frame);
        Check(flight.Pose.HairSide < -.5f, "Hair snapped on reversal");
        Advance(flight, new FlightInput { Brake = true, Touch = true }, 8);
        Check(flight.Pose.Reach > .7f && flight.Pose.Brake > .5f, "No reach or braking posture");
        flight.Reset();
        Check(flight.Pose.Body == Vector4.Zero && flight.Pose.Flow == Vector4.Zero, "Pose leaked across reset");
        Advance(flight, new FlightInput { FreeLook = true, YawDelta = 2 }, 15);
        Check(flight.Pose.Bank == 0, "Camera free look deforms pilot");
    }

    private static void PilotMotionDynamics()
    {
        var f = new FlightSession();
        Advance(f, new FlightInput { Throttle = 1 }, 35);
        Check(f.Pose.Dynamics.X > .35f, "Acceleration does not load the pose");
        Advance(f, new FlightInput { YawDelta = 2 }, 45);
        Advance(f, new FlightInput { YawDelta = -2 }, 9);
        Check(f.Pose.Bank < 0 && f.Pose.Dynamics.Y > 0, "Hips flipped at the same instant as the upper body");
        f.Step(new FlightInput { Dash = true }, Frame);
        Advance(f, default, 13);
        Check(f.Pose.Dynamics.Z > .90f, "Missing dash tuck");
        Advance(f, new FlightInput { Brake = true }, 6);
        Check(!f.Dashing && f.Pose.Dynamics.Z > .15f && f.Pose.Dynamics.Z < .8f && f.Pose.Dynamics.X < 0,
            "Braking should unload the dash posture over time");
        f.Reset();
        Check(f.Pose.Dynamics == Vector4.Zero, "Body load carried over on reset");

        f.StartMatch();
        bool leaned = false, braced = false, settled = false;
        for (int frame = 0; frame < 3600 && !(leaned && settled); frame++)
        {
            f.Step(default, Frame);
            leaned |= Math.Abs(f.PartnerBody.Y) > .23f;
            braced |= f.PartnerRepelling && f.PartnerDynamics.W > .55f;
            settled |= braced && !f.PartnerRepelling && f.PartnerDynamics.W < .1f;
        }
        Check(leaned && settled, "Match opponent must lean through a turn and recover from actual contact");
    }

    private static void FlightThrust()
    {
        for (int index = 0; index < Pilots.Count; index++)
        {
            var f = new FlightSession();
            f.SelectPilot(index);
            float peakThrust = 0;
            for (int i = 0; i < 300; i++)
            {
                f.Step(new FlightInput { Throttle = 1 }, Frame);
                peakThrust = Math.Max(peakThrust, f.Pose.Propulsion.Y);
                Check(f.Pose.Propulsion.X == 0, "Straight acceleration should not alternate legs");
            }
            Check(peakThrust > .65f, "Forward acceleration did not register thrust");
            Advance(f, default, 90);
            Check(Math.Abs(f.Pose.Speed - 1f) < .015f && f.Pose.Propulsion.Y < .01f &&
                f.Pose.Propulsion.X == 0, "Steady cruise needs a balanced stance");
            Advance(f, new FlightInput { YawDelta = 2 }, 45);
            Check(f.Pose.Propulsion.X > .5f, "No lateral load in a fast bank");
            f.Reset();
            Advance(f, new FlightInput { Lift = 1f }, 40);
            Check(f.Pose.Propulsion.Y == 0, "Pure lift should not register forward thrust");
        }
    }

    private static void PilotMeshes()
    {
        var silhouettes = new System.Collections.Generic.HashSet<int>();
        for (int pilot = 0; pilot < 4; pilot++)
        {
            var vertices = PracticeFlyer.Build(pilot, out var paint, out var normals);
            Check(paint.Length == vertices.Length && normals.Length == vertices.Length, "Pilot material channels do not fit mesh");
            bool painted = false, hasFringeShadow = false;
            for (int i = 0; i < vertices.Length; i++)
            {
                var uv = paint[i];
                Check(uv.X >= 0 && uv.X <= 1 && uv.Y >= 0 && uv.Y <= 1, "Invalid hair coordinates");
                Check(Math.Abs(normals[i].LengthSquared() - 1) < .002f, "Invalid shading normal");
                if (vertices[i].SurfaceTag == 100 + pilot)
                {
                    Check(uv.X == 0, "Face vertices must stay outside the hair paint atlas");
                    hasFringeShadow |= uv.Y > .5f;
                }
                painted |= uv.X > 0;
            }
            Check(painted, "Pilot hair is missing its strand texture coordinates");
            Check(hasFringeShadow, "Pilot fringe is missing its baked contact shadow");
            Check(vertices.Length % 3 == 0, "Incomplete pilot triangle");
            var positions = new HashCode();
            Vector3 min = new Vector3(float.MaxValue), max = new Vector3(float.MinValue);
            Vector3 faceMin = min, faceMax = max;
            float noseDepth = float.NegativeInfinity, noseSide = float.NegativeInfinity;
            bool root = false, tip = false, intermediate = false;
            float heelLightDistance = float.MaxValue;
            foreach (var v in vertices)
            {
                Check(float.IsFinite(v.Position.LengthSquared()), "Invalid mesh coordinate");
                positions.Add(v.Position);
                min = Vector3.Min(min, v.Position);
                max = Vector3.Max(max, v.Position);
                // The emitter is on the outer light rail of Asuka's trailing left skate.
                if (pilot == 0 && v.SurfaceTag == 21 && v.G > v.R * 1.07f && v.B > v.R * 1.07f)
                    heelLightDistance = Math.Min(heelLightDistance,
                        Vector3.Distance(v.Position, new Vector3(-.188f, -.082f, -1.020f)));
                if (v.SurfaceTag == 100 + pilot)
                {
                    faceMin = Vector3.Min(faceMin, v.Position);
                    faceMax = Vector3.Max(faceMax, v.Position);
                    if (Math.Abs(v.Position.Y - .390f) < .007f)
                    {
                        float x = Math.Abs(v.Position.X);
                        if (x < .009f) noseDepth = Math.Max(noseDepth, v.Position.Z);
                        if (x > .036f && x < .055f) noseSide = Math.Max(noseSide, v.Position.Z);
                    }
                }
                else if ((v.SurfaceTag >= 160 && v.SurfaceTag <= 220) || (v.SurfaceTag >= 70 && v.SurfaceTag <= 90))
                {
                    root |= v.SurfaceTag == 160 || v.SurfaceTag == 70;
                    tip |= v.SurfaceTag == 220 || v.SurfaceTag == 90;
                    intermediate |= (v.SurfaceTag > 160 && v.SurfaceTag < 220) || (v.SurfaceTag > 70 && v.SurfaceTag < 90);
                }
                else
                    Check(v.SurfaceTag == 255 || v.SurfaceTag == 10 || v.SurfaceTag == 11 ||
                        v.SurfaceTag == 20 || v.SurfaceTag == 21 || v.SurfaceTag == 30 || v.SurfaceTag == 31,
                        "Unknown pilot rig tag");
            }
            Check(max.Z - min.Z > 1.5f && max.Z - min.Z < 2.1f && max.X - min.X < 1.4f,
                "Pilot is out of scale");
            Check(faceMin.X < -.12f && faceMax.X > .12f && faceMin.Y < .31f && faceMax.Y > .56f
                && faceMax.Z > .57f && faceMin.Z > .31f, "Portrait face no longer aligns with landmarks");
            Check(float.IsFinite(noseSide) && noseDepth - noseSide > .02f, "The nasal profile flattened into the cheek");
            foreach (var v in vertices)
                if (v.SurfaceTag == 100 + pilot && v.Position.Y < faceMin.Y + .001f)
                    Check(v.Position.Z > .50f, "The chin cap reaches back through the neck");
            Check(root && tip && intermediate, "Wind surface is missing root-to-tip weights");
            if (pilot == 0) Check(heelLightDistance < .012f, "Asuka's skate light has separated from her trail emitter");
            Check(silhouettes.Add(positions.ToHashCode()), "Pilot shape changed only by recoloring");
        }
    }

    private static void Run(string name, Action test)
    {
        test();
        Console.WriteLine("PASS " + name);
    }

    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
    }
}
