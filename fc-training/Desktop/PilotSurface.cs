using System.Numerics;
using Raylib_cs;

namespace CoastalFlight;

internal sealed class PilotSurface : IDisposable
{
    private readonly Material material;
    private readonly int bodyLocation, flowLocation, propulsionLocation, dynamicsLocation, turnLocation, pilotLocation, eyeLocation;

    private const string Types = """
        #version 330
        #define float2 vec2
        #define float3 vec3
        #define float4 vec4
        #define lerp mix

        """;
    private const string Vertex = """

        in vec3 vertexPosition;
        in vec2 vertexTexCoord;
        in vec3 vertexNormal;
        uniform mat4 matModel;
        in vec4 vertexColor;
        uniform mat4 mvp;
        uniform vec3 eyePosition;
        uniform vec4 body, flow, propulsion, dynamics, turn;
        uniform float pilot;
        out vec3 color;
        out vec3 local;
        out float skinTag;
        out vec2 hairUV;
        out vec3 normal;
        out float sunlight;
        out float facing;
        void main() {
            local = vec3(vertexPosition.xy, -vertexPosition.z);
            color = vertexColor.rgb;
            skinTag = round(vertexColor.a * 255.0);
            hairUV = vertexTexCoord;
            normal = vec3(vertexNormal.xy, -vertexNormal.z);
            vec3 posedNormal = normal;
            vec3 p = pilotAnimate(local, posedNormal, skinTag, body, flow, propulsion, dynamics, turn, pilot);
            vec3 worldNormal = mat3(matModel) * vec3(posedNormal.xy,-posedNormal.z);
            sunlight = dot(worldNormal, vec3(-.48,.79,-.38));
            facing = dot(worldNormal, normalize(eyePosition - (matModel * vec4(p.xy,-p.z,1.0)).xyz));
            gl_Position = mvp * vec4(p.xy, -p.z, 1.0);
        }
        """;
    private const string Fragment = """

        uniform sampler2D texture0, texture1, texture2;
        uniform vec4 flow;
        in vec3 color;
        in vec3 local;
        in float skinTag;
        in vec2 hairUV;
        in vec3 normal;
        in float sunlight;
        in float facing;
        uniform float pilot;
        out vec4 finalColor;
        void main() {
            vec3 result = color;
            int face = int(round(skinTag)) - 100;
            if (face >= 0 && face < 4) {
                vec2 uv = pilotFaceUV(local, face);
                vec3 paint = texture(texture0, uv).rgb;
                vec3 mouth = pilotMouthSample(uv,face,flow.w);
                if (mouth.z > .0) paint = mix(paint,texture(texture0,mouth.xy).rgb,mouth.z);
                float blink = pilotBlink(flow.z,face);
                paint = eyelidPaint(paint,uv,face,blink);
                result = pilotSkin(color, paint, local, normalize(normal), sunlight, facing, blink, hairUV.y, face);
            }
            else if (round(skinTag) == 31.0) {
                result = pilotNeck(local, sunlight);
            }
            else if (hairUV.x > .001) {
                vec3 paint = texture(texture1, hairUV).rgb;
                vec3 crown = texture(texture2, crownPaintUV(local, pilot)).rgb;
                result = pilotHair(color, paint, hairUV, sunlight, pilot, crown, local);
            }
            else if (skinTag < 100.0 || skinTag > 220.0) {
                result = pilotUniform(result,local,normalize(normal),round(skinTag),sunlight,pilot);
            }
            finalColor = vec4(result,1.0);
        }
        """;

    internal PilotSurface()
    {
        var shader = Raylib.LoadShaderFromMemory(Types + ReadShader("PilotRig") + Vertex,
            Types + ReadShader("PilotFabric") + ReadShader("PilotFace") + ReadShader("PilotHair") + Fragment);
        if (shader.Id == 0 || shader.Id == Rlgl.GetShaderIdDefault())
            throw new InvalidOperationException("The pilot shader did not compile.");
        var skin = Raylib.LoadMaterialDefault();
        skin.Shader = shader;
        Raylib.SetMaterialTexture(ref skin, MaterialMapIndex.Albedo, PilotArt.LoadTexture("PilotFaces.jpg"));
        // The second material texture slot is bound by DrawMesh for the hair paint.
        Raylib.SetMaterialTexture(ref skin, MaterialMapIndex.Metalness, PilotArt.LoadTexture("AsukaHair.jpg"));
        Raylib.SetMaterialTexture(ref skin, MaterialMapIndex.Normal, PilotArt.LoadTexture("PilotPortraits.jpg"));
        Raylib.SetShaderValue(shader, Raylib.GetShaderLocation(shader, "texture2"), (int)MaterialMapIndex.Normal, ShaderUniformDataType.Int);
        material = skin;
        bodyLocation = Raylib.GetShaderLocation(shader, "body");
        flowLocation = Raylib.GetShaderLocation(shader, "flow");
        propulsionLocation = Raylib.GetShaderLocation(shader, "propulsion");
        dynamicsLocation = Raylib.GetShaderLocation(shader, "dynamics");
        turnLocation = Raylib.GetShaderLocation(shader, "turn");
        pilotLocation = Raylib.GetShaderLocation(shader, "pilot");
        eyeLocation = Raylib.GetShaderLocation(shader, "eyePosition");
    }

    private static string ReadShader(string name)
    {
        using var stream = typeof(PilotSurface).Assembly.GetManifestResourceStream("CoastalFlight." + name + ".hlsl")
            ?? throw new FileNotFoundException(name);
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    internal void SetEye(Vector3 position)
        => Raylib.SetShaderValue(material.Shader, eyeLocation, position, ShaderUniformDataType.Vec3);

    internal void Draw(Mesh mesh, Matrix4x4 transform, int pilot, Vector4 body, Vector4 flow, Vector4 propulsion,
        Vector4 dynamics, Vector4 turn)
    {
        Raylib.SetShaderValue(material.Shader, bodyLocation, body, ShaderUniformDataType.Vec4);
        Raylib.SetShaderValue(material.Shader, flowLocation, flow, ShaderUniformDataType.Vec4);
        Raylib.SetShaderValue(material.Shader, propulsionLocation, propulsion, ShaderUniformDataType.Vec4);
        Raylib.SetShaderValue(material.Shader, dynamicsLocation, dynamics, ShaderUniformDataType.Vec4);
        Raylib.SetShaderValue(material.Shader, turnLocation, turn, ShaderUniformDataType.Vec4);
        Raylib.SetShaderValue(material.Shader, pilotLocation, (float)pilot, ShaderUniformDataType.Float);
        Raylib.DrawMesh(mesh, material, transform);
    }

    public void Dispose() => Raylib.UnloadMaterial(material);
}
