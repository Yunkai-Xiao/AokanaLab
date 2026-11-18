using System.Numerics;
using FC.Core;
using Raylib_cs;

namespace CoastalFlight;

internal sealed class FlightHud
{
    private static readonly Color Panel = new(12, 32, 49, 225);
    private static readonly Color Soft = new(184, 214, 224);
    private static readonly Color Accent = new(130, 232, 206);
    private static readonly Color Gold = new(255, 224, 110);
    private static readonly Color Flyer = new(255, 164, 130);
    private static readonly Color Trail = new(255, 119, 184);
    private readonly PilotArt art;
    public FlightHud(PilotArt art) => this.art = art;

    private void Label(string text, float x, float y, int size, Color color, bool strong = false)
        => art.Text(text, x, y, size, color, strong);

    private static void Box(int x, int y, int w, int h)
        => Raylib.DrawRectangleRounded(new Rectangle(x, y, w, h), .16f, 8, Panel);

    public void Draw(FlightSession flight, Camera3D camera, bool second, bool freeLook, bool thirdPerson, int pilot,
        string radio, string feedback)
    {
        int w = Raylib.GetScreenWidth(), h = Raylib.GetScreenHeight();
        if (flight.Spectating)
        {
            DrawShoreScoreboard(flight, pilot, w, h);
            if (second) DrawStation(flight, w - 320, 85, pilot);
            return;
        }
        if (!flight.MatchOver && !flight.ChaseDrill)
            DrawTarget(flight.NextBuoy, Gold, flight.BuoyTouchReady ? "F  BUOY" : $"BUOY {flight.NextBuoyIndex + 1:00}", camera, w, h);
        if (!flight.MatchOver && flight.HasOpponent && flight.PointKind != PracticePoint.Back)
            DrawTarget(flight.PartnerPosition, Flyer, flight.BackTouchReady ? "F  BACK" : flight.MatchActive ? "RIVAL" : "FLYER",
                camera, w, h, true);
        var name = Pilots.Get(pilot).Name;
        int panelWidth = Math.Max(204, (int)Raylib.MeasureTextEx(art.Bold, name, 22, 0).X + 90);
        Box(20, 18, panelWidth, 55);
        art.Portrait(pilot, new Rectangle(20, 18, 55, 55), true);
        Raylib.DrawRectangle(74, 18, 3, 55, PilotArt.Accent(pilot));
        Label(name, 87, 23, 22, Color.White, true);
        Label("C   Change pilot", 87, 48, 14, Soft);
        if (!flight.MatchOver)
        {
            string dash = flight.Repelling ? "Recovering" : flight.Dashing ? "DASHING"
                : flight.DashCooldown > 0 ? $"Dash   {flight.DashCooldown:F1}s" : "G   Dash ready";
            Box(20, 77, 142, 29);
            Label(dash, 31, 83, 15, flight.DashCooldown > 0 && !flight.Dashing ? Soft : Accent, true);
            int cueY = 110;
            if (flight.HasClinch && flight.HasOpponent)
            {
                Color tint = flight.Clinching ? Accent : flight.ClinchReady ? Gold : Soft;
                Box(20,cueY,268,53);
                Label("CLINCH",31,cueY+6,15,tint,true);
                Label(flight.ClinchStatus,174,cueY+6,15,tint,true);
                Label(flight.ClinchSetupHint,31,cueY+28,15,Color.White);
                cueY += 57;
            }
            if (flight.PartnerClinching)
            {
                Box(20,cueY,268,32);
                Label(flight.DashCooldown <= 0f ? "Misaki locked on    /    G  Dash free" : "Misaki locked on",
                    31,cueY+8,15,Flyer,true);
                cueY += 36;
            }
            if (flight.CornerExitAvailable || flight.CornerExitFlash > 0f)
            {
                var cue = flight.CornerExitFlash > 0f ? "CORNER EXIT" : flight.CornerExitReady
                    ? $"F   Corner exit   {flight.CornerExitTimeLeft:F1}s" : $"Aim at buoy {flight.NextBuoyIndex + 1:00}";
                Box(20, cueY, 205, 29);
                Label(cue, 31, cueY+6, 15, flight.CornerExitReady || flight.CornerExitFlash > 0f ? Accent : Gold, true);
            }
        }
        if (flight.MatchActive)
        {
            int x = w - 258;
            int clock = (int)Math.Ceiling(flight.MatchSecondsLeft);
            Box(x, 18, 238, 62);
            Label($"FC MATCH    {clock / 60}:{clock % 60:00}", x + 12, 25, 14, Soft, true);
            Label($"BUOY {flight.NextBuoyIndex + 1:00}", x + 147, 25, 14, Gold, true);
            Label($"YOU   {flight.PlayerPoints}", x + 12, 44, 23, Accent, true);
            Label($"RIVAL   {flight.OpponentPoints}", x + 119, 44, 23, Flyer, true);
        }
        else
        {
            Box(w - 196, 18, 176, 58);
            Label(flight.ChaseDrill ? "BACK-TOUCH DRILL" : "NEXT BUOY", w - 182, 25, 12, Soft, true);
            Label(flight.ChaseDrill ? "Flyer" : $"{flight.NextBuoyIndex + 1:00} / 04",
                w - 182, 39, 23, flight.ChaseDrill ? Flyer : Gold, true);
            Label($"{(flight.ChaseDrill ? flight.BackTouches : flight.Score)}  pts", w - 96, 41, 19, Color.White);
        }

        if (second) DrawStation(flight, w - 320, 85);
        else if (!thirdPerson) DrawPilotTrace(flight, w - 196, 85);
        int cx = w / 2, cy = h / 2;
        Raylib.DrawCircle(cx, cy, 3.2f, Panel);
        Raylib.DrawCircle(cx, cy, 1.8f, freeLook ? Accent : Color.White);
        if (freeLook) Label("FREE LOOK", cx + 9, cy - 8, 13, Color.White, true);

        Raylib.DrawRectangleGradientV(0, h-103, w, 103, new Color(8, 27, 43, 0), new Color(8, 27, 43, 190));
        Label("SPEED", 24, h - 66, 13, Soft, true);
        Label("ALTITUDE", 134, h - 66, 13, Soft, true);
        Label($"{flight.Speed * 3.6f:0} km/h", 22, h - 48, 26, Color.White, true);
        Label($"{flight.Position.Y:0} m", 132, h - 48, 26, Color.White, true);
        int radioX = w - 268;
        Label("SECOND   /   RADIO", radioX, h - 65, 13, Accent, true);
        Label(radio, radioX, h - 46, 20, Color.White, true);
        string controls = flight.Speed < 1 ? "W   Accelerate     Mouse   Steer     F   Touch" : "Esc   Controls";
        if (flight.RepelAge < 3f) controls = flight.RecoveryCue();
        float hintWidth = Raylib.MeasureTextEx(art.Regular, controls, 16, 0).X;
        Label(controls, (w-hintWidth)/2, h-36, 16, Color.White);
        if (flight.MatchOver)
        {
            Box(cx-132, cy-43, 264, 86);
            string result = flight.PlayerPoints == flight.OpponentPoints ? "Draw" : flight.PlayerPoints > flight.OpponentPoints ? "You win" : "Rival wins";
            Label($"{result}    {flight.PlayerPoints} - {flight.OpponentPoints}", cx-112, cy-31, 27, Color.White, true);
            Label("R   Rematch       T   Drills", cx-112, cy+10, 17, Soft);
        }
        else if (flight.PointKind != PracticePoint.None) DrawPoint(flight, pilot, w, h);
        else if (feedback.Length > 0)
        {
            var size = Raylib.MeasureTextEx(art.Bold, feedback, 18, 0);
            int width = (int)size.X + 30;
            int top = flight.MatchActive ? 86 : 19;
            Box((w - width) / 2, top, width, 38);
            Label(feedback, (w - width) / 2 + 15, top+8, 18, Gold, true);
        }
    }

    private void DrawPoint(FlightSession flight, int pilot, int w, int h)
    {
        bool back = flight.PointKind == PracticePoint.Back;
        float t = flight.PointAge;
        float fade = Math.Clamp((FlightSession.PointDuration-t)*4, 0, 1);
        int scorer = flight.OpponentScored ? (pilot + 1) % Pilots.Count : pilot;
        int rgb = Pilots.Get(scorer).ContrailRgb;
        var accent = back ? Raylib.ColorLerp(new Color((rgb >> 16) & 255, (rgb >> 8) & 255, rgb & 255), Color.White, .35f) : Gold;
        int x = w/2-95, y = (int)(h*.17f-7*Math.Exp(-t*15));
        Raylib.DrawRectangleRounded(new Rectangle(x,y,190,56),.17f,8,Raylib.Fade(Panel,fade*.96f));
        Raylib.DrawRectangle(x+1,y+6,3,44,Raylib.Fade(accent,fade));
        Label("+1",x+14,y+5,35,Raylib.Fade(accent,fade),true);
        string label = back ? "BACK TOUCH" : !flight.MatchActive && flight.NextBuoyIndex == 0 ? "LAP COMPLETE" : "BUOY TOUCH";
        if (flight.MatchActive)
            Label(flight.OpponentScored ? "RIVAL" : "YOU",x+69,y+6,13,Raylib.Fade(flight.OpponentScored ? Flyer : Accent,fade),true);
        Label(label,x+69,y+(flight.MatchActive ? 24 : 17),17,Raylib.Fade(Color.White,fade),true);
    }

    private void DrawShoreScoreboard(FlightSession flight, int pilot, int w, int h)
    {
        int rival = (pilot + 1) % Pilots.Count, clock = (int)Math.Ceiling(flight.MatchSecondsLeft);
        Box(22, 20, 310, 102);
        Label("SHORESIDE", 35, 28, 14, Soft, true);
        Label("km/h", 220, 28, 14, Soft);
        Label(flight.MatchOver ? "FINAL" : $"{clock / 60}:{clock % 60:00}", 273, 27, 16, Color.White, true);
        void Entry(int index, float speed, int score, int y)
        {
            int rgb = Pilots.Get(index).ContrailRgb;
            Raylib.DrawRectangle(22, y, 4, 31, new Color((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb));
            art.Portrait(index, new Rectangle(34, y + 1, 29, 29), true);
            Label(Pilots.Get(index).Name, 72, y + 5, 17, Color.White, true);
            Label($"{speed * 3.6f:0}", 222, y + 5, 16, Soft);
            Label(score.ToString(), 291, y + 4, 19, Color.White, true);
        }
        Entry(pilot, flight.Speed, flight.PlayerPoints, 51);
        Entry(rival, flight.PartnerVelocity.Length(), flight.OpponentPoints, 85);
        if (flight.PointKind != PracticePoint.None && !flight.MatchOver)
        {
            int winner = flight.OpponentScored ? rival : pilot;
            Box(22, 126, 262, 36);
            string kind = flight.PointKind == PracticePoint.Buoy ? "Buoy touch" : "Back touch";
            Label($"+1   {Pilots.Get(winner).Name.Split(' ')[0]}   /   {kind}", 35, 135, 16, Color.White, true);
        }
        else if (!flight.MatchOver && (flight.Clinching || flight.PartnerClinching))
        {
            Box(22,126,262,36);
            Label("Misaki   /   Inverted clinch",35,135,16,Gold,true);
        }
        string controls = flight.MatchOver ? "R   Watch rematch       O   Fly a match" : "Wheel   Zoom       Tab   Map       O   Fly a match";
        int width = (int)Raylib.MeasureTextEx(art.Regular, controls, 16, 0).X + 30;
        Box((w - width) / 2, h - 51, width, 32);
        Label(controls, (w - width) / 2 + 15, h - 43, 16, Color.White);
    }

    private void DrawTarget(Vector3 world, Color color, string name, Camera3D camera, int w, int h, bool rival = false)
    {
        var target = CoastalScene.ToRenderer(world);
        var delta = target - camera.Position;
        var direction = Vector3.Normalize(camera.Target - camera.Position);
        float ahead = Vector3.Dot(delta, direction);
        var location = Raylib.GetWorldToScreen(target, camera);
        if (ahead > 0 && location.X > 38 && location.X < w - 75 &&
            location.Y > 90 && location.Y < h - 120)
        {
            // Keep the corners open: the pilot touches a solid post or flyer, not a gate.
            for (int sign = -1; sign <= 1; sign += 2)
            {
                var top = location + new Vector2(sign * 12, -10);
                Raylib.DrawLineEx(top, top + new Vector2(-sign * 5, 0), 1.6f, color);
                Raylib.DrawLineEx(top, top + new Vector2(0, 20), 1.6f, color);
                Raylib.DrawLineEx(top + new Vector2(0, 20), top + new Vector2(-sign * 5, 20), 1.6f, color);
            }
            float y = location.Y + (rival ? 9 : -26);
            Label(name, location.X + 18, y+1, 16, Panel, true);
            Label(name, location.X + 17, y, 16, color, true);
            return;
        }

        // Use camera-space components so the cue continues pointing correctly behind the pilot.
        var cameraRight = Vector3.Normalize(Vector3.Cross(direction, camera.Up));
        var cameraUp = Vector3.Cross(cameraRight, direction);
        var bearing = new Vector2(Vector3.Dot(delta, cameraRight), -Vector3.Dot(delta, cameraUp));
        if (bearing.LengthSquared() < .01f) bearing = new Vector2(0, 1);
        bearing = Vector2.Normalize(bearing);
        var center = new Vector2(w / 2f, h / 2f);
        float radius = Math.Min((w / 2f - 36) / Math.Max(.001f, Math.Abs(bearing.X)),
            (h / 2f - 116) / Math.Max(.001f, Math.Abs(bearing.Y)));
        var cue = center + bearing * (radius - (rival ? 14 : 0));
        var side = new Vector2(-bearing.Y, bearing.X);
        Raylib.DrawLineEx(cue - bearing * 8 + side * 6, cue, 3, color);
        Raylib.DrawLineEx(cue - bearing * 8 - side * 6, cue, 3, color);
    }

    private void DrawStation(FlightSession flight, int x, int y, int pilot = 0)
    {
        const int size = 294;
        Box(x, y, size, flight.Spectating ? 198 : flight.MatchActive ? 246 : 226);
        Label(flight.Spectating ? "COURSE MAP" : "SECOND STATION", x + 14, y + 9, 16, Accent, true);
        Label("N", x + size - 23, y + 12, 13, Soft, true);
        var center = new Vector2(x + size / 2f, y + 100);
        var min = new Vector2(-180, -35);
        var max = new Vector2(180, 335);
        var player = new Vector2(flight.Position.X, flight.Position.Z);
        min = Vector2.Min(min, player - new Vector2(27));
        max = Vector2.Max(max, player + new Vector2(27));
        FitTrace(flight, ref min, ref max);
        if (flight.HasOpponent)
        {
            var flyer = new Vector2(flight.PartnerPosition.X, flight.PartnerPosition.Z);
            min = Vector2.Min(min, flyer - new Vector2(20));
            max = Vector2.Max(max, flyer + new Vector2(20));
        }
        var worldCenter = (min + max) * .5f;
        float scale = Math.Min((size - 40) / (max.X - min.X), 126 / (max.Y - min.Y));
        Vector2 Map(Vector3 p) => center + new Vector2(p.X - worldCenter.X, worldCenter.Y - p.Z) * scale;

        for (int i = 0; i < FlightSession.Buoys.Count; i++)
        {
            var p = Map(FlightSession.Buoys[i]);
            var q = Map(FlightSession.Buoys[(i + 1) % FlightSession.Buoys.Count]);
            Raylib.DrawLineEx(p, q, 1.5f, new Color(136, 146, 110));
            Raylib.DrawCircleV(p, !flight.ChaseDrill && i == flight.NextBuoyIndex ? 4 : 2.5f, Gold);
            Label((i + 1).ToString(), p.X + 5, p.Y - 7, 12, Gold);
        }
        if (flight.Spectating)
        {
            void PlotLine(IReadOnlyList<Vector3> path, Vector3 tip, int index)
            {
                int rgb = Pilots.Get(index).ContrailRgb;
                var color = new Color((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb);
                for (int i = 1; i < path.Count; i++)
                    Raylib.DrawLineEx(Map(path[i-1]), Map(path[i]), 2, color);
                Raylib.DrawCircleV(Map(tip), 4, color);
            }
            PlotLine(flight.HeelTrail, flight.Position, pilot);
            PlotLine(flight.PartnerTrail, flight.PartnerPosition, (pilot+1)%Pilots.Count);
            Label($"Next buoy   {flight.NextBuoyIndex + 1:00}", x + 14, y + 168, 16, Gold, true);
            return;
        }
        DrawMapTrace(flight, Map);
        var position = Map(flight.Position);
        var heading = new Vector2(flight.Forward.X, -flight.Forward.Z);
        if (heading.LengthSquared() > .001f)
            Raylib.DrawLineEx(position, position + Vector2.Normalize(heading) * 13, 2.5f, Accent);
        Raylib.DrawCircleV(position, 4, Accent);
        if (flight.HasOpponent)
        {
            var flyer = Map(flight.PartnerPosition);
            var forward = new Vector2(flight.PartnerForward.X, -flight.PartnerForward.Z);
            Raylib.DrawLineEx(flyer, flyer + forward * 10, 2, Flyer);
            Raylib.DrawCircleV(flyer, 4, Flyer);
            Label(flight.MatchActive ? "rival" : "flyer", flyer.X + 6, flyer.Y - 10, 13, Flyer);
        }
        Label(flight.GetCallout(), x + 14, y + 168, 17, Color.White, true);
        if (flight.MatchActive)
        {
            string move = flight.PartnerRepelling ? "Rival recovering" :
                flight.OpponentHuntingBack ? "Rival closing on your back" : $"Rival racing to buoy {flight.NextBuoyIndex + 1:00}";
            Label(move, x + 14, y + 190, 15, Flyer, true);
        }
        Label("1   Send bearing to pilot", x + 14, y + (flight.MatchActive ? 216 : 195), 15, Soft);
    }

    private void DrawPilotTrace(FlightSession flight, int x, int y)
    {
        Box(x, y, 176, 110);
        Label("FLIGHT PATH", x + 12, y + 8, 12, Trail, true);
        Label("N", x + 151, y + 8, 12, Soft, true);
        var here = new Vector2(flight.Position.X, flight.Position.Z);
        var min = here - new Vector2(7);
        var max = here + new Vector2(7);
        FitTrace(flight, ref min, ref max);
        var center = (min + max) / 2;
        float scale = Math.Min(144 / (max.X - min.X), 64 / (max.Y - min.Y));
        Vector2 Map(Vector3 p) => new Vector2(x + 88, y + 63) +
            new Vector2(p.X - center.X, center.Y - p.Z) * scale;
        DrawMapTrace(flight, Map);
        var pilot = Map(flight.Position);
        Raylib.DrawCircleV(pilot, 3.5f, Accent);
        Raylib.DrawLineEx(pilot, pilot + new Vector2(flight.Forward.X, -flight.Forward.Z) * 9, 2, Accent);
    }

    private static void FitTrace(FlightSession flight, ref Vector2 min, ref Vector2 max)
    {
        for (int i = 0; i < flight.Trail.Count; i++)
        {
            var p = flight.Trail[i];
            var xy = new Vector2(p.X, p.Z);
            min = Vector2.Min(min, xy);
            max = Vector2.Max(max, xy);
        }
    }

    private static void DrawMapTrace(FlightSession flight, Func<Vector3, Vector2> map)
    {
        for (int i = 0; i < flight.Trail.Count; i++)
        {
            var next = i + 1 == flight.Trail.Count ? flight.Position : flight.Trail[i + 1];
            Raylib.DrawLineEx(map(flight.Trail[i]), map(next), 2, Trail);
        }
    }

    public void DrawPause(bool hasClinch)
    {
        int w = Raylib.GetScreenWidth(), h = Raylib.GetScreenHeight();
        Raylib.DrawRectangle(0, 0, w, h, new Color(5, 20, 35, 154));
        int x = (w - 420) / 2, y = (h - 412) / 2;
        Box(x, y, 420, 412);
        Label("Coastal practice", x + 30, y + 22, 32, Color.White, true);
        Label(hasClinch ? "X   Clinch in flight. Match the rival's heading." : "Race to the buoy, tag a back, or press O to watch.", x + 31, y + 68, 16, Soft);
        string[] keys = ["Mouse  /  hold RMB", "W S  /  Shift", "A D  /  Q E", "Space  /  Ctrl", "F or LMB  /  G", "T  /  V  /  Wheel", "Tab  /  1", "C  /  R  /  X"];
        string[] action = ["Steer  /  free look", "Speed up, slow  /  brake", "Strafe  /  roll", "Rise  /  descend", "Touch  /  straight dash", "Mode  /  view  /  zoom", "Second station  /  send call", "Choose pilot  /  restart  /  quit"];
        for (int i = 0; i < keys.Length; i++)
        {
            Label(keys[i], x + 31, y + 112 + i * 28, 17, Accent, true);
            Label(action[i], x + 198, y + 112 + i * 28, 17, Color.White);
        }
        Raylib.DrawRectangle(x + 30, y + 349, 360, 1, new Color(83, 111, 126));
        Label("Esc or click to resume", x + 31, y + 366, 18, Color.White, true);
    }

}
