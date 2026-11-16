using System.Numerics;
using System.Reflection;
using FC.Core;
using Raylib_cs;

namespace CoastalFlight;

internal sealed class PilotArt : IDisposable
{
    private readonly Texture2D portraits = LoadTexture("PilotPortraits.jpg");
    private readonly Texture2D coast = LoadTexture("CoastalKeyArt.jpg");
    private readonly Font japanese;
    public readonly Font Regular = LoadFont("segoeui.ttf", 36);
    public readonly Font Bold = LoadFont("segoeuib.ttf", 64);

    public PilotArt()
    {
        var letters = string.Concat(Enumerable.Range(0, Pilots.Count).Select(i => Pilots.Get(i).JapaneseName));
        var glyphs = letters.Select(c => (int)c).Distinct().ToArray();
        japanese = Raylib.LoadFontFromMemory(".ttf", ReadResource("PilotNames.ttf"), 40, glyphs, glyphs.Length);
        Raylib.SetTextureFilter(japanese.Texture, TextureFilter.Bilinear);
    }

    internal static Texture2D LoadTexture(string name)
    {
        var image = Raylib.LoadImageFromMemory(".jpg", ReadResource(name));
        try
        {
            var texture = Raylib.LoadTextureFromImage(image);
            Raylib.GenTextureMipmaps(ref texture);
            Raylib.SetTextureFilter(texture, TextureFilter.Trilinear);
            return texture;
        }
        finally { Raylib.UnloadImage(image); }
    }

    private static byte[] ReadResource(string name)
    {
        using var resource = Assembly.GetExecutingAssembly().GetManifestResourceStream(name)
            ?? throw new InvalidDataException("Missing embedded resource: " + name);
        using var bytes = new MemoryStream((int)resource.Length);
        resource.CopyTo(bytes);
        return bytes.ToArray();
    }

    private static string FontPath(string name)
        => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), name);

    private static Font LoadFont(string name, int size, int[]? glyphs = null)
    {
        if (!File.Exists(FontPath(name))) return Raylib.GetFontDefault();
        var font = Raylib.LoadFontEx(FontPath(name), size, glyphs, glyphs?.Length ?? 0);
        Raylib.SetTextureFilter(font.Texture, TextureFilter.Bilinear);
        return font;
    }

    public void Text(string text, float x, float y, float size, Color color, bool bold = false)
        => Raylib.DrawTextEx(bold ? Bold : Regular, text, new Vector2(x, y), size, 0, color);

    public void Japanese(int i, float x, float y, float size, Color color)
    {
        if (japanese.Texture.Id != 0)
            Raylib.DrawTextEx(japanese, Pilots.Get(i).JapaneseName, new Vector2(x, y), size, 1, color);
    }

    public static Color Accent(int i)
    {
        int rgb = Pilots.Get(i).AccentRgb;
        return new Color((rgb >> 16) & 255, (rgb >> 8) & 255, rgb & 255);
    }

    public void Portrait(int i, Rectangle dest, bool closeup = false)
    {
        float width = portraits.Width / 2f, height = portraits.Height / 2f;
        var region = new Rectangle(i % 2 * width, i / 2 * height, width, height);
        if (closeup)
        {
            region.X += width * .165f;
            region.Y += height * .065f;
            region.Width *= .67f;
            region.Height *= .67f;
        }
        Cover(portraits, region, dest, .25f);
    }

    public void Background(Rectangle dest)
        => Cover(coast, new Rectangle(0, 0, coast.Width, coast.Height), dest, .46f);

    private static void Cover(Texture2D texture, Rectangle region, Rectangle dest, float verticalAnchor)
    {
        float aspect = dest.Width / dest.Height;
        float width = Math.Min(region.Width, region.Height * aspect);
        float height = width / aspect;
        var source = new Rectangle(region.X + (region.Width - width) * .5f,
            region.Y + (region.Height - height) * verticalAnchor, width, height);
        Raylib.DrawTexturePro(texture, source, dest, Vector2.Zero, 0, Color.White);
    }

    public void Dispose()
    {
        foreach (var font in new[] { Regular, Bold, japanese })
            if (font.Texture.Id != 0 && font.Texture.Id != Raylib.GetFontDefault().Texture.Id)
                Raylib.UnloadFont(font);
        Raylib.UnloadTexture(portraits);
        Raylib.UnloadTexture(coast);
    }
}
