using System;
using System.Numerics;

namespace FC.Core
{
    public static partial class PracticeFlyer
    {
        private sealed partial class Figure
        {
            private const float Tau = (float)(2 * Math.PI);
            private static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
            private static float Sin(float a) => (float)Math.Sin(a);
            private static float Cos(float a) => (float)Math.Cos(a);

            private struct Section
            {
                public Vector3 Center;
                public float Width, Depth;
                public byte Flex;
            }

            private static Section Ring(Vector3 point, float width, float depth, byte flex = 255) =>
                new Section { Center = point, Width = width, Depth = depth, Flex = flex };

            private static int Shade(int rgb, float light)
            {
                int red = Math.Min(255, (int)((rgb >> 16) * light));
                int green = Math.Min(255, (int)(((rgb >> 8) & 255) * light));
                int blue = Math.Min(255, (int)((rgb & 255) * light));
                return red << 16 | green << 8 | blue;
            }

            // UV (0,0) is unpainted. Painted panels carry canonical top-left texture coordinates.
            private readonly struct Vertex
            {
                public readonly CoastVertex Data;
                public readonly Vector2 UV;
                public readonly Vector3 Normal;
                public Vertex(Vector3 point, int color, byte tag, Vector2 uv = default, Vector3 normal = default)
                {
                    Data = new CoastVertex(point, color, tag);
                    UV = uv;
                    Normal = normal;
                }
            }

            private Vertex Lit(Vector3 p, Vector3 normal, int rgb, byte flex = 255, Vector2 uv = default)
            {
                float sun = normal.Y * .82f - normal.X * .36f + normal.Z * .26f;
                float level = sun < -.45f ? .73f : sun < -.1f ? .83f : sun < .42f ? .93f : 1f;
                return new Vertex(p, Shade(rgb, level), flex == 255 ? bone : flex, uv, normal);
            }

            private void Tri(Vertex a, Vertex b, Vertex c)
            {
                Vertices.Add(a.Data); Vertices.Add(b.Data); Vertices.Add(c.Data);
                Normals.Add(a.Normal); Normals.Add(b.Normal); Normals.Add(c.Normal);
                PaintUV.Add(a.UV); PaintUV.Add(b.UV); PaintUV.Add(c.UV);
            }

            private void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, int color)
            {
                var cross = Vector3.Cross(b-a, c-a);
                var n = cross.LengthSquared() > 1e-12f ? Vector3.Normalize(cross) : Vector3.UnitY;
                var first = new Vertex(a, color, bone, default, n);
                var third = new Vertex(c, color, bone, default, n);
                Tri(first, new Vertex(b, color, bone, default, n), third);
                Tri(first, third, new Vertex(d, color, bone, default, n));
            }

            // Profile rings permit continuous shaped limbs, tapered locks and hard cuff edges.
            private void Sweep(int color, int sides, params Section[] sections) =>
                Sweep(color, sides, Vector2.Zero, sections);

            private void Sweep(int color, int sides, Vector2 hairPatch, Section[] sections)
            {
                var previous = new Vertex[sides];
                var current = new Vertex[sides];
                var previousTangent = Vector3.Normalize(sections[1].Center - sections[0].Center);
                var across = Math.Abs(previousTangent.X) > .93f ? Vector3.UnitZ : Vector3.UnitX;
                for (int k = 0; k < sections.Length; k++)
                {
                    var part = sections[k];
                    var tangent = Vector3.Normalize(sections[Math.Min(k + 1, sections.Length - 1)].Center -
                        sections[Math.Max(k - 1, 0)].Center);
                    across = Vector3.Normalize(across - tangent * Vector3.Dot(tangent, across));
                    var above = Vector3.Normalize(Vector3.Cross(tangent, across));
                    for (int j = 0; j < sides; j++)
                    {
                        float a = j * Tau / sides, u = Cos(a), v = Sin(a);
                        var normal = Vector3.Normalize(across * (u / part.Width) + above * (v / part.Depth));
                        var uv = hairPatch.Y > 0 ? new Vector2(hairPatch.X + hairPatch.Y * u,
                            .025f + .95f * k / (sections.Length - 1f)) : Vector2.Zero;
                        current[j] = Lit(part.Center + across * (u * part.Width) + above * (v * part.Depth), normal, color, part.Flex, uv);
                    }
                    for (int j = 0; j < sides; j++)
                    {
                        int next = (j + 1) % sides;
                        if (k == 0) Tri(Lit(part.Center, -tangent, color, part.Flex, current[j].UV), current[next], current[j]);
                        else
                        {
                            Tri(previous[j], previous[next], current[next]);
                            Tri(previous[j], current[next], current[j]);
                        }
                        if (k == sections.Length - 1)
                            Tri(Lit(part.Center, tangent, color, part.Flex, current[j].UV), current[j], current[next]);
                    }
                    var swap = previous; previous = current; current = swap;
                }
            }

            private void Braid(int color, float radius, params Vector3[] points)
            {
                var rings = new Section[points.Length];
                for (int i = 0; i < points.Length; i++) rings[i] = Ring(points[i], radius, radius);
                Sweep(color, 7, rings);
            }

            private void Strip(int color, Vector3 root, Vector3 middle, Vector3 tip, float width, float middleWidth)
            {
                Sweep(color, 8, Ring(root, width, .008f, bone == 30 ? (byte)160 : (byte)70),
                    Ring(middle, middleWidth, .007f, bone == 30 ? (byte)178 : (byte)76),
                    Ring(tip, .003f, .002f, bone == 30 ? (byte)220 : (byte)90));
            }

            private void Orb(Vector3 c, Vector3 radius, int color)
            {
                const int bands = 12, sides = 20;
                var rings = new Section[bands + 1];
                for (int i = 0; i <= bands; i++)
                {
                    float a = (i / (float)bands - .5f) * (float)Math.PI;
                    float scale = Math.Max(.002f, Cos(a));
                    rings[i] = Ring(c + Vector3.UnitY * (Sin(a) * radius.Y), radius.X * scale, radius.Z * scale);
                }
                Sweep(color, sides, rings);
            }
        }
    }
}
