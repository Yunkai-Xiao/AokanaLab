using System.Numerics;
using FC.Core;
using FC.Verification;
using Raylib_cs;

namespace CoastalFlight;

internal static class Program
{
    private const float MouseSensitivity = .16f;

    [STAThread]
    private static int Main(string[] args)
    {
        // Render one frame using the normal camera, world and HUD for graphics smoke tests.
        int captureArg = Array.IndexOf(args, "--screenshot");
        if (captureArg >= 0 && captureArg + 1 >= args.Length) return 2;
        string? capture = captureArg >= 0 ? Path.GetFullPath(args[captureArg + 1]) : null;
        var flags = ConfigFlags.ResizableWindow | ConfigFlags.Msaa4xHint;
        if (capture != null) flags |= ConfigFlags.HiddenWindow;
        Raylib.SetConfigFlags(flags);
        Raylib.InitWindow(1280, 720, "Flying Circus | Coastal Practice");
        if (!Raylib.IsWindowReady()) return 1;
        try
        {
            Raylib.SetWindowMinSize(880, 520);
            Raylib.SetTargetFPS(120);
            Raylib.SetExitKey(KeyboardKey.Null);
            return Run(capture, args);
        }
        finally
        {
            Raylib.EnableCursor();
            Raylib.CloseWindow();
        }
    }

    private static int Run(string? capture, string[] args)
    {
        using var scene = new CoastalScene();
        using var art = new PilotArt();
        using var audio = new RaceAudio(capture == null);
        var hud = new FlightHud(art);
        var roster = new PilotRoster(art);
        int keyArg = Array.IndexOf(args, "--pilot");
        int pilot = capture == null ? PilotRoster.Restore() : 0;
        if (keyArg >= 0)
        {
            if (keyArg + 1 >= args.Length) return 2;
            pilot = Pilots.IndexOf(args[keyArg + 1]);
            if (pilot < 0) return 2;
        }
        roster.Focus(pilot);
        bool selecting = capture == null || args.Contains("--roster");
        bool hasFlown = false;
        var flight = new FlightSession();
        flight.SelectPilot(pilot);
        if (args.Contains("--watch")) flight.StartSpectatorMatch();
        else if (args.Contains("--chase") || (capture != null && args.Contains("--collision"))) flight.ToggleDrill();
        else if (capture == null || args.Contains("--match")) flight.StartMatch();
        bool second = args.Contains("--second");
        bool thirdPerson = capture == null || !args.Contains("--first-person");
        float followDistance = FlightSession.DefaultFollowDistance;
        float shoreZoom = 1f;
        if (capture != null)
        {
            if (flight.Spectating)
                for (int i = 0; i < 810; i++) flight.Step(default, 1f / 60);
            else if (args.Contains("--collision") || args.Contains("--score")) PracticeCapture.Contact(flight, !args.Contains("--collision"));
            else if (args.Contains("--dive") || args.Contains("--brake"))
            {
                for (int i = 0; i < 240; i++) flight.Step(new FlightInput { Lift = 1, Throttle = 1 }, 1f / 60);
                for (int i = 0; i < 34; i++)
                    flight.Step(new FlightInput { PitchDelta = -1.2f, Throttle = 1 }, 1f / 60);
                if (args.Contains("--brake"))
                    for (int i = 0; i < 17; i++) flight.Step(new FlightInput { Brake = true }, 1f / 60);
            }
            else if (args.Contains("--turn") || args.Contains("--straight"))
                FlyCapturePath(flight, args.Contains("--turn"));
            if (!flight.Spectating && args.Contains("--dash"))
            {
                flight.Step(new FlightInput { Dash = true }, 1f / 60);
                for (int i = 0; i < 12; i++) flight.Step(default, 1f / 60);
            }
            if (args.Contains("--close")) followDistance = FlightSession.ZoomFollowCamera(followDistance, 5);
            if (args.Contains("--orbit"))
                flight.Step(new FlightInput { FreeLook = true, YawDelta = 145, PitchDelta = -8 }, 1f / 60);
            else if (args.Contains("--front"))
                flight.Step(new FlightInput { FreeLook = true, YawDelta = 165, PitchDelta = 10 }, 1f / 60);
        }
        bool paused = false, discardMouse = true, freeLook = false;
        string radio = flight.GetCallout();
        string feedback = "";
        float feedbackTime = 0f, radioInterval = 0f;
        int frame = 0;
        while (!Raylib.WindowShouldClose())
        {
            var dt = Raylib.GetFrameTime();
            bool lostFocus = capture == null && !Raylib.IsWindowFocused();
            bool escape = Raylib.IsKeyPressed(KeyboardKey.Escape) || Raylib.IsKeyPressed(KeyboardKey.F1);
            bool restart = Raylib.IsKeyPressed(KeyboardKey.R);
            bool resume = paused && (escape || Raylib.IsMouseButtonPressed(MouseButton.Left) || restart);
            if (!selecting && capture == null && !lostFocus && Raylib.IsKeyPressed(KeyboardKey.C))
            {
                roster.Focus(pilot);
                Raylib.EnableCursor();
                paused = freeLook = false;
                selecting = true;
            }
            bool inRoster = selecting;
            if (selecting && capture == null && !lostFocus)
            {
                var action = roster.Input();
                if (action == RosterAction.Back && !hasFlown) break;
                if (action != RosterAction.None)
                {
                    if (action == RosterAction.Fly || action == RosterAction.Watch)
                    {
                        pilot = roster.Choice;
                        flight.SelectPilot(pilot);
                        if (action == RosterAction.Watch) { flight.StartSpectatorMatch(); shoreZoom = 1; }
                        else if (flight.Spectating) flight.StartMatch();
                        roster.Remember();
                    }
                    selecting = false;
                    hasFlown = true;
                    Raylib.SetMouseCursor(MouseCursor.Default);
                    Raylib.DisableCursor();
                    discardMouse = true;
                }
            }
            if (!inRoster && paused && Raylib.IsKeyPressed(KeyboardKey.X)) break;
            if (!inRoster && (lostFocus || (!paused && escape)))
            {
                if (!paused) Raylib.EnableCursor();
                paused = true;
                freeLook = false;
            }
            else if (!inRoster && resume)
            {
                paused = false;
                Raylib.DisableCursor();
                discardMouse = true;
            }
            if (!inRoster && !paused && capture == null)
            {
                if (restart)
                {
                    flight.Reset();
                    radio = flight.GetCallout();
                    feedback = flight.MatchActive ? "New match" : "Practice reset";
                    feedbackTime = 1.4f;
                    discardMouse = true;
                }
                if (Raylib.IsKeyPressed(KeyboardKey.Tab)) second = !second;
                if (Raylib.IsKeyPressed(KeyboardKey.O))
                {
                    if (flight.Spectating) flight.StartMatch();
                    else { flight.StartSpectatorMatch(); shoreZoom = 1; }
                    radio = flight.GetCallout();
                }
                if (!flight.Spectating && Raylib.IsKeyPressed(KeyboardKey.V))
                {
                    thirdPerson = !thirdPerson;
                    feedback = thirdPerson ? "Third-person view" : "First-person view";
                    feedbackTime = 1.2f;
                }
                if (!flight.Spectating && Raylib.IsKeyPressed(KeyboardKey.T))
                {
                    flight.ToggleDrill();
                    radio = flight.GetCallout();
                    feedback = flight.MatchActive ? "Match   /   race or touch the rival's back" :
                        flight.ChaseDrill ? "Chase   /   touch the flyer's back" : "Course   /   touch buoys in order";
                    feedbackTime = 2f;
                }
                var delta = discardMouse ? Vector2.Zero : Raylib.GetMouseDelta();
                float wheel = Raylib.GetMouseWheelMove();
                if (flight.Spectating) shoreZoom = Math.Clamp(shoreZoom * MathF.Pow(.88f, wheel), .55f, 2.2f);
                else if (thirdPerson) followDistance = FlightSession.ZoomFollowCamera(followDistance, wheel);
                discardMouse = false;
                var input = flight.Spectating ? default : ReadFlightInput(delta);
                // The click which re-captures the pointer should not touch a buoy.
                if (resume || restart) input.Touch = false;
                freeLook = input.FreeLook;
                flight.Step(input, dt);
                audio.Update(flight);

                radioInterval -= dt;
                bool manualCall = Raylib.IsKeyPressed(KeyboardKey.One);
                if (manualCall || (!second && (radioInterval <= 0 || flight.LastTouchScored || flight.LastBackTouched)))
                {
                    radio = flight.GetCallout();
                    radioInterval = 2f;
                }
                if (manualCall && second)
                {
                    feedback = "Second call transmitted";
                    feedbackTime = 1.3f;
                }
                if (input.Touch)
                {
                    if (flight.LastBackTouched) feedback = "Back touched   +1";
                    else if (flight.LastTouchScored)
                        feedback = flight.NextBuoyIndex == 0 ? "Lap complete   +1" : "Buoy touched   +1";
                    else if (flight.MatchActive) feedback = $"Buoy {flight.NextBuoyIndex + 1:00} or rival's back";
                    else feedback = flight.ChaseDrill ? $"Approach from behind   /   {flight.DistanceToTarget:0} m"
                        : $"Next buoy is {flight.DistanceToTarget:0} m away";
                    feedbackTime = 1.4f;
                }
                feedbackTime -= dt;
            }

            if (paused || selecting) audio.Silence();
            Raylib.BeginDrawing();
            if (selecting) roster.Draw(hasFlown);
            else
            {
                var camera = flight.Spectating ? CoastalScene.ShoreCamera(flight, shoreZoom)
                    : CoastalScene.Camera(flight, thirdPerson, followDistance, freeLook);
                Raylib.ClearBackground(new Color(150, 211, 235));
                scene.Draw(camera, flight, thirdPerson || flight.Spectating, pilot);
                hud.Draw(flight, camera, second, freeLook, thirdPerson, pilot, radio, feedbackTime > 0 ? feedback : "");
                if (paused) hud.DrawPause(flight.HasClinch && !flight.Spectating);
            }
            if (capture != null && frame > 0)
            {
                Rlgl.DrawRenderBatchActive();
                var image = Raylib.LoadImageFromScreen();
                try { return Raylib.ExportImage(image, capture) ? 0 : 1; }
                finally { Raylib.UnloadImage(image); Raylib.EndDrawing(); }
            }
            Raylib.EndDrawing();
            frame++;
        }
        return 0;
    }

    private static void FlyCapturePath(FlightSession flight, bool turn)
    {
        const float dt = 1f / 60;
        flight.Step(new FlightInput { PitchDelta = 9 }, dt);
        for (int i = 0; i < 190; i++)
            flight.Step(new FlightInput { Throttle = 1 }, dt);
        if (!turn) return;
        for (int i = 0; i < 28; i++)
            flight.Step(new FlightInput { YawDelta = 6, Roll = .12f }, dt);
        for (int i = 0; i < 3; i++) flight.Step(default, dt);
    }

    private static FlightInput ReadFlightInput(Vector2 mouse)
    {
        static float Axis(KeyboardKey positive, KeyboardKey negative)
            => (Raylib.IsKeyDown(positive) ? 1f : 0f) - (Raylib.IsKeyDown(negative) ? 1f : 0f);
        return new FlightInput
        {
            YawDelta = mouse.X * MouseSensitivity,
            PitchDelta = -mouse.Y * MouseSensitivity,
            Throttle = Axis(KeyboardKey.W, KeyboardKey.S),
            Strafe = Axis(KeyboardKey.D, KeyboardKey.A),
            Lift = Axis(KeyboardKey.Space, KeyboardKey.LeftControl),
            Roll = Axis(KeyboardKey.E, KeyboardKey.Q),
            Dash = Raylib.IsKeyPressed(KeyboardKey.G),
            Skill = Raylib.IsKeyPressed(KeyboardKey.X),
            Brake = Raylib.IsKeyDown(KeyboardKey.LeftShift),
            FreeLook = Raylib.IsMouseButtonDown(MouseButton.Right),
            Touch = Raylib.IsMouseButtonPressed(MouseButton.Left) || Raylib.IsKeyPressed(KeyboardKey.F)
        };
    }
}
