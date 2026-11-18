using System;
using System.Collections.Generic;
using System.Numerics;

namespace FC.Core
{
    public enum PracticePoint { None, Buoy, Back }

    /// <summary>Shared flight and practice simulation. Units are metres, seconds and degrees.</summary>
    public sealed partial class FlightSession
    {
        public const float MaxSpeed = 24f;
        public const float MaxDiveSpeed = 32f;
        public const float TouchReach = 12f;
        public const float BackTouchReach = 10f;
        public const float PointDuration = 1.5f;
        public const float RepelDuration = .85f;
        private const float BuoyTouchReboundDuration = .50f;
        internal const float BodyContactDistance = 1.65f;
        private const float TouchBuffer = .18f;
        private const float GravityAcceleration = 9.81f;
        private const float GravityRecovery = 1f;
        private const float Deceleration = 16f;
        private const float BrakeDeceleration = 45f;
        private const float ManeuverSpeed = 10f;
        private const float DegreesToRadians = (float)(Math.PI / 180);
        private const float TurnResponse = 20f;
        private const float RollRate = 150f;
        private const float GroundClearance = 2f;
        private const float Ceiling = 320f;
        private const float Boundary = 700f;
        private const float MaxSubstep = 1f / 120f;
        private const int TrailSamplesPerSecond = 30;
        private const double TrailInterval = 1.0 / TrailSamplesPerSecond;
        private const int TrailCapacity = 8 * TrailSamplesPerSecond + 1;

        public static IReadOnlyList<Vector3> Buoys { get; } = Array.AsReadOnly(new[]
        {
            new Vector3(-150, 55, 0), new Vector3(-150, 55, 300),
            new Vector3(150, 55, 300), new Vector3(150, 55, 0)
        });

        private Quaternion attitude;
        private float cruiseSpeed;
        private float gravitySpeed;
        private float lookYaw;
        private float lookPitch;
        private float touchTime;
        private Vector3 repelImpulse;
        private Vector3 partnerImpulse;
        private float partnerRepelAge;
        private float playerReboundDuration = RepelDuration;
        private float partnerReboundDuration = RepelDuration;
        private bool playerHitBuoy;
        private Vector3 reboundBuoy;
        private bool includeMatchInCycle;
        private double matchSecondsLeft;
        private readonly MatchOpponent opponent = new MatchOpponent();
        private readonly MatchOpponent spectatorPilot = new MatchOpponent();
        private bool bodiesSeparated;
        private Vector3 touchedBuoy;
        private readonly FlightPartner partner = new FlightPartner { Pilot = Pilots.Get(1) };
        private readonly PartnerWake partnerWake = new PartnerWake();
        private readonly List<Vector3> trailPoints = new List<Vector3>(TrailCapacity);
        private readonly List<Vector3> heelPoints = new List<Vector3>(TrailCapacity);
        private readonly List<long> trailLastSeen = new List<long>(TrailCapacity);
        private double trailTime;
        private long trailTick;
        private int pilotIndex;
        private FlightDash dash;

        public FlightPose Pose { get; } = new FlightPose();
        public Vector3 Position { get; private set; }
        public Vector3 Velocity { get; private set; }
        public Vector3 Forward => Vector3.Transform(Vector3.UnitZ, attitude);
        public Vector3 Right => Vector3.Transform(Vector3.UnitX, attitude);
        public Vector3 Up => Vector3.Transform(Vector3.UnitY, attitude);
        public Vector3 ViewForward => Vector3.Transform(Vector3.UnitZ, ViewAttitude);
        public Vector3 ViewUp => Vector3.Transform(Vector3.UnitY, ViewAttitude);
        public float Speed => Velocity.Length();
        public float RollDegrees => (float)Math.Atan2(-Right.Y, Up.Y) / DegreesToRadians;
        public int Score { get; private set; }
        public int Laps => Score / Buoys.Count;
        public int NextBuoyIndex => Score % Buoys.Count;
        public Vector3 NextBuoy => Buoys[NextBuoyIndex];
        public float DistanceToBuoy => Vector3.Distance(Position, NextBuoy);
        public bool LastTouchScored { get; private set; }
        public bool MatchActive { get; private set; }
        public bool Spectating { get; private set; }
        public bool Dashing => dash.Active;
        public float DashCooldown => dash.Cooldown;
        public bool SpectatorBursting => Spectating && Dashing;
        public bool PartnerBursting => partner.Burst.Active;
        internal bool LastDash => dash.StartedThisStep;
        internal bool LastPartnerDash => partner.Burst.StartedThisStep;
        internal float DashEnvelope => dash.AirEnvelope;
        internal float PartnerDashEnvelope => partner.Burst.AirEnvelope;
        public bool MatchOver => MatchActive && matchSecondsLeft <= 0;
        public float MatchSecondsLeft => (float)matchSecondsLeft;
        public int PlayerPoints { get; private set; }
        public int OpponentPoints { get; private set; }
        public int PlayerBuoyPoints { get; private set; }
        public int OpponentBuoyPoints { get; private set; }
        public bool OpponentScored { get; private set; }
        public bool HasOpponent => MatchActive || ChaseDrill;
        public bool OpponentHuntingBack => MatchActive && (PartnerClinching ? ClinchAiReaching :
            Maneuver == SpectatorManeuver.Race ? opponent.HuntingBack : ManeuverSeeksBack(true));
        public bool PartnerRepelling => partnerRepelAge < partnerReboundDuration;
        public bool ChaseDrill { get; private set; }
        public Vector3 PartnerPosition => partner.Position;
        public Vector3 PartnerForward => partner.Forward;
        public Vector3 PartnerVelocity => partner.Velocity;
        public float CruiseSpeed => cruiseSpeed;
        public float PartnerCruiseSpeed => partner.CruiseSpeed;
        public bool LastRepelled { get; private set; }
        public float RepelAge { get; private set; }
        public bool Repelling => RepelAge < playerReboundDuration;
        public int BackTouches => partner.BackTouches;
        public string RecoveryCue() => Repelling
            ? $"Rebound   /   {Vector3.Distance(Position, playerHitBuoy ? reboundBuoy : PartnerPosition):0} m apart"
            : CruiseSpeed < .5f ? "W   Accelerate from hover" : $"Cruise   {CruiseSpeed * 3.6f:0} km/h";
        public bool LastBackTouched { get; private set; }
        public PracticePoint PointKind { get; private set; }
        // One-step event for both scoring sides. PointKind persists for the visual effect.
        public PracticePoint LastPointAwarded { get; private set; }
        public float PointAge { get; private set; }
        // Freeze the plane of a back touch at impact, so orbiting the camera reveals its perspective.
        public Vector3 PointNormal { get; private set; } = Vector3.UnitZ;
        public Vector3 PointUp { get; private set; } = Vector3.UnitY;
        public Vector3 PointPosition => PointKind == PracticePoint.Back
            ? (OpponentScored ? Position + Up * .24f - Forward * .16f
                              : PartnerPosition + Vector3.UnitY * .24f - PartnerForward * .16f)
            : touchedBuoy;
        public bool BuoyTouchReady => !ChaseDrill && !MatchOver && !Repelling && Vector3.DistanceSquared(Position, NextBuoy) <= TouchReach * TouchReach;
        public bool BackTouchReady => HasOpponent && !MatchOver && !Repelling && !PartnerRepelling && partner.CanTouchBack(Position);
        public bool TouchReady => BuoyTouchReady || BackTouchReady;
        public Vector3 TrainingTarget => ChaseDrill ? PartnerPosition : NextBuoy;
        public float DistanceToTarget => Vector3.Distance(Position, TrainingTarget);
        public IReadOnlyList<Vector3> Trail { get; }
        public IReadOnlyList<Vector3> HeelTrail { get; }
        public IReadOnlyList<Vector3> PartnerTrail => partnerWake.Samples;
        private readonly FlightPose partnerPose = new FlightPose();
        public Vector4 PartnerBody => partnerPose.Body;
        public Vector4 PartnerFlow => partnerPose.Flow;
        public Vector4 PartnerDynamics => partnerPose.Dynamics;
        public Vector4 PartnerPropulsion => partnerPose.Propulsion;
        public Vector4 PartnerTurn => partnerPose.Turn;
        public Vector3 PartnerHeel
        {
            get
            {
                var heel = PracticeFlyer.ActiveHeel((pilotIndex + 1) % Pilots.Count, PartnerBody, PartnerFlow,
                    PartnerPropulsion, PartnerDynamics, PartnerTurn);
                heel = InvertHeel(heel, PartnerClinchRoll);
                var right = Vector3.Normalize(Vector3.Cross(Vector3.UnitY, PartnerForward));
                return PartnerPosition + right * heel.X + Vector3.Cross(PartnerForward, right) * heel.Y + PartnerForward * heel.Z;
            }
        }
        public Vector3 ActiveHeel => Position + Vector3.Transform(
            InvertHeel(PracticeFlyer.ActiveHeel(pilotIndex, Pose.Body, Pose.Flow, Pose.Propulsion, Pose.Dynamics, Pose.Turn), ClinchRoll), attitude);

        // A stationary pivot alone does not emit a strip between the old and new leg poses.
        public Vector3 HeelTrailTip => Speed > .025f ? ActiveHeel : heelPoints[heelPoints.Count - 1];

        public void SelectPilot(int index)
        {
            if ((uint)index >= (uint)Pilots.Count) throw new ArgumentOutOfRangeException(nameof(index));
            bool changed = pilotIndex != index;
            pilotIndex = index;
            partner.Pilot = Pilots.Get((index + 1) % Pilots.Count);
            if (changed)
            {
                ResetClinch();
                partnerWake.Reset(PartnerHeel, Spectating);
            }
            if (heelPoints.Count == 1) heelPoints[0] = ActiveHeel;
        }

        private Quaternion ViewAttitude => attitude * Quaternion.CreateFromYawPitchRoll(
            lookYaw * DegreesToRadians, -lookPitch * DegreesToRadians, 0f);

        public FlightSession()
        {
            Trail = trailPoints.AsReadOnly();
            HeelTrail = heelPoints.AsReadOnly();
            Reset();
        }

        public void Reset()
        {
            dash = default;
            Position = MatchActive ? Buoys[0] + new Vector3(-7, 0, -66) : new Vector3(0, 6, -100);
            Velocity = Vector3.Zero;
            attitude = Quaternion.Identity;
            cruiseSpeed = gravitySpeed = lookYaw = lookPitch = 0f;
            Score = PlayerPoints = OpponentPoints = 0;
            PlayerBuoyPoints = OpponentBuoyPoints = 0;
            matchSecondsLeft = 600;
            opponent.Reset();
            spectatorPilot.Reset();
            ResetManeuver();
            LastTouchScored = false;
            LastBackTouched = false;
            ClearContact();
            if (MatchActive) partner.ResetMatch(Buoys[0] + new Vector3(7, 0, -66), Vector3.UnitZ);
            else partner.Reset();
            Pose.Reset();
            partnerPose.Reset(PartnerVelocity.Length(), 1.7f);
            partnerWake.Reset(PartnerHeel, Spectating);
            trailTime = 0;
            trailTick = 0;
            trailPoints.Clear();
            trailPoints.Add(Position);
            heelPoints.Clear();
            heelPoints.Add(ActiveHeel);
            trailLastSeen.Clear();
            trailLastSeen.Add(trailTick);
        }

        public const float DefaultFollowDistance = 3.8f;

        public static float ZoomFollowCamera(float distance, float wheelSteps) =>
            Clamp(distance * (float)Math.Pow(.84, wheelSteps), 1.8f, 9f);

        public Vector3 GetCameraPosition(bool thirdPerson) => GetCameraPosition(thirdPerson, 8f);

        public void GetView(bool thirdPerson, float distance, bool freeLook, out Vector3 eye, out Vector3 target)
            => GetView(thirdPerson, distance, freeLook, out eye, out target, 0f);

        public void GetView(bool thirdPerson, float distance, bool freeLook, out Vector3 eye, out Vector3 target,
            float shoulderFraction)
        {
            float weight = 0f;
            float recoilScale = playerReboundDuration / RepelDuration;
            float cameraAge = RepelAge / recoilScale;
            if (thirdPerson && (HasOpponent || playerHitBuoy) && !freeLook && cameraAge < 1.7f)
            {
                float inOut = Math.Min(cameraAge / .22f, (1.7f - cameraAge) / .72f);
                float t = Clamp(inOut, 0f, 1f);
                weight = t * t * (3f - 2f * t) * recoilScale * recoilScale;
            }
            float shoulder = thirdPerson && !freeLook ? shoulderFraction * distance * (1f - weight) : 0f;
            eye = GetCameraPosition(thirdPerson, distance, weight, shoulder);
            target = Position + ViewForward * (thirdPerson ? distance * .84f : 1f);
            target += Right * shoulder * .55f;
            if (weight > 0f)
            {
                // Ease the chase view sideways so the two diverging paths don't overlap on screen.
                var towardPartner = (playerHitBuoy ? reboundBuoy : PartnerPosition) - Position;
                towardPartner *= Math.Min(.45f, distance * 1.5f / Math.Max(.01f, towardPartner.Length()));
                target = Vector3.Lerp(target, Position + towardPartner, .65f * weight);
            }
        }

        public Vector3 GetCameraPosition(bool thirdPerson, float distance, float contactView = 0f)
            => GetCameraPosition(thirdPerson, distance, contactView, 0f);

        private Vector3 GetCameraPosition(bool thirdPerson, float distance, float contactView, float shoulder)
        {
            if (!thirdPerson) return Position;
            Vector3 camera = Position + (-ViewForward + ViewUp * .30f) * distance;
            camera += Right * shoulder;
            camera += (Right * 3.4f + ViewUp * .9f - ViewForward * 2.4f) * contactView;
            // Clear terrain along the boom too, so a crest cannot hide the flyer.
            for (int i = 1; i <= 4; i++)
            {
                float t = i / 4f;
                Vector3 point = Vector3.Lerp(Position, camera, t);
                float floor = Coast.GroundHeight(point.X, point.Z) + 0.5f;
                if (point.Y < floor) camera.Y += (floor - point.Y) / t;
            }
            return camera;
        }

        public void StartMatch()
        {
            BeginMatch(false);
        }

        public void StartSpectatorMatch()
        {
            BeginMatch(true);
        }

        private void StartSpectatorBurst(bool rival)
        {
            if (rival) partner.Burst.TryStart();
            else dash.TryStart();
        }

        private void BeginMatch(bool spectating)
        {
            Spectating = spectating;
            includeMatchInCycle = true;
            ChaseDrill = false;
            MatchActive = true;
            Reset();
        }

        public void ToggleDrill()
        {
            if (MatchActive)
            {
                Spectating = false;
                MatchActive = false;
                Reset();
                return;
            }
            if (ChaseDrill && includeMatchInCycle)
            {
                StartMatch();
                return;
            }
            ChaseDrill = !ChaseDrill;
            LastTouchScored = LastBackTouched = false;
            ClearContact();
            partnerWake.Reset(PartnerHeel);
        }

        private void ClearContact()
        {
            ResetClinch();
            playerExit = rivalExit = default;
            touchTime = PointAge = 0f;
            PointKind = LastPointAwarded = PracticePoint.None;
            repelImpulse = partnerImpulse = Vector3.Zero;
            playerHitBuoy = OpponentScored = false;
            RepelAge = partnerRepelAge = float.PositiveInfinity;
            LastRepelled = false;
            bodiesSeparated = true;
        }

        public void Step(FlightInput input, float deltaSeconds)
        {
            LastClinch = LastPartnerClinch = false;
            dash.StartedThisStep = partner.Burst.StartedThisStep = false;
            playerExit.LaunchedThisStep = rivalExit.LaunchedThisStep = false;
            LastTouchScored = false;
            LastBackTouched = false;
            LastRepelled = false;
            LastPointAwarded = PracticePoint.None;
            if (MatchOver || !(deltaSeconds > 0f) || float.IsInfinity(deltaSeconds)) return;
            // Discard long gaps after window suspension. Mouse input is already a frame delta.
            float elapsed = Math.Min(deltaSeconds, 0.25f);
            if (MatchActive) elapsed = (float)Math.Min(elapsed, matchSecondsLeft);
            if (Spectating) input = default;
            bool exitPressed = input.Touch && CornerExitAvailable && !Repelling;
            if (input.Brake) dash.Cancel();
            else if (input.Dash && !Repelling) dash.TryStart();
            if (input.Touch && !Repelling) touchTime = TouchBuffer;
            int steps = (int)Math.Ceiling(elapsed / MaxSubstep);
            float dt = elapsed / steps;
            float yaw = input.FreeLook ? 0f : input.YawDelta / steps;
            float pitch = input.FreeLook ? 0f : input.PitchDelta / steps;
            if (input.FreeLook)
            {
                lookYaw = (lookYaw + input.YawDelta) % 360f;
                lookPitch = Clamp(lookPitch + input.PitchDelta, -88f, 88f);
            }
            else
            {
                lookYaw = lookPitch = 0f;
            }

            for (int i = 0; i < steps; i++)
            {
                dash.Step(dt);
                partner.Burst.Step(dt);
                if (PointKind != PracticePoint.None && (PointAge += dt) >= PointDuration)
                    PointKind = PracticePoint.None;
                bool tryTouch = touchTime > 0f;
                touchTime = Math.Max(0f, touchTime - dt);
                if (Spectating)
                {
                    UpdateManeuver(dt);
                    bool racing = Maneuver == SpectatorManeuver.Race;
                    var aim = racing ? spectatorPilot.Aim(Position, PartnerPosition, PartnerForward,
                        PartnerVelocity, NextBuoy, NextBuoyIndex, dt, 1f) : ManeuverTarget(false);
                    if (Clinching) aim = Position + PartnerForward * 20f;
                    if (racing && !Repelling && !Clinching) dash.TryOnStraight(aim - Position, Forward, cruiseSpeed, Pilots.Get(pilotIndex));
                    SteerSpectatorPilot(aim - Position, dt, out yaw, out pitch);
                    input.Throttle = 1f;
                    tryTouch = Clinching ? ClinchAiReaching : racing ? spectatorPilot.HuntingBack : ManeuverSeeksBack(false);
                    input.Touch = BuoyTouchReady || (tryTouch && BackTouchReady);
                }
                float roll = Clamp(input.Roll, -1f, 1f) * RollRate * dt;
                // Roll and free look stay available while the thrust axis is locked.
                float steerYaw = dash.Active ? 0f : yaw;
                float steerPitch = dash.Active ? 0f : pitch;
                Quaternion turn = Quaternion.CreateFromYawPitchRoll(steerYaw * DegreesToRadians,
                    -steerPitch * DegreesToRadians, -roll * DegreesToRadians);
                bool sampleDue = trailTime + dt >= TrailInterval;
                Vector3 previousHeel = sampleDue ? ActiveHeel : Vector3.Zero;
                attitude = Quaternion.Normalize(attitude * turn);
                if (!input.Brake && ((i == 0 && input.Skill) || (Spectating && Maneuver == SpectatorManeuver.Race)))
                    StartClinch(false);
                if (MatchActive && !input.Brake && Maneuver == SpectatorManeuver.Race) StartClinch(true);
                StepClinch(dt, input.Brake);
                Vector3 start = Position;
                Vector3 playerStartVelocity = Velocity;
                Vector3 rivalStart = PartnerPosition;
                Vector3 previousPartnerHeading = PartnerForward;
                bool playerFree = !Repelling;
                bool rivalFree = !PartnerRepelling;
                if (playerFree && !input.Brake && !Dashing && (exitPressed || (Spectating && Maneuver == SpectatorManeuver.Race && !spectatorPilot.HuntingBack)) &&
                    playerExit.TryLaunch(Forward, NextBuoy - Position))
                {
                    cruiseSpeed = CornerExit.SpeedFraction * Pilots.Get(pilotIndex).TopSpeed;
                    Velocity = Forward * cruiseSpeed;
                    touchTime = 0;
                    tryTouch = false;
                }
                if (rivalFree && MatchActive && !OpponentHuntingBack && !PartnerBursting &&
                    rivalExit.TryLaunch(PartnerForward, NextBuoy - PartnerPosition))
                    partner.LaunchCornerExit(CornerExit.SpeedFraction * partner.Pilot.TopSpeed);
                playerExit.Step(dt, !playerFree);
                rivalExit.Step(dt, !rivalFree);
                if (playerFree)
                {
                    RepelAge += dt;
                    if (Clinching)
                    {
                        var pilot = Pilots.Get(pilotIndex);
                        IntegrateVelocity(ClinchVelocity(Position, Velocity, PartnerPosition, PartnerForward,
                            PartnerVelocity, pilot, dt), dt);
                        cruiseSpeed = Math.Min(Speed, pilot.TopSpeed);
                        gravitySpeed = 0;
                    }
                    else Move(input, dt);
                }
                else
                {
                    IntegrateVelocity(Recoil(repelImpulse, RepelAge, playerReboundDuration, dt), dt);
                    RepelAge += dt;
                    if (!Repelling) Velocity = Vector3.Zero;
                }
                if (HasOpponent)
                {
                    if (!rivalFree)
                    {
                        partner.Drift(Recoil(partnerImpulse, partnerRepelAge, partnerReboundDuration, dt), dt);
                        partnerRepelAge += dt;
                        if (!PartnerRepelling) partner.Velocity = Vector3.Zero;
                    }
                    else if (PartnerClinching)
                        partner.FollowClinch(ClinchVelocity(PartnerPosition, PartnerVelocity, start, Forward,
                            playerStartVelocity, partner.Pilot, dt), Forward, dt);
                    else if (MatchActive)
                        partner.FlyMatch(opponent, Position, Forward, Velocity, NextBuoy, NextBuoyIndex, dt, Spectating ? -1f : 0f,
                            Maneuver == SpectatorManeuver.Race ? null : ManeuverTarget(true), allowRaceDash: Maneuver == SpectatorManeuver.Race);
                    else partner.Fly(dt);
                    partner.CheckSeparation(Position);
                }
                bool encounter = HasOpponent && ResolveEncounter(start, rivalStart, tryTouch, playerFree && rivalFree);
                if (!ChaseDrill && !encounter)
                    ResolveBuoy(start, rivalStart, playerFree, MatchActive && rivalFree, Spectating || tryTouch);
                var poseInput = input;
                if (Repelling) poseInput.Brake = true;
                if (Dashing) poseInput.Strafe = 0f;
                Pose.Step(Velocity, Right, steerYaw / dt, poseInput, dt, Dashing, Repelling, Forward,
                    Pilots.Get(pilotIndex).TopSpeed, steerPitch / dt, PoseFocus(false));
                if (HasOpponent)
                {
                    var right = Vector3.Normalize(Vector3.Cross(Vector3.UnitY, PartnerForward));
                    float partnerYaw = (float)Math.Atan2(Vector3.Dot(PartnerForward, Vector3.Cross(Vector3.UnitY, previousPartnerHeading)),
                        previousPartnerHeading.X * PartnerForward.X + previousPartnerHeading.Z * PartnerForward.Z);
                    float partnerPitch = (float)(Math.Asin(Clamp(PartnerForward.Y,-1,1)) -
                        Math.Asin(Clamp(previousPartnerHeading.Y,-1,1)));
                    var controls = new FlightInput { Throttle = 1, Brake = PartnerRepelling, Touch = OpponentScored && PointAge < dt && PointKind != PracticePoint.None };
                    partnerPose.Step(PartnerVelocity, right, partnerYaw / (dt * DegreesToRadians), controls, dt,
                        PartnerBursting, PartnerRepelling, PartnerForward, partner.Pilot.TopSpeed,
                        partnerPitch / (dt * DegreesToRadians), PoseFocus(true));
                }
                RecordTrail(start, previousHeel, dt);
                if (HasOpponent) partnerWake.Step(PartnerHeel, dt);
            }
            if (MatchActive)
            {
                matchSecondsLeft = Math.Max(0, matchSecondsLeft - elapsed);
                if (MatchOver) ResetClinch();
            }
        }

        // A weighted world direction for the eyes only. Steering and collision stay player-controlled.
        private Vector3 PoseFocus(bool rival)
        {
            Vector3 position = rival ? PartnerPosition : Position;
            Vector3 forward = rival ? PartnerForward : Forward;
            Vector3 velocity = rival ? PartnerVelocity : Velocity;
            Vector3 other = rival ? Position : PartnerPosition;
            if (Spectating && Maneuver != SpectatorManeuver.Race)
                return Sightline(ManeuverTarget(rival) - position) * .78f;
            if (ChaseDrill || (rival ? OpponentHuntingBack : (Spectating && spectatorPilot.HuntingBack) || BackTouchReady))
                return Sightline(other - position) * .80f;

            Vector3 toBuoy = NextBuoy - position;
            float distance = toBuoy.Length();
            Vector3 inbound = Sightline(toBuoy);
            // Just before a scoring touch the flyer can look through the corner at the outgoing leg.
            float closing = Vector3.Dot(velocity, inbound);
            float preview = Clamp(1f - (distance - TouchReach) / Math.Max(1f, closing * 1.1f), 0, 1)
                * Clamp(closing / 8f, 0, 1) * Clamp(Vector3.Dot(forward,inbound) * 2f, 0, 1);
            float focus = .22f;
            if (PointKind == PracticePoint.Buoy)
                focus += .78f * Clamp(1f - PointAge / 1.2f, 0, 1);
            var outgoing = Sightline(Buoys[(NextBuoyIndex + 1) % Buoys.Count] - position);
            return Vector3.Lerp(inbound * focus, outgoing, preview);
        }

        private static Vector3 Sightline(Vector3 offset)
            => offset / Math.Max(.001f, offset.Length());

        private void SteerSpectatorPilot(Vector3 aim, float dt, out float yaw, out float pitch)
        {
            float right = Vector3.Dot(aim, Right);
            float ahead = Vector3.Dot(aim, Forward);
            float up = Vector3.Dot(aim, Up);
            float maxTurn = 2.9f * Pilots.Get(pilotIndex).Agility * dt / DegreesToRadians;
            yaw = Clamp((float)Math.Atan2(right, ahead) / DegreesToRadians, -maxTurn, maxTurn);
            pitch = Clamp((float)Math.Atan2(up, Math.Sqrt(right * right + ahead * ahead)) / DegreesToRadians,
                -maxTurn, maxTurn);
        }

        // Sweep both centres in relative space and use the entry side, even if they cross in this step.
        internal static bool BodyContactNormal(Vector3 before, Vector3 after, Vector3 fallback, out Vector3 normal)
        {
            normal = fallback;
            Vector3 travel = after - before;
            float radiusSquared = BodyContactDistance * BodyContactDistance;
            Vector3 contact = before;
            if (before.LengthSquared() > radiusSquared)
            {
                float a = travel.LengthSquared();
                float b = Vector3.Dot(before, travel);
                float c = before.LengthSquared() - radiusSquared;
                float discriminant = b * b - a * c;
                if (a < .00000001f || b >= 0 || discriminant < 0) return false;
                float t = c / (-b + (float)Math.Sqrt(discriminant));
                if (t > 1f) return false;
                contact += t * travel;
            }
            if (contact.LengthSquared() > .00000001f) normal = Vector3.Normalize(contact);
            else if (travel.LengthSquared() > .00000001f) normal = -Vector3.Normalize(travel);
            return true;
        }

        private void AwardPoint(PracticePoint kind, bool byOpponent)
        {
            if (!byOpponent) touchTime = 0f;
            PointAge = 0f;
            PointKind = LastPointAwarded = kind;
            OpponentScored = byOpponent;
            if (MatchActive)
            {
                if (byOpponent) OpponentPoints++;
                else PlayerPoints++;
                if (kind == PracticePoint.Buoy)
                {
                    if (byOpponent) OpponentBuoyPoints++;
                    else PlayerBuoyPoints++;
                }
            }
        }

        private void RecordTrail(Vector3 start, Vector3 previousHeel, float dt)
        {
            trailTime += dt;
            // Substeps are shorter than the sample interval, so at most one sample is due.
            if (trailTime < TrailInterval) return;
            trailTime -= TrailInterval;
            float t = 1f - (float)(trailTime / dt);
            Vector3 sample = Vector3.Lerp(start, Position, t);
            trailTick++;
            if (trailTick - trailLastSeen[0] >= TrailCapacity)
            {
                trailPoints.RemoveAt(0);
                heelPoints.RemoveAt(0);
                trailLastSeen.RemoveAt(0);
            }
            // Keep a stationary point visible until eight seconds after it was last visited.
            int last = trailPoints.Count - 1;
            if (Vector3.DistanceSquared(trailPoints[last], sample) < 0.00000001f)
            {
                trailLastSeen[last] = trailTick;
                if (last == 0) heelPoints[0] = ActiveHeel;
                return;
            }
            trailPoints.Add(sample);
            heelPoints.Add(Vector3.Lerp(previousHeel, ActiveHeel, t));
            trailLastSeen.Add(trailTick);
        }

        private void Move(FlightInput input, float dt)
        {
            float axis = Clamp(input.Throttle, -1f, 1f);
            Pilot pilot = Pilots.Get(pilotIndex);
            float throttle = input.Brake ? -BrakeDeceleration : axis * (axis < 0f ? Deceleration : pilot.Acceleration);
            cruiseSpeed = Clamp(cruiseSpeed + throttle * dt, 0f, pilot.TopSpeed);
            Vector3 desired = Forward * cruiseSpeed;
            if (dash.Active)
            {
                float normalSpeed = Vector3.Dot(ApplyGravity(desired, dt), Forward);
                IntegrateVelocity(Forward * dash.Speed(normalSpeed, pilot), dt);
                return;
            }
            if (!input.Brake)
            {
                float maneuver = ManeuverSpeed * pilot.Agility;
                desired += Right * (Clamp(input.Strafe, -1f, 1f) * maneuver)
                    + Vector3.UnitY * (Clamp(input.Lift, -1f, 1f) * maneuver);
                desired = ApplyGravity(desired, dt);
            }
            else gravitySpeed = 0f;
            float follow = 1f - (float)Math.Exp(-TurnResponse * pilot.Agility * dt);
            IntegrateVelocity(Vector3.Lerp(Velocity, desired, follow), dt);
        }

        private void IntegrateVelocity(Vector3 velocity, float dt)
        {
            Vector3 next = Position + velocity * dt;
            Position = BoundFlight(next, ref velocity);
            if (Position != next) gravitySpeed = 0f;
            Velocity = velocity;
        }

        internal static Vector3 BoundFlight(Vector3 next, ref Vector3 velocity)
        {
            float x = Clamp(next.X, -Boundary, Boundary);
            float z = Clamp(next.Z, -Boundary, Boundary);
            float floor = Coast.GroundHeight(x, z) + GroundClearance;
            Vector3 bounded = new Vector3(x, Clamp(next.Y, floor, Ceiling), z);
            if (next.X != bounded.X) velocity.X = 0f;
            if (next.Y != bounded.Y) velocity.Y = 0f;
            if (next.Z != bounded.Z) velocity.Z = 0f;
            return bounded;
        }

        private Vector3 ApplyGravity(Vector3 powered, float dt)
        {
            float requested = powered.Length();
            if (requested < 0.001f)
            {
                gravitySpeed = 0f;
                return Vector3.Zero;
            }
            // Downward gravity projected along actual travel. Looking down at a hover adds no energy.
            float speed = Speed;
            float slope = speed > 0.01f ? Velocity.Y / speed : 0f;
            float acceleration = -GravityAcceleration * slope - GravityRecovery * gravitySpeed;
            float cruise = Math.Min(requested, Pilots.Get(pilotIndex).TopSpeed);
            // The shoes support a powered climb and damp excess dive speed on level flight.
            gravitySpeed = Clamp(gravitySpeed + acceleration * dt, -0.45f * cruise, MaxDiveSpeed - MaxSpeed);
            return powered * ((cruise + gravitySpeed) / requested);
        }

        /// <summary>The second reports relative to the pilot's body, independent of free look.</summary>
        public string GetCallout()
        {
            if (MatchOver) return "Time";
            if (Repelling) return RecoveryCue();
            if (MatchActive && BackTouchReady) return "Reach the back";
            Vector3 delta = TrainingTarget - Position;
            float ahead = Vector3.Dot(delta, Forward);
            float across = Vector3.Dot(delta, Right);
            float up = Vector3.Dot(delta, Up);
            float bearing = (float)Math.Atan2(across, ahead) / DegreesToRadians;
            int sector = (int)Math.Floor((bearing + 375f) / 30f) % 12;
            float elevation = (float)Math.Atan2(up, Math.Sqrt(ahead * ahead + across * across)) / DegreesToRadians;
            string height = elevation > 10f ? "high" : elevation < -10f ? "low" : "level";
            float reach = ChaseDrill ? BackTouchReach : TouchReach;
            if (delta.LengthSquared() <= reach * reach)
            {
                if (!ChaseDrill) return "In reach - touch now";
                if (partner.NeedsSeparation) return "Separate for another pass";
                return partner.CanTouchBack(Position) ? "Reach the back" : "Circle behind the flyer";
            }
            return string.Format("{0} o'clock, {1}, {2} m", sector == 0 ? 12 : sector, height,
                (int)Math.Round(delta.Length()));
        }

        private static float Clamp(float value, float min, float max) =>
            Math.Max(min, Math.Min(value, max));
    }
}
