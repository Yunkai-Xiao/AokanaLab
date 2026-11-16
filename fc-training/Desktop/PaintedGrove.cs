using System.Numerics;
using FC.Core;
using Raylib_cs;

namespace CoastalFlight;

// Alpha-tested foliage casts a readable silhouette against the bright sky and writes depth
// so a pilot can fly between trees. Each billboard pivots around the base of its trunk.
internal sealed class PaintedGrove : IDisposable
{
    private readonly Texture2D atlas;
    private readonly Shader cutout;
    private const string Fragment = """
        #version 330
        in vec2 fragTexCoord;
        in vec4 fragColor;
        uniform sampler2D texture0;
        out vec4 finalColor;
        void main() {
            vec4 leaf = texture(texture0, fragTexCoord);
            if (leaf.a < .90 || (min(leaf.r,leaf.g) - leaf.b < .04 && leaf.r > .64)) discard;
            finalColor = vec4(mix(leaf.rgb * fragColor.rgb, vec3(.48,.65,.72), fragColor.a), 1.0);
        }
        """;

    public PaintedGrove()
    {
        using var embedded = typeof(PaintedGrove).Assembly.GetManifestResourceStream("CoastalFlight.CoastalTrees.png")
            ?? throw new FileNotFoundException("Missing foliage atlas.");
        using var bytes = new MemoryStream();
        embedded.CopyTo(bytes);
        var image = Raylib.LoadImageFromMemory(".png", bytes.ToArray());
        try { atlas = Raylib.LoadTextureFromImage(image); }
        finally { Raylib.UnloadImage(image); }
        var mipmapped = atlas;
        Raylib.GenTextureMipmaps(ref mipmapped);
        atlas = mipmapped;
        Raylib.SetTextureFilter(atlas, TextureFilter.Trilinear);
        cutout = Raylib.LoadShaderFromMemory(null, Fragment);
    }

    public void Draw(Camera3D camera)
    {
        Raylib.BeginShaderMode(cutout);
        Rlgl.SetTexture(atlas.Id);
        Rlgl.Begin((int)DrawMode.Quads);
        for (int i = 0; i < Coast.TreeBases.Count; i++)
        {
            Vector3 foot = CoastalScene.ToRenderer(Coast.TreeBases[i]);
            Vector3 toCamera = camera.Position - foot;
            if (toCamera.LengthSquared() < .001f) continue;
            var normal = Vector3.Normalize(toCamera);
            var side = Vector3.Cross(Vector3.UnitY, normal);
            if (side.LengthSquared() < .0001f) side = Vector3.UnitX;
            side = Vector3.Normalize(side);
            Vector3 up = Vector3.Normalize(Vector3.Cross(normal, side));
            float height = Coast.TreeHeights[i];
            // The painted canopy cells include a small transparent margin below each trunk.
            foot.Y -= height * .025f;
            Vector3 half = side * (height * .51f);
            Vector3 top = foot + up * height;
            int kind = i % 4;
            float u = (kind % 2) * .5f, v = (kind / 2) * .5f;
            const float pad = .0008f;
            byte shade = (byte)(240 + i * 7 % 16);
            byte haze = (byte)(Math.Clamp((toCamera.Length() - 110f) / 890f, 0f, 1f) * 163f);
            Rlgl.Color4ub(shade, shade, 255, haze);
            Vertex(top - half, u + pad, v + pad);
            Vertex(foot - half, u + pad, v + .5f - pad);
            Vertex(foot + half, u + .5f - pad, v + .5f - pad);
            Vertex(top + half, u + .5f - pad, v + pad);
        }
        Rlgl.End();
        Rlgl.SetTexture(0);
        Raylib.EndShaderMode();
    }

    private static void Vertex(Vector3 p, float u, float v)
    {
        Rlgl.TexCoord2f(u, v);
        Rlgl.Vertex3f(p.X, p.Y, p.Z);
    }

    public void Dispose()
    {
        Raylib.UnloadShader(cutout);
        Raylib.UnloadTexture(atlas);
    }
}
