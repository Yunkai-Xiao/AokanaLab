using System.Numerics;
using System.Reflection;
using Raylib_cs;
using FC.Core;

namespace CoastalFlight;

/// <summary>One material and one embedded sky panorama shade the world from either player camera.</summary>
internal sealed class CoastalAtmosphere : IDisposable
{
    private readonly Material material;
    private readonly Shader shader;
    private readonly int eyeLocation, clockLocation, skyLocation;

    public CoastalAtmosphere()
    {
        string swell = ReadShader("CoastalSwell");
        shader = Raylib.LoadShaderFromMemory(VertexPrelude + swell + Vertex, Prelude + swell + ReadShader("CoastalLight") + Main);
        if (shader.Id == 0 || shader.Id == Rlgl.GetShaderIdDefault())
            throw new InvalidOperationException("The coastal environment shader did not compile.");

        var worldMaterial = Raylib.LoadMaterialDefault();
        worldMaterial.Shader = shader;
        var panorama = LoadTexture("CoastalSky", ".jpg", TextureWrap.Clamp);
        Raylib.SetMaterialTexture(ref worldMaterial, MaterialMapIndex.Albedo, panorama);
        var mask = Raylib.GenImageColor(Coast.ShadeWidth, Coast.ShadeHeight, Color.Black);
        Raylib.ImageFormat(ref mask, PixelFormat.UncompressedGrayscale);
        var shade = Raylib.LoadTextureFromImage(mask);
        Raylib.UnloadImage(mask);
        Raylib.UpdateTexture(shade, Coast.BuildTreeShade());
        Raylib.GenTextureMipmaps(ref shade);
        Raylib.SetTextureFilter(shade, TextureFilter.Trilinear);
        Raylib.SetTextureWrap(shade, TextureWrap.Clamp);
        // The terrain shader uses raylib's second standard material sampler (texture1).
        Raylib.SetMaterialTexture(ref worldMaterial, MaterialMapIndex.Metalness, shade);
        Bind(ref worldMaterial, MaterialMapIndex.Normal, "sandMap", LoadTexture("CoastalSand", ".jpg", TextureWrap.Repeat));
        Bind(ref worldMaterial, MaterialMapIndex.Roughness, "waveMap", LoadTexture("CoastalWaves", ".png", TextureWrap.Repeat));
        var terrainImage = Raylib.GenImageColor(Coast.ReflectionSize, Coast.ReflectionSize, Color.Blank);
        var terrainTexture = Raylib.LoadTextureFromImage(terrainImage);
        Raylib.UnloadImage(terrainImage);
        Raylib.UpdateTexture(terrainTexture, Coast.BuildReflectionMap());
        Raylib.SetTextureFilter(terrainTexture, TextureFilter.Bilinear);
        Raylib.SetTextureWrap(terrainTexture, TextureWrap.Clamp);
        Bind(ref worldMaterial, MaterialMapIndex.Occlusion, "reflectionMap", terrainTexture);
        Raylib.SetShaderValue(shader, Raylib.GetShaderLocation(shader, "reflectionProjection"),
            Coast.ReflectionProjection, ShaderUniformDataType.Vec4);
        Raylib.SetShaderValue(shader, Raylib.GetShaderLocation(shader, "shadeProjection"),
            Coast.ShadeProjection, ShaderUniformDataType.Vec4);
        material = worldMaterial;
        eyeLocation = Raylib.GetShaderLocation(shader, "coastEye");
        clockLocation = Raylib.GetShaderLocation(shader, "coastTime");
        skyLocation = Raylib.GetShaderLocation(shader, "skyPass");
    }

    public void Draw(Mesh dome, Mesh terrain, Camera3D camera)
    {
        // Fragment shading uses canonical +Z offshore; the Windows camera reflects the Z axis.
        var eye = new Vector3(camera.Position.X, camera.Position.Y, -camera.Position.Z);
        Raylib.SetShaderValue(shader, eyeLocation, eye, ShaderUniformDataType.Vec3);
        Raylib.SetShaderValue(shader, clockLocation, (float)Raylib.GetTime(), ShaderUniformDataType.Float);
        Raylib.SetShaderValue(shader, skyLocation, 1, ShaderUniformDataType.Int);
        Rlgl.DisableDepthMask();
        Raylib.DrawMesh(dome, material, Matrix4x4.Transpose(Matrix4x4.CreateTranslation(camera.Position)));
        Rlgl.EnableDepthMask();
        Raylib.SetShaderValue(shader, skyLocation, 0, ShaderUniformDataType.Int);
        Raylib.DrawMesh(terrain, material, Matrix4x4.Identity);
    }

    private static Stream Resource(string name) =>
        Assembly.GetExecutingAssembly().GetManifestResourceStream("CoastalFlight." + name)
        ?? throw new FileNotFoundException("Missing embedded environment resource: " + name);

    private static string ReadShader(string name)
    {
        using var stream = Resource(name);
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    private static Texture2D LoadTexture(string name, string extension, TextureWrap wrap)
    {
        using var stream = Resource(name);
        using var bytes = new MemoryStream();
        stream.CopyTo(bytes);
        var image = Raylib.LoadImageFromMemory(extension, bytes.ToArray());
        var texture = Raylib.LoadTextureFromImage(image);
        Raylib.UnloadImage(image);
        Raylib.GenTextureMipmaps(ref texture);
        Raylib.SetTextureFilter(texture, TextureFilter.Trilinear);
        Raylib.SetTextureWrap(texture, wrap);
        return texture;
    }

    private void Bind(ref Material target, MaterialMapIndex index, string name, Texture2D texture)
    {
        Raylib.SetMaterialTexture(ref target, index, texture);
        Raylib.SetShaderValue(shader, Raylib.GetShaderLocation(shader, name), (int)index, ShaderUniformDataType.Int);
    }

    public void Dispose() => Raylib.UnloadMaterial(material);

    private const string VertexPrelude = """
        #version 330
        #define float2 vec2
        #define float3 vec3

        """;
    private const string Vertex = """

        in vec3 vertexPosition;
        in vec4 vertexColor;
        uniform mat4 mvp;
        uniform int skyPass;
        uniform float coastTime;
        out vec3 scenePosition;
        out vec4 palette;
        void main()
        {
            vec3 p = vertexPosition;
            if (skyPass == 0 && vertexColor.a * 255.0 < 48.0)
                p.y += coastWaveHeight(vec2(p.x, -p.z), coastTime);
            scenePosition = vec3(p.xy, -p.z);
            palette = vertexColor;
            gl_Position = mvp * vec4(p, 1.0);
        }
        """;

    private const string Prelude = """
        #version 330
        #define float2 vec2
        #define float3 vec3
        #define float4 vec4
        #define frac fract
        #define lerp mix
        #define saturate(x) clamp(x, 0.0, 1.0)
        #define COAST_ATAN atan
        #define COAST_FWIDTH fwidth
        in vec3 scenePosition;
        in vec4 palette;
        uniform sampler2D texture0;
        uniform sampler2D texture1;
        uniform sampler2D sandMap;
        uniform sampler2D waveMap;
        uniform sampler2D reflectionMap;
        uniform vec4 reflectionProjection;
        uniform vec4 shadeProjection;
        uniform vec3 coastEye;
        uniform float coastTime;
        uniform int skyPass;
        out vec4 finalColor;
        float SampleGroveShade(vec2 p) { return texture(texture1, (p - shadeProjection.xy) * shadeProjection.zw).r; }
        vec3 SampleCoastalSky(vec2 uv) { return texture(texture0, uv).rgb; }
        vec3 SampleSand(vec2 uv) { return texture(sandMap,uv).rgb; }
        vec3 SampleWaves(vec2 uv) { return texture(waveMap,uv).rgb*2.0-1.0; }
        vec4 SampleReflectionTerrain(vec2 p) { return textureLod(reflectionMap,(p-reflectionProjection.xy)*reflectionProjection.zw,0.0); }

        """;

    private const string Main = """

        void main()
        {
            vec3 color = skyPass == 1 ? coastSky(normalize(scenePosition), coastTime)
                : coastTerrain(scenePosition, coastEye, palette.rgb, palette.a * 255.0, coastTime);
            finalColor = vec4(color, 1.0);
        }
        """;
}
