using System;
using System.Collections.Generic;
using System.Numerics;

namespace FC.Core
{
    public struct CoastVertex
    {
        public readonly Vector3 Position;
        public readonly byte R, G, B, SurfaceTag;
        internal CoastVertex(Vector3 position, int rgb, byte surfaceTag = 255)
        {
            Position = position;
            SurfaceTag = surfaceTag;
            R = (byte)(rgb >> 16);
            G = (byte)(rgb >> 8);
            B = (byte)rgb;
        }
    }

    /// <summary>Static, unlit, two-sided landscape geometry in meters, with Y up and +Z out to sea.</summary>
    public static class Coast
    {
        private static readonly Lazy<IslandTerrain> IslandMesh = new Lazy<IslandTerrain>(() => new IslandTerrain());
        /// <summary>Top of the beach, water or mountainous terrain at world coordinates, in meters.</summary>
        public static float GroundHeight(float x, float z)
        {
            return Math.Max(Landscape.BeachHeight(x, z), IslandMesh.Value.HeightAt(x, z));
        }

        // Both clients plant the same tree silhouettes at ground level. Heights include the trunk.
        public static IReadOnlyList<Vector3> TreeBases { get; }
        public static IReadOnlyList<float> TreeHeights { get; }

        static Coast()
        {
            var roots = new List<Vector3>();
            var heights = new List<float>();
            var seed = new Random(1539);
            float Between(float low, float high) => low + (high - low) * (float)seed.NextDouble();
            void Plant(float x, float z, float height)
            {
                roots.Add(new Vector3(x, Landscape.BeachHeight(x, z), z));
                heights.Add(height);
            }

            // Tall windbreak behind the beach, with a gap around the small training hut.
            for (int i = 0; i < 110; i++)
            {
                float x = Between(-380, 410);
                Plant(x, Landscape.Shore(x) - Between(85, 143), Between(7, 16));
            }
            for (int i = 0; i < 34; i++)
            {
                float x = Between(33, 115);
                Plant(x, Landscape.Shore(x) - Between(19, 54), Between(4, 12));
            }
            // Small wind-twisted trees follow the island contours and break up the distant ridgeline.
            for (int i = 0; i < 128; i++)
            {
                bool west = i % 2 == 0;
                float x = (west ? -490 : 670) + Between(-244, 244);
                float z = (west ? 460 : 680) + Between(-158, 158);
                float ground = IslandMesh.Value.HeightAt(x, z);
                if (ground < 4) continue;
                roots.Add(new Vector3(x, ground - 0.45f, z));
                heights.Add(Between(3.8f, 10));
            }
            // Groups of edge trees surround taller canopies, leaving clearings between stands.
            for (int stand = 0; stand < 42; stand++)
            {
                float cx = Between(-630, 680);
                float cz = Landscape.Shore(cx) - Between(103, 235);
                for (int tree = 0; tree < 12; tree++)
                {
                    float angle = Between(0, 2f * (float)Math.PI);
                    float radius = (float)Math.Sqrt(seed.NextDouble());
                    float x = cx + 33 * radius * (float)Math.Cos(angle);
                    float z = cz + 20 * radius * (float)Math.Sin(angle);
                    if (z < ShadeProjection.Y + 20) continue;
                    Plant(x, z, Between(7, 12) + 7 * (1 - radius));
                }
            }
            TreeBases = roots.AsReadOnly();
            TreeHeights = heights.AsReadOnly();
        }

        // One texel per metre covers every grove. Both clients project this static visibility map
        // onto the actual terrain, so slopes receive a soft shadow without coplanar overlay meshes.
        public const int ShadeWidth = 1792, ShadeHeight = 1280;
        public static readonly Vector4 ShadeProjection = new Vector4(-816, -320, 1f / ShadeWidth, 1f / ShadeHeight);

        public static byte[] BuildTreeShade()
        {
            var shade = new byte[ShadeWidth * ShadeHeight];
            for (int i = 0; i < TreeBases.Count; i++)
            {
                Vector3 foot = TreeBases[i];
                float h = TreeHeights[i];
                float x = foot.X - ShadeProjection.X, z = foot.Z - ShadeProjection.Y;
                int left = Math.Max(0, (int)(x - h)), right = Math.Min(ShadeWidth - 1, (int)(x + h * 1.7f));
                int bottom = Math.Max(0, (int)(z - h * 1.7f)), top = Math.Min(ShadeHeight - 1, (int)(z + h));
                for (int row = bottom; row <= top; row++)
                {
                    for (int col = left; col <= right; col++)
                    {
                        float dx = (col + 0.5f - x) / h;
                        float dz = (row + 0.5f - z) / h;
                        float along = dx * 0.62f - dz * 0.78f;
                        float across = dx * 0.78f + dz * 0.62f;
                        float reach = (along - 0.38f) / 0.76f;
                        float width = across / 0.41f;
                        float canopy = Math.Max(0, 1 - reach * reach - width * width);
                        canopy *= 0.79f + 0.21f * (float)Math.Sin(11 * along + i) * (float)Math.Cos(14 * across - i);
                        float root = Math.Max(0, 1 - 12 * dx * dx - 12 * dz * dz);
                        int index = row * ShadeWidth + col;
                        float opacity = Math.Min(1, canopy * 0.82f + 0.49f * root * root);
                        shade[index] = Math.Max(shade[index], (byte)(255 * opacity));
                    }
                }
            }
            return shade;
        }

        // RGB stores the terrain palette, A stores the height in metres. Reflections query the
        // actual islands so their image follows the observer around the bay.
        public const int ReflectionSize = 512;
        public static readonly Vector4 ReflectionProjection = new Vector4(-2048, -1152, 1f / 4096f, 1f / 4096f);

        public static byte[] BuildReflectionMap()
        {
            var pixels = new byte[ReflectionSize * ReflectionSize * 4];
            var vertices = IslandMesh.Value.Vertices;
            Vector3 Texel(Vector3 v) => new Vector3((v.X - ReflectionProjection.X) * ReflectionProjection.Z * ReflectionSize,
                v.Y, (v.Z - ReflectionProjection.Y) * ReflectionProjection.W * ReflectionSize);
            for (int i = 0; i < vertices.Length; i += 3)
            {
                var a = Texel(vertices[i].Position);
                var b = Texel(vertices[i + 1].Position);
                var c = Texel(vertices[i + 2].Position);
                var ab = b - a;
                var ac = c - a;
                float det = ab.X * ac.Z - ab.Z * ac.X;
                if (Math.Abs(det) < .000001f) continue;
                int x0 = Math.Max(0, (int)Math.Floor(Math.Min(a.X, Math.Min(b.X, c.X))));
                int x1 = Math.Min(ReflectionSize - 1, (int)Math.Ceiling(Math.Max(a.X, Math.Max(b.X, c.X))));
                int z0 = Math.Max(0, (int)Math.Floor(Math.Min(a.Z, Math.Min(b.Z, c.Z))));
                int z1 = Math.Min(ReflectionSize - 1, (int)Math.Ceiling(Math.Max(a.Z, Math.Max(b.Z, c.Z))));
                for (int z = z0; z <= z1; z++)
                for (int x = x0; x <= x1; x++)
                {
                    float dx = x + .5f - a.X, dz = z + .5f - a.Z;
                    float s = (dx * ac.Z - dz * ac.X) / det, t = (ab.X * dz - ab.Z * dx) / det;
                    if (s < 0 || t < 0 || s + t > 1) continue;
                    int j = 4 * (z * ReflectionSize + x);
                    float height = a.Y + s * ab.Y + t * ac.Y;
                    if (height <= pixels[j + 3]) continue;
                    pixels[j + 3] = (byte)Math.Min(255, (int)(height + .5f));
                    pixels[j] = vertices[i].R;
                    pixels[j + 1] = vertices[i].G;
                    pixels[j + 2] = vertices[i].B;
                }
            }
            return pixels;
        }

        public static CoastVertex[] Build()
        {
            var mesh = new Landscape();
            mesh.BeachAndSea();
            mesh.Vertices.AddRange(IslandMesh.Value.Vertices);
            mesh.Treeline();
            mesh.ClubHut();

            return mesh.Vertices.ToArray();
        }

        // Index the same triangles we draw. The flight loop only visits the local cluster of slopes.
        private sealed class IslandTerrain
        {
            public readonly CoastVertex[] Vertices;
            private readonly Dictionary<(int, int), List<int>> cells = new Dictionary<(int, int), List<int>>();
            private static int Cell(float coordinate) => (int)Math.Floor(coordinate / 48f);
            public IslandTerrain()
            {
                var mesh = new Landscape();
                mesh.Islands();
                Vertices = mesh.Vertices.ToArray();
                for (int i = 0; i < Vertices.Length; i += 3)
                {
                    Vector3 a = Vertices[i].Position, b = Vertices[i + 1].Position, c = Vertices[i + 2].Position;
                    int minX = Cell(Math.Min(a.X, Math.Min(b.X, c.X))), maxX = Cell(Math.Max(a.X, Math.Max(b.X, c.X)));
                    int minZ = Cell(Math.Min(a.Z, Math.Min(b.Z, c.Z))), maxZ = Cell(Math.Max(a.Z, Math.Max(b.Z, c.Z)));
                    for (int x = minX; x <= maxX; x++)
                    {
                        for (int z = minZ; z <= maxZ; z++)
                        {
                            if (!cells.TryGetValue((x, z), out var indices))
                            {
                                indices = new List<int>();
                                cells.Add((x, z), indices);
                            }

                            indices.Add(i);
                        }
                    }
                }
            }

            public float HeightAt(float x, float z)
            {
                if (!cells.TryGetValue((Cell(x), Cell(z)), out var candidates))
                    return 0;
                float highest = 0;
                foreach (int i in candidates)
                {
                    Vector3 a = Vertices[i].Position;
                    Vector3 ab = Vertices[i + 1].Position - a;
                    Vector3 ac = Vertices[i + 2].Position - a;
                    float determinant = ab.X * ac.Z - ab.Z * ac.X;
                    if (Math.Abs(determinant) < 0.000001f) continue;
                    float u = ((x - a.X) * ac.Z - (z - a.Z) * ac.X) / determinant;
                    float v = ((z - a.Z) * ab.X - (x - a.X) * ab.Z) / determinant;
                    if (u >= -0.00001f && v >= -0.00001f && u + v <= 1.00001f)
                        highest = Math.Max(highest, a.Y + u * ab.Y + v * ac.Y);
                }

                return highest;
            }
        }

        private sealed class Landscape
        {
            public readonly List<CoastVertex> Vertices = new List<CoastVertex>(80000);
            private readonly Random noise = new Random(34019);
            private const float Tau = 6.2831853f;
            private static float Sin(float a) => (float)Math.Sin(a);
            private static float Cos(float a) => (float)Math.Cos(a);
            private float Range(float low, float high) => low + (high - low) * (float)noise.NextDouble();
            private static float Clamp(float x) => Math.Max(0, Math.Min(1, x));
            private static Vector3 Point(float x, float y, float z) => new Vector3(x, y, z);
            private static int Mix(int a, int b, float amount)
            {
                float t = Clamp(amount);
                int r = (int)((a >> 16) * (1 - t) + (b >> 16) * t);
                int g = (int)(((a >> 8) & 255) * (1 - t) + ((b >> 8) & 255) * t);
                int blue = (int)((a & 255) * (1 - t) + (b & 255) * t);
                return (r << 16) | (g << 8) | blue;
            }

            private void Triangle(CoastVertex a, CoastVertex b, CoastVertex c)
            {
                Vertices.Add(a);
                Vertices.Add(b);
                Vertices.Add(c);
            }

            private void Tri(Vector3 a, int ca, Vector3 b, int cb, Vector3 c, int cc)
            {
                Triangle(new CoastVertex(a, ca), new CoastVertex(b, cb), new CoastVertex(c, cc));
            }

            private void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, int color)
            {
                Tri(a, color, b, color, c, color);
                Tri(a, color, c, color, d, color);
            }

            // Distance from this curve controls dry sand, wet sand, shallow water and breakers.
            public static float Shore(float x)
            {
                return -68 + 0.10f * x + 26 * (1 - Cos(x * 0.008f)) + 14 * Sin(x * 0.017f);
            }

            // Meters from the surf line, surface elevation, and summer daylight color.
            private static readonly (float Offset, float Height, int Color)[] ShoreBands =
            {
                (-4800, 4, 0x538858),
                (-950, 4, 0x5e985e),
                (-280, 2, 0x659d5d),
                (-155, 1.65f, 0x70ab65),
                (-110, 1.4f, 0x84b76c),
                (-85, 1.2f, 0xacc383),
                (-76, 1.12f, 0xe6d59d),
                (-55, 0.94f, 0xffecbc),
                (-15, 0.56f, 0xf9e9c0),
                (-6, 0.28f, 0xebdba9),
                (-1, 0.07f, 0xd8d7aa),
                (0, 0.05f, 0xc9d9b4),
                (2, 0, 0xa3dfcd),
                (8, 0, 0x80daca),
                (20, 0, 0x54cfcd),
                (42, 0, 0x2dbcc7),
                (90, 0, 0x1a9fbf),
                (170, 0, 0x1786b8),
                (310, 0, 0x1676b0),
                (580, 0, 0x226fa6),
                (1250, 0, 0x3776a7),
                (2600, 0, 0x508bb9),
                (4900, 0, 0x74add0),
            };
            private static readonly float[] ShoreSamples = CreateShoreSamples();
            private static float[] CreateShoreSamples()
            {
                var xs = new List<float>
                {
                    -4800,
                    -1900
                };
                for (int x = -1000; x <= 1000; x += 16)
                    xs.Add(x);
                xs.Add(1900);
                xs.Add(4800);
                return xs.ToArray();
            }

            public static float BeachHeight(float x, float z)
            {
                int sample = Array.BinarySearch(ShoreSamples, x);
                float shore;
                if (sample >= 0)
                    shore = Shore(ShoreSamples[sample]);
                else
                {
                    int right = Math.Max(1, Math.Min(ShoreSamples.Length - 1, ~sample));
                    float xa = ShoreSamples[right - 1], xb = ShoreSamples[right];
                    float t = Clamp((x - xa) / (xb - xa));
                    shore = Shore(xa) * (1 - t) + Shore(xb) * t;
                }

                float offset = z - shore;
                if (offset >= 2)
                    return 0;
                for (int i = 1; i < ShoreBands.Length; i++)
                {
                    var near = ShoreBands[i - 1];
                    var far = ShoreBands[i];
                    if (offset <= far.Offset)
                    {
                        float t = Clamp((offset - near.Offset) / (far.Offset - near.Offset));
                        return near.Height * (1 - t) + far.Height * t;
                    }
                }
                return 0;
            }

            public void BeachAndSea()
            {
                var bands = new List<(float Offset, float Height, int Color)>();
                for (int i = 0; i < ShoreBands.Length; i++)
                {
                    var band = ShoreBands[i];
                    if (i > 0 && ShoreBands[i - 1].Offset >= 2)
                    {
                        var near = ShoreBands[i - 1];
                        for (float z = near.Offset + 8; z < Math.Min(band.Offset, 1000); z += 8)
                            bands.Add((z, 0, Mix(near.Color, band.Color, (z - near.Offset) / (band.Offset - near.Offset))));
                    }
                    bands.Add(band);
                }
                var previous = new CoastVertex[bands.Count];
                var next = new CoastVertex[bands.Count];
                for (int i = 0; i < ShoreSamples.Length; i++)
                {
                    float x = ShoreSamples[i];
                    for (int j = 0; j < bands.Count; j++)
                    {
                        float offset = bands[j].Offset;
                        float variation = (1 + Sin(x * 0.029f + offset * 0.037f) * Cos(offset * 0.11f)) * 0.025f;
                        next[j] = new CoastVertex(Point(x, bands[j].Height, Shore(x) + offset), Mix(bands[j].Color, 0xfff7da, variation), 32);
                        if (i == 0 || j == 0)
                            continue;
                        Triangle(previous[j - 1], previous[j], next[j]);
                        Triangle(previous[j - 1], next[j], next[j - 1]);
                    }

                    var swap = previous;
                    previous = next;
                    next = swap;
                }

            }

            public void Islands()
            {
                Island(-1030, 1680, 790, 330, 205, 0.7f, true);
                Island(525, 2400, 690, 370, 193, 1.9f, true);
                Island(1200, 1510, 790, 430, 275, 3.5f, true);
                Island(-490, 460, 265, 175, 86, 0.6f, false);
                Island(670, 680, 262, 225, 112, 1.8f, false);
                Island(-150, -760, 570, 270, 185, 2.9f, false);
                Island(780, -490, 380, 270, 175, 0.8f, false);
                Island(-73, 36, 13, 5.4f, 4.6f, 1.3f, false, true);
                Island(-88, 43, 5.6f, 3.4f, 2.1f, 0.4f, false, true);
                Island(-65, 51, 4.3f, 2.6f, 1.8f, 2.5f, false, true);
                Island(110, 95, 16, 8.5f, 6.4f, 0.1f, false, true);
                Island(129, 87, 5.9f, 4.4f, 3.4f, 2.7f, false, true);
                ReefBeacon(110, 95);
            }

            // A navigation light on the low reef makes the seaward side identifiable at speed.
            private void ReefBeacon(float x, float z)
            {
                const int facets = 16, white = 0xf5e8d0, red = 0xc3453e, metal = 0x435764;
                Vector3 Rim(float angle, float radius, float y) =>
                    Point(x + radius * Cos(angle), y, z + radius * Sin(angle));
                void Band(float low, float high, float foot, float crown, int color)
                {
                    for (int i = 0; i < facets; i++)
                    {
                        float a = Tau * i / facets, b = Tau * (i + 1) / facets;
                        int lit = Mix(color, 0x3a566d, .21f - .18f * Cos((a + b) * .5f + 2.0f));
                        Quad(Rim(a,foot,low), Rim(b,foot,low), Rim(b,crown,high), Rim(a,crown,high), lit);
                    }
                }

                Band(2.9f, 6.4f, 3.3f, 2.9f, 0xb7b5ab);
                Band(6.4f, 6.55f, 2.9f, 2.2f, white);
                Band(6.55f, 10.9f, 2.2f, 1.78f, white);
                Band(10.9f, 13.7f, 1.78f, 1.51f, red);
                Band(13.7f, 16.5f, 1.51f, 1.24f, white);
                Band(16.5f, 16.92f, 1.24f, 2.0f, metal);
                Band(16.92f, 17.04f, 2.0f, 1.05f, metal);
                Band(17.04f, 18.55f, 1.05f, 1.05f, 0x8ec9cd);
                for (int i = 0; i < 8; i++)
                {
                    float a = Tau * i / 8;
                    Beam(Rim(a,1.06f,17), Rim(a,1.06f,18.6f), .045f, metal);
                }
                Band(18.55f, 18.66f, 1.05f, 1.42f, red);
                Band(18.66f, 19.8f, 1.42f, 0, red);
            }

            private void Island(float cx, float cz, float rx, float rz, float height, float phase, bool distant, bool rocky = false)
            {
                int slices = rocky ? 21 : 96;
                int layers = rocky ? 6 : 20;
                byte surface = rocky ? (byte)184 : (byte)80;
                var ring = new CoastVertex[slices];
                var inner = new CoastVertex[slices];
                for (int j = 0; j < layers; j++)
                {
                    float v = (float)j / layers, radius = 1 - v;
                    for (int i = 0; i < slices; i++)
                    {
                        float a = i * Tau / slices;
                        float irregular = 1 + 0.12f * Sin(3 * a + phase) + 0.065f * Cos(7 * a + phase);
                        float nx = Cos(a) * radius, nz = Sin(a) * radius;
                        float ridges = 0.72f + 0.16f * Sin(nx * 7 + phase) + 0.11f * Cos(nz * 13 + nx * 2 + phase) + 0.08f * Sin(nx * 22 + nz * 10) + 0.035f * Sin(nx * 37 - nz * 29);
                        float y = height * (float)Math.Pow(1 - radius * radius, 0.77) * ridges;
                        float lit = Clamp(0.48f + 0.30f * Cos(a + 1.9f) + 0.15f * Sin(nx * 15 + nz * 5 + phase) + 0.13f * Cos(nx * 9 - nz * 19));
                        int shade = distant ? Mix(0x527e92, 0x9bb4ae, lit) : Mix(0x245758, 0x81a775, lit);
                        if (rocky) shade = Mix(0x394d59, 0xa0a895, lit);
                        if (j == 0)
                            shade = distant ? 0x809fa6 : 0x9fae9c;
                        inner[i] = new CoastVertex(Point(cx + rx * nx * irregular, y - 0.8f, cz + rz * nz * irregular), shade, surface);
                    }

                    if (j > 0)
                        for (int i = 0; i < slices; i++)
                        {
                            int k = (i + 1) % slices;
                            Triangle(ring[i], inner[k], inner[i]);
                            Triangle(ring[i], ring[k], inner[k]);
                        }

                    var swap = ring;
                    ring = inner;
                    inner = swap;
                }

                var tip = new CoastVertex(Point(cx, height * (0.72f + 0.16f * Sin(phase) + 0.11f * Cos(phase)) - 0.8f, cz), rocky ? 0x929989 : distant ? 0x80a09f : 0x6d9777, surface);
                for (int i = 0; i < slices; i++)
                {
                    Triangle(ring[i], ring[(i + 1) % slices], tip);
                }
            }

            // Smooth colour ramps on rounded, irregular crowns make clear silhouettes in either renderer.
            private void Crown(Vector3 center, Vector3 radii, int shade, int light, float phase)
            {
                const int sides = 10, bands = 5;
                var prev = new CoastVertex[sides];
                var layer = new CoastVertex[sides];
                CoastVertex bottom = new CoastVertex(center - Vector3.UnitY * radii.Y, shade, 136);
                CoastVertex top = new CoastVertex(center + Vector3.UnitY * radii.Y, light, 136);
                for (int j = 1; j < bands; j++)
                {
                    float lat = Tau * (j / (2f * bands) - 0.25f);
                    for (int i = 0; i < sides; i++)
                    {
                        float a = Tau * i / sides + phase + 0.13f * (j % 2);
                        var n = Point(Cos(a) * Cos(lat), Sin(lat), Sin(a) * Cos(lat));
                        float shape = 1 + 0.065f * Sin(3 * a + phase) * Cos(lat);
                        var pos = center + new Vector3(n.X * radii.X * shape, n.Y * radii.Y, n.Z * radii.Z * shape);
                        float sun = Clamp(0.44f + 0.56f * n.Y - 0.24f * n.X - 0.18f * n.Z);
                        layer[i] = new CoastVertex(pos, Mix(shade, light, sun), 136);
                    }

                    for (int i = 0; i < sides; i++)
                    {
                        int k = (i + 1) % sides;
                        if (j == 1)
                        {
                            Triangle(bottom, layer[i], layer[k]);
                        }
                        else
                        {
                            Triangle(prev[i], layer[i], layer[k]);
                            Triangle(prev[i], layer[k], prev[k]);
                        }

                        if (j == bands - 1)
                        {
                            Triangle(layer[i], top, layer[k]);
                        }
                    }

                    var swap = prev;
                    prev = layer;
                    layer = swap;
                }
            }

            public void Treeline()
            {
                for (int i = 0; i < 48; i++)
                {
                    float x = Range(-174, 174), z = Shore(x) - Range(79, 88);
                    Crown(Point(x, 1.15f, z), Point(Range(1, 3.3f), Range(0.4f, 1.3f), Range(0.9f, 2)), 0x538358, 0xbbc978, Range(0, Tau));
                }

            }

            private void Box(float x0, float y0, float z0, float x1, float y1, float z1, int color)
            {
                var a = Point(x0, y0, z0);
                var b = Point(x1, y0, z0);
                var c = Point(x1, y0, z1);
                var d = Point(x0, y0, z1);
                var up = Vector3.UnitY * (y1 - y0);
                Quad(a, b, b + up, a + up, color);
                Quad(b, c, c + up, b + up, Mix(color, 0x67869a, 0.22f));
                Quad(c, d, d + up, c + up, Mix(color, 0x49647d, 0.26f));
                Quad(d, a, a + up, d + up, Mix(color, 0xffe5b2, 0.10f));
                Quad(a + up, b + up, c + up, d + up, Mix(color, 0xffffeb, 0.18f));
                Quad(a, b, c, d, Mix(color, 0x5f7075, 0.35f));
            }

            private void Beam(Vector3 a, Vector3 b, float halfWidth, int color)
            {
                Vector3 direction = Vector3.Normalize(b - a);
                Vector3 axis = Math.Abs(direction.Y) > 0.95f ? Vector3.UnitX : Vector3.UnitY;
                Vector3 right = Vector3.Normalize(Vector3.Cross(direction, axis)) * halfWidth;
                Vector3 up = Vector3.Normalize(Vector3.Cross(direction, right)) * halfWidth;
                Quad(a - right - up, a + right - up, b + right - up, b - right - up, color);
                Quad(a + right - up, a + right + up, b + right + up, b + right - up, Mix(color, 0x4b6474, 0.18f));
                Quad(a + right + up, a - right + up, b - right + up, b + right + up, Mix(color, 0xffffea, 0.14f));
                Quad(a - right + up, a - right - up, b - right - up, b - right + up, color);
            }

            public void ClubHut()
            {
                const float x = 24, z = -80, floor = 0.95f, eave = 4.05f, ridge = 5.1f;
                const int roof = 0x526775, trim = 0xd6ded8, glass = 0x567d8c;
                Box(x - 4.2f, floor - 0.6f, z - 2.7f, x + 4.2f, floor, z + 2.7f, 0xb8b7a7);
                Box(x - 4, floor, z - 2.5f, x + 4, eave, z + 2.5f, 0xbcc9c9);
                for (int side = -1; side <= 1; side += 2)
                {
                    float edge = z + side * 3.05f;
                    Quad(Point(x - 4.55f, eave, edge), Point(x + 4.55f, eave, edge), Point(x + 4.55f, ridge, z), Point(x - 4.55f, ridge, z), side < 0 ? roof : 0x788992);
                    Beam(Point(x - 4.6f, eave, edge), Point(x + 4.6f, eave, edge), 0.075f, trim);
                    for (int i = 0; i < 12; i++)
                        Beam(Point(x - 4.4f + i * 0.8f, eave + 0.028f, edge), Point(x - 4.4f + i * 0.8f, ridge + 0.028f, z), 0.024f, 0x83949c);
                    Tri(Point(x + 4 * side, eave, z - 2.48f), trim, Point(x + 4 * side, eave, z + 2.48f), trim, Point(x + 4 * side, ridge, z), 0x8d9fa4);
                }

                for (int side = -1; side <= 1; side += 2)
                {
                    float face = z + side * 2.55f;
                    Box(x - 3.55f, floor, face - 0.035f, x - 2.30f, 3.18f, face + 0.035f, 0x637b82);
                    Box(x - 3.36f, 2.25f, face - 0.045f, x - 2.49f, 2.95f, face + 0.045f, 0x9bc7cc);
                    Box(x - 1.75f, 1.93f, face - 0.04f, x + 3.46f, 3.44f, face + 0.04f, trim);
                    for (int i = 0; i < 5; i++)
                        Box(x - 1.65f + i * 1.02f, 2.04f, face - 0.055f, x - 0.73f + i * 1.02f, 3.32f, face + 0.055f, glass);
                }

                // The gable facing the runway has broad glazed sliding panels and a timber deck.
                Box(x - 5.8f, floor + 0.05f, z - 2.65f, x - 3.97f, floor + 0.23f, z + 2.65f, 0xaa936e);
                Box(x - 4.06f, 1.61f, z - 2.04f, x - 4.01f, 3.54f, z + 2.04f, trim);
                for (int panel = 0; panel < 4; panel++)
                {
                    float near = z - 1.98f + panel * 1.0f;
                    Box(x - 4.09f, 1.7f, near, x - 4.06f, 3.44f, near + 0.91f, (panel % 2 == 0) ? 0x54869a : glass);
                    Box(x - 4.11f, 2.45f, near, x - 4.08f, 2.49f, near + 0.91f, trim);
                }
                for (int plank = 0; plank < 18; plank++)
                {
                    float near = z - 2.63f + plank * 0.30f;
                    Box(x - 5.78f, floor + 0.231f, near, x - 4.12f, floor + 0.235f, near + 0.018f, 0x837b65);
                }
                for (int post = -1; post <= 1; post += 2)
                {
                    Box(x - 5.78f, floor + 0.2f, z + post * 2.42f - 0.07f,
                        x - 5.65f, 3.53f, z + post * 2.42f + 0.07f, trim);
                }
                Quad(Point(x - 5.98f, 3.55f, z - 2.74f), Point(x - 4.02f, 3.85f, z - 2.74f),
                    Point(x - 4.02f, 3.85f, z + 2.74f), Point(x - 5.98f, 3.55f, z + 2.74f), 0x819994);
                Box(x - 5.99f, 3.35f, z - 2.74f, x - 5.91f, 3.55f, z + 2.74f, 0xacc3b4);

                // Raised observation stand, with two side rails and seven individual treads.
                float tx = x + 6.2f, tz = z - 1;
                for (int dx = -1; dx <= 1; dx += 2)
                    for (int dz = -1; dz <= 1; dz += 2)
                        Beam(Point(tx + dx * 1.12f, floor - 0.3f, tz + dz), Point(tx + dx * 0.88f, 4.1f, tz + dz * 0.8f), 0.065f, trim);
                Box(tx - 1, 2.82f, tz - 0.9f, tx + 1, 2.97f, tz + 0.9f, 0x879795);
                Beam(Point(tx - 0.9f, 4.1f, tz + 0.8f), Point(tx + 0.9f, 4.1f, tz + 0.8f), 0.06f, trim);
                for (int side = -1; side <= 1; side += 2)
                    Beam(Point(tx + side * 0.5f, 0.65f, tz - 2.35f), Point(tx + side * 0.5f, 3.4f, tz - 0.65f), 0.052f, 0xcbd7d6);
                for (int i = 0; i < 7; i++)
                {
                    float t = i / 7f;
                    Beam(Point(tx - 0.50f, 1 + t * 2.35f, tz - 2.15f + t * 1.45f), Point(tx + 0.50f, 1 + t * 2.35f, tz - 2.15f + t * 1.45f), 0.05f, 0x9aaeb1);
                }
            }

        }
    }
}
