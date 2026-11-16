using System.Numerics;
using FC.Core;
using Raylib_cs;

namespace CoastalFlight;

internal sealed class TouchField : IDisposable
{
    private readonly Shader shader;
    private readonly int phase, back, tint, axis;

    public TouchField()
    {
        using var input = typeof(TouchField).Assembly.GetManifestResourceStream("CoastalFlight.PointField")
            ?? throw new FileNotFoundException("Missing point field shader");
        using var reader = new StreamReader(input);
        const string prelude = """
            #version 330
            #define float2 vec2
            #define float3 vec3
            #define float4 vec4
            #define lerp mix
            uniform float pointPhase;
            uniform float backTouch;
            uniform vec3 fieldTint;
            uniform vec2 poleAxis;
            in vec2 fragTexCoord;
            out vec4 finalColor;

            """;
        shader = Raylib.LoadShaderFromMemory(null, prelude + reader.ReadToEnd() +
            "\nvoid main() { finalColor = pointField(fragTexCoord, pointPhase, backTouch, fieldTint, poleAxis); }");
        if (shader.Id == 0 || shader.Id == Rlgl.GetShaderIdDefault())
            throw new InvalidOperationException("Point field shader did not compile");
        phase = Raylib.GetShaderLocation(shader, "pointPhase");
        back = Raylib.GetShaderLocation(shader, "backTouch");
        tint = Raylib.GetShaderLocation(shader, "fieldTint");
        axis = Raylib.GetShaderLocation(shader, "poleAxis");
    }

    public void Draw(FlightSession flight, Camera3D camera, int pilotIndex)
    {
        if (flight.PointKind == PracticePoint.None) return;
        bool onFlyer = flight.PointKind == PracticePoint.Back;
        float radius = onFlyer ? 2.0f : 3.05f;
        var center = CoastalScene.ToRenderer(flight.PointPosition);
        var forward = Vector3.Normalize(camera.Target - camera.Position);
        var right = Vector3.Normalize(Vector3.Cross(forward,camera.Up));
        var up = Vector3.Cross(right, forward);
        var poleAxis = new Vector2(right.Y, up.Y) * (PracticeCourse.MarkerHeight * .5f / radius);
        if (onFlyer)
        {
            right = CoastalScene.ToRenderer(Vector3.Cross(flight.PointUp, flight.PointNormal));
            up = CoastalScene.ToRenderer(flight.PointUp);
            center += CoastalScene.ToRenderer(flight.PointNormal) * .28f;
        }
        else center -= forward * (PracticeCourse.MarkerRadius + .5f * PracticeCourse.MarkerHeight * Math.Abs(forward.Y));
        int scorer = flight.OpponentScored ? (pilotIndex + 1) % Pilots.Count : pilotIndex;
        int rgb = Pilots.Get(scorer).ContrailRgb;
        var color = new Vector3((rgb >> 16) & 255, (rgb >> 8) & 255, rgb & 255) / 255f;
        Raylib.SetShaderValue(shader, tint, color, ShaderUniformDataType.Vec3);
        Raylib.SetShaderValue(shader, axis, poleAxis, ShaderUniformDataType.Vec2);
        Raylib.SetShaderValue(shader, phase, flight.PointAge / FlightSession.PointDuration, ShaderUniformDataType.Float);
        Raylib.SetShaderValue(shader, back, onFlyer ? 1f : 0f, ShaderUniformDataType.Float);
        Raylib.BeginShaderMode(shader);
        Rlgl.DisableDepthMask();
        Rlgl.Begin((int)DrawMode.Quads);
        Corner(-1,-1); Corner(1,-1); Corner(1,1); Corner(-1,1);
        Rlgl.End();
        Rlgl.DrawRenderBatchActive();
        Rlgl.EnableDepthMask();
        Raylib.EndShaderMode();

        void Corner(float x, float y)
        {
            var p = center + (x * right + y * up) * radius;
            Rlgl.TexCoord2f((x+1)*.5f, (y+1)*.5f);
            Rlgl.Vertex3f(p.X,p.Y,p.Z);
        }
    }

    public void Dispose() => Raylib.UnloadShader(shader);
}
