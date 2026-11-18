using System.Numerics;
using FC.Core;
using Raylib_cs;

namespace CoastalFlight;

internal sealed class CoastalScene : IDisposable
{
    private readonly Mesh coast;
    private readonly Mesh[] flyers = new Mesh[Pilots.Count];
    private readonly Mesh sky;
    private readonly CoastalAtmosphere atmosphere;
    private readonly PaintedGrove grove = new();
    private readonly TouchField pointField = new();
    private readonly PilotSurface pilotSkin = new();
    private static readonly Color Yellow = new(255, 211, 58);
    private static readonly Color BuoyFitting = new(68, 70, 69);

    public CoastalScene()
    {
        coast = UploadGeometry(Coast.Build());
        for (int i = 0; i < flyers.Length; i++)
        {
            var figure = PracticeFlyer.Build(i, out var paintUv, out var normals);
            flyers[i] = UploadGeometry(figure, paintUv, normals);
        }
        sky = CreateSky();
        atmosphere = new CoastalAtmosphere();
        Rlgl.SetClipPlanes(0.2, 7500);
    }

    private static Mesh UploadGeometry(CoastVertex[] geometry, Vector2[]? paintUv = null, Vector3[]? normals = null)
    {
        return Upload(geometry.Length, index =>
        {
            var vertex = geometry[index];
            return (ToRenderer(vertex.Position), new Color(vertex.R, vertex.G, vertex.B, vertex.SurfaceTag));
        }, paintUv, normals);
    }

    // Raylib's camera faces -Z. Reflecting world Z preserves +X as the pilot's right.
    internal static Vector3 ToRenderer(Vector3 position) => new(position.X, position.Y, -position.Z);

    public static Camera3D Camera(FlightSession session, bool thirdPerson, float followDistance = FlightSession.DefaultFollowDistance, bool freeLook = false)
    {
        session.GetView(thirdPerson, followDistance, freeLook, out var eye, out var target);
        return new Camera3D
        {
            Position = ToRenderer(eye),
            Target = ToRenderer(target),
            Up = ToRenderer(session.ViewUp),
            FovY = thirdPerson ? 62 : 88,
            Projection = CameraProjection.Perspective
        };
    }

    public void Draw(Camera3D camera, FlightSession session, bool thirdPerson, int pilotIndex)
    {
        Raylib.BeginMode3D(camera);
        Rlgl.DisableBackfaceCulling();
        // raylib Matrix expects translation in its last column; System.Numerics uses the last row.
        atmosphere.Draw(sky, coast, camera);
        grove.Draw(camera);
        DrawCourse(session);
        pilotSkin.SetEye(camera.Position);
        if (thirdPerson) DrawFlyer(pilotIndex, session.Position, session.Forward, session.Up, session.Pose.Body, session.Pose.Flow,
            session.Pose.Propulsion, session.Pose.Dynamics, session.Pose.Turn, session.ClinchRoll);
        if (session.HasOpponent)
        {
            int partner = (pilotIndex + 1) % Pilots.Count;
            DrawFlyer(partner, session.PartnerPosition, session.PartnerForward, Vector3.UnitY, session.PartnerBody, session.PartnerFlow,
                session.PartnerPropulsion, session.PartnerDynamics, session.PartnerTurn, session.PartnerClinchRoll);
            if (!session.Spectating) DrawTrail(camera, session.PartnerTrail, session.PartnerHeel, Pilots.Get(partner).ContrailRgb);
        }
        if (session.Spectating)
        {
            Rlgl.DrawRenderBatchActive();
            Rlgl.DisableDepthMask();
            Rlgl.Begin((int)DrawMode.Quads);
            float elapsed = 600f - session.MatchSecondsLeft;
            ExhibitionTrail.Draw(session.PartnerTrail, session.PartnerHeel, ShoreView.Eye, (pilotIndex+1)%Pilots.Count, elapsed, 24, WakeVertex);
            ExhibitionTrail.Draw(session.HeelTrail, session.HeelTrailTip, ShoreView.Eye, pilotIndex, elapsed, 30, WakeVertex);
            Rlgl.End();
            Rlgl.DrawRenderBatchActive();
            Rlgl.EnableDepthMask();
        }
        else DrawTrail(camera, session.HeelTrail, session.HeelTrailTip, Pilots.Get(pilotIndex).ContrailRgb);
        pointField.Draw(session, camera, pilotIndex);
        Raylib.EndMode3D();
        Rlgl.EnableBackfaceCulling();
    }

    internal static Camera3D ShoreCamera(FlightSession session, float zoom)
    {
        ShoreView.Frame(session, (float)Raylib.GetScreenWidth() / Raylib.GetScreenHeight(), zoom, out var target, out var fov);
        return new Camera3D(ToRenderer(ShoreView.Eye), ToRenderer(target), Vector3.UnitY, fov, CameraProjection.Perspective);
    }

    private static void WakeVertex(Vector3 p, int rgb, byte opacity)
    {
        Rlgl.Color4ub((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, opacity);
        Rlgl.Vertex3f(p.X, p.Y, -p.Z);
    }

    private void DrawFlyer(int pilotIndex, Vector3 position, Vector3 forward, Vector3 up, Vector4 body, Vector4 flow,
        Vector4 propulsion, Vector4 dynamics, Vector4 turn, float clinchRoll)
    {
        if (clinchRoll > 0f)
            up = Vector3.Transform(up, Quaternion.CreateFromAxisAngle(forward, MathF.PI * clinchRoll));
        var transform = Matrix4x4.CreateWorld(ToRenderer(position), ToRenderer(forward), ToRenderer(up));
        pilotSkin.Draw(flyers[pilotIndex], Matrix4x4.Transpose(transform), pilotIndex, body, flow, propulsion, dynamics, turn);
    }

    private static void DrawTrail(Camera3D camera, IReadOnlyList<Vector3> trail, Vector3 worldTip, int rgb)
    {
        if (trail.Count == 0) return;
        var tip = ToRenderer(worldTip);
        int red = rgb >> 16, green = (rgb >> 8) & 255, blue = rgb & 255;
        Vector3 Point(int index) => index < trail.Count ? ToRenderer(trail[index]) : tip;
        var previous = Point(0);
        var edge = Vector3.Zero;
        var sight = Vector3.Normalize(camera.Target - camera.Position);
        Rlgl.DrawRenderBatchActive();
        Rlgl.DisableDepthMask();
        Rlgl.Begin((int)DrawMode.Quads);
        for (int i = 1; i <= trail.Count; i++)
        {
            Vector3 current = Point(i);
            if (Vector3.DistanceSquared(current, previous) < .00001f) continue;
            var next = i < trail.Count ? Point(i + 1) : current;
            var tangent = next - previous;
            // A view-facing strip stays visible while climbing or rolling, including vertical flight.
            var side = Vector3.Cross(tangent, camera.Position - current);
            if (side.LengthSquared() < .00001f) side = Vector3.Cross(tangent, camera.Up);
            if (side.LengthSquared() < .00001f) side = camera.Up;
            if (Vector3.Dot(side, edge) < 0) side = -side;
            float progress = (float)i / trail.Count;
            // Prevent a ribbon that passes inches from the camera from filling the entire screen.
            float depth = Math.Abs(Vector3.Dot(current - camera.Position, sight));
            float halfWidth = Math.Min(.025f + .15f * progress, Math.Max(.008f, depth * .022f));
            halfWidth *= .22f + .78f * Math.Min(1f, Vector3.Distance(current, tip) / 1.4f);
            var nextEdge = Vector3.Normalize(side) * halfWidth;
            int alpha = 50 + (int)(190 * progress);
            var feather = new Color(red, green, blue, 0);
            var dye = new Color(red, green, blue, alpha);
            var core = new Color(204 + red / 5, 204 + green / 5, 204 + blue / 5, alpha);
            Band(previous, current, edge, nextEdge, -1, -.44f, feather, dye);
            Band(previous, current, edge, nextEdge, -.44f, 0, dye, core);
            Band(previous, current, edge, nextEdge, 0, .44f, core, dye);
            Band(previous, current, edge, nextEdge, .44f, 1, dye, feather);
            previous = current;
            edge = nextEdge;
        }
        Rlgl.End();
        Rlgl.DrawRenderBatchActive();
        Rlgl.EnableDepthMask();
    }

    private static void Band(Vector3 start, Vector3 end, Vector3 startEdge, Vector3 endEdge,
        float left, float right, Color leftColor, Color rightColor)
    {
        static void Vertex(Vector3 point, Color color)
        {
            Rlgl.Color4ub(color.R, color.G, color.B, color.A);
            Rlgl.Vertex3f(point.X, point.Y, point.Z);
        }
        Vertex(start + startEdge * left, leftColor);
        Vertex(end + endEdge * left, leftColor);
        Vertex(end + endEdge * right, rightColor);
        Vertex(start + startEdge * right, rightColor);
    }

    private static void DrawCourse(FlightSession session)
    {
        var buoys = FlightSession.Buoys;
        Vector3 center = Vector3.Zero;
        foreach (var buoy in buoys) center += buoy;
        center /= buoys.Count;
        for (int i = 0; i < buoys.Count; i++)
        {
            var start = buoys[i];
            var end = buoys[(i + 1) % buoys.Count];
            Raylib.DrawLine3D(ToRenderer(start), ToRenderer(end), new Color(245, 211, 100, 165));
            Raylib.DrawLine3D(ToRenderer(center + (start - center) * PracticeCourse.PerimeterScale),
                ToRenderer(center + (end - center) * PracticeCourse.PerimeterScale), new Color(72, 165, 135, 96));

            var p = ToRenderer(start);
            var half = Vector3.UnitY * (PracticeCourse.MarkerHeight / 2);
            float radius = PracticeCourse.MarkerRadius;
            bool active = !session.ChaseDrill && i == session.NextBuoyIndex;
            Raylib.DrawCylinderEx(p - half, p + half, radius, radius, 10, active ? new Color(255, 241, 118) : Yellow);
            for (int sign = -1; sign <= 1; sign += 2)
                Raylib.DrawCylinderEx(p + sign * half * .85f, p + sign * half, radius + .01f, radius * .9f, 10, BuoyFitting);
            Raylib.DrawCylinderEx(p - half * .035f, p + half * .035f, radius + .012f, radius + .012f, 10, BuoyFitting);
        }
    }

    private static Mesh Upload(int count, Func<int, (Vector3 Position, Color Color)> vertex, Vector2[]? paintUv = null, Vector3[]? normals = null)
    {
        var mesh = new Mesh(count, count / 3);
        mesh.AllocVertices();
        mesh.AllocColors();
        var positions = mesh.VerticesAs<Vector3>();
        var colors = mesh.ColorsAs<Color>();
        for (int i = 0; i < count; i++)
        {
            var value = vertex(i);
            positions[i] = value.Position;
            colors[i] = value.Color;
        }
        if (paintUv != null)
        {
            mesh.AllocTexCoords();
            paintUv.AsSpan().CopyTo(mesh.TexCoordsAs<Vector2>());
            mesh.AllocNormals();
            var mapped = mesh.NormalsAs<Vector3>();
            for (int i = 0; i < count; i++) mapped[i] = ToRenderer(normals![i]);
        }
        Raylib.UploadMesh(ref mesh, false);
        return mesh;
    }

    private static Mesh CreateSky()
    {
        // A camera-centred dome keeps the colour gradient aligned with the horizon during rolls.
        const int slices = 40, bands = 22;
        int[] xCorners = [0, 1, 1, 0, 1, 0], yCorners = [0, 0, 1, 0, 1, 1];
        return Upload(slices * bands * 6, index =>
        {
            int cell = index / 6, corner = index % 6;
            float azimuth = (cell % slices + xCorners[corner]) * MathF.Tau / slices;
            float angle = (cell / slices + yCorners[corner]) * MathF.PI / bands - MathF.PI / 2;
            var direction = new Vector3(MathF.Cos(azimuth) * MathF.Cos(angle), MathF.Sin(angle),
                MathF.Sin(azimuth) * MathF.Cos(angle));
            return (direction * 6500, Color.White);
        });
    }

    public void Dispose()
    {
        Raylib.UnloadMesh(coast);
        foreach (var flyer in flyers) Raylib.UnloadMesh(flyer);
        Raylib.UnloadMesh(sky);
        atmosphere.Dispose();
        grove.Dispose();
        pointField.Dispose();
        pilotSkin.Dispose();
    }
}
