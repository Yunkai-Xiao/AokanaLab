using System.Numerics;
using FC.Core;
using Raylib_cs;

namespace CoastalFlight;

internal enum RosterAction { None, Fly, Watch, Back }

internal sealed class PilotRoster
{
    private static readonly Color Navy = new(19, 44, 66);
    private static readonly Color Paper = new(247, 247, 242);
    private static readonly string PreferencePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CoastalFlight", "pilot.txt");
    private readonly PilotArt art;
    public int Choice { get; private set; }

    public PilotRoster(PilotArt art) => this.art = art;
    public void Focus(int pilot) => Choice = pilot;

    public static int Restore()
    {
        try
        {
            if (File.Exists(PreferencePath)) return Math.Max(0, Pilots.IndexOf(File.ReadAllText(PreferencePath).Trim()));
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
        return 0;
    }

    public void Remember()
    {
        string temp = PreferencePath + "." + Guid.NewGuid().ToString("N");
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(PreferencePath)!);
            File.WriteAllText(temp, Pilots.Get(Choice).Key);
            File.Move(temp, PreferencePath, true);
        }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
        finally
        {
            try { File.Delete(temp); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }

    private readonly struct Layout
    {
        public readonly int Width = Raylib.GetScreenWidth(), Height = Raylib.GetScreenHeight();
        public readonly float Scale, Left, Top, CardWidth, CardHeight, Gap;
        public readonly Rectangle Confirm, Watch, Back;
        public Layout()
        {
            Scale = Math.Min(Width / 1280f, Height / 720f);
            float total = Math.Min(Width - 96 * Scale, 1400 * Scale);
            Left = (Width - total) / 2;
            Gap = 17 * Scale;
            CardWidth = (total - (Pilots.Count - 1) * Gap) / Pilots.Count;
            CardHeight = Math.Min(CardWidth * .99f + 77 * Scale, Height * .53f);
            Top = Height * .81f - CardHeight;
            Confirm = new Rectangle(Width - Left - 206 * Scale, Height * .865f, 206 * Scale, 50 * Scale);
            Watch = new Rectangle(Confirm.X - 188 * Scale, Confirm.Y, 176 * Scale, Confirm.Height);
            Back = new Rectangle(Left, Confirm.Y, 108 * Scale, Confirm.Height);
        }
        public Rectangle Card(int index, int selected) => new(Left + (CardWidth + Gap) * index,
            Top - (selected == index ? 7 * Scale : 0), CardWidth, CardHeight);
    }

    public RosterAction Input()
    {
        var layout = new Layout();
        if (Raylib.IsKeyPressed(KeyboardKey.Right) || Raylib.IsKeyPressed(KeyboardKey.D))
            Choice = (Choice + 1) % Pilots.Count;
        if (Raylib.IsKeyPressed(KeyboardKey.Left) || Raylib.IsKeyPressed(KeyboardKey.A))
            Choice = (Choice + Pilots.Count - 1) % Pilots.Count;
        var cursor = Raylib.GetMousePosition();
        bool click = Raylib.IsMouseButtonPressed(MouseButton.Left);
        bool actionable = false;
        for (int i = 0; i < Pilots.Count; i++)
        {
            bool over = Raylib.CheckCollisionPointRec(cursor, layout.Card(i, Choice));
            actionable |= over;
            if ((over && click) || Raylib.IsKeyPressed((KeyboardKey)((int)KeyboardKey.One + i))) Choice = i;
        }
        bool overConfirm = Raylib.CheckCollisionPointRec(cursor, layout.Confirm);
        bool overWatch = Raylib.CheckCollisionPointRec(cursor, layout.Watch);
        bool overBack = Raylib.CheckCollisionPointRec(cursor, layout.Back);
        Raylib.SetMouseCursor(actionable || overConfirm || overWatch || overBack ? MouseCursor.PointingHand : MouseCursor.Default);
        if (Raylib.IsKeyPressed(KeyboardKey.O) || (overWatch && click)) return RosterAction.Watch;
        if (Raylib.IsKeyPressed(KeyboardKey.Enter) || (overConfirm && click)) return RosterAction.Fly;
        if (Raylib.IsKeyPressed(KeyboardKey.Escape) || (overBack && click)) return RosterAction.Back;
        return RosterAction.None;
    }

    public void Draw(bool inFlight)
    {
        var l = new Layout();
        float s = l.Scale;
        Raylib.ClearBackground(Paper);
        var panorama = new Rectangle(0, 0, l.Width, l.Height * .52f);
        art.Background(panorama);
        Raylib.DrawRectangleGradientH(0, 0, l.Width, (int)panorama.Height,
            new Color(11, 39, 65, 180), new Color(22, 58, 77, 0));
        art.Text("FLYING CIRCUS", l.Left, 33*s, 20*s, Color.White, true);
        art.Text(inFlight ? "Coastal course" : "Coastal match", l.Left + 155*s, 33*s, 20*s, new Color(226, 243, 247));
        Raylib.DrawRectangleRec(new Rectangle(l.Left + 138*s, 40*s, 1*s, 13*s), new Color(209, 231, 237));
        art.Text("Choose your pilot", l.Left - 3*s, 78*s, 66*s, Color.White, true);

        for (int i = 0; i < Pilots.Count; i++)
        {
            var card = l.Card(i, Choice);
            bool selected = i == Choice;
            bool hover = Raylib.CheckCollisionPointRec(Raylib.GetMousePosition(), card);
            var accent = PilotArt.Accent(i);
            var shadow = new Rectangle(card.X, card.Y + (selected ? 7 : 3)*s, card.Width, card.Height);
            Raylib.DrawRectangleRec(shadow, new Color(30, 54, 67, selected ? 36 : 18));
            var image = new Rectangle(card.X, card.Y, card.Width, card.Height - 104*s);
            art.Portrait(i, image);
            var caption = new Rectangle(card.X, image.Y + image.Height, card.Width, 104*s);
            Raylib.DrawRectangleRec(caption, selected ? Navy : Color.White);
            Raylib.DrawRectangleRec(new Rectangle(card.X, caption.Y, card.Width, 4*s), accent);
            var pilot = Pilots.Get(i);
            var ink = selected ? new Color(211, 228, 236) : new Color(80, 100, 114);
            art.Text(pilot.Name, card.X+15*s, caption.Y+9*s, 28*s,
                selected ? Color.White : Navy, true);
            art.Japanese(i, card.X+16*s, caption.Y+42*s, 18*s, ink);
            art.Text(pilot.HasClinch ? pilot.Style + " / Clinch" : pilot.Style,
                card.X + 125*s, caption.Y + 43*s, 17*s, ink, true);
            art.Text($"Accel {pilot.Acceleration:0} m/s^2   Top {pilot.TopSpeed*3.6f:0} km/h",
                card.X + 16*s, caption.Y + 72*s, 17*s, ink);

            float x = card.X+11*s, y = card.Y+11*s;
            Raylib.DrawRectangleRec(new Rectangle(x,y,25*s,25*s), new Color(14, 38, 60, 192));
            art.Text((i+1).ToString(), x+8*s, y+2*s, 19*s, Color.White, true);
            if (selected)
            {
                Raylib.DrawRectangleLinesEx(card, 3*s, accent);
                var badge = new Vector2(card.X+card.Width-25*s, card.Y+24*s);
                Raylib.DrawCircleV(badge, 12*s, Navy);
                Raylib.DrawLineEx(badge+new Vector2(-5,0)*s, badge+new Vector2(-1,4)*s, 2.3f*s, Color.White);
                Raylib.DrawLineEx(badge+new Vector2(-1,4)*s, badge+new Vector2(6,-4)*s, 2.3f*s, Color.White);
            }
            else if (hover) Raylib.DrawRectangleLinesEx(card, 2*s, Color.White);
        }
        var mouse = Raylib.GetMousePosition();
        Raylib.DrawRectangleRec(new Rectangle(l.Left, l.Height*.844f, l.Width-2*l.Left, 1*s), new Color(204, 217, 216));
        art.Text(inFlight ? "Back" : "Exit", l.Back.X, l.Back.Y+10*s, 22*s, Navy, true);
        art.Text("Esc", l.Back.X+52*s, l.Back.Y+14*s, 15*s, new Color(93, 110, 118));
        art.Text("1-4 or arrow keys to choose", l.Left + 125*s, l.Back.Y + 14*s, 18*s, new Color(78, 94, 103));
        Raylib.DrawRectangleRec(l.Watch, Raylib.CheckCollisionPointRec(mouse, l.Watch) ? new Color(206, 226, 230) : new Color(224, 234, 234));
        art.Text("Watch match", l.Watch.X+12*s, l.Watch.Y+11*s, 22*s, Navy, true);
        art.Text("O", l.Watch.X+l.Watch.Width-22*s, l.Watch.Y+17*s, 15*s, Navy);
        Raylib.DrawRectangleRec(l.Confirm, Raylib.CheckCollisionPointRec(mouse, l.Confirm) ? new Color(37, 74, 99) : Navy);
        art.Text(inFlight ? "Fly as pilot" : "Start match", l.Confirm.X+17*s, l.Confirm.Y+9*s, 24*s, Color.White, true);
        art.Text("Enter", l.Confirm.X+l.Confirm.Width-51*s, l.Confirm.Y+17*s, 14*s, new Color(191, 219, 228));
    }
}
