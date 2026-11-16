using System;
using System.Numerics;

namespace FC.Core
{
    public static partial class PracticeFlyer
    {
        private sealed partial class Figure
        {
            private static readonly Vector3 HeadCenter = V(0, .421f, .455f);
            // Local face sections, from chin to crown: Y, X radius, forward radius.
            private static readonly Vector3[] FaceProfile =
            {
                V(-.149f,.004f,.011f), V(-.131f,.040f,.044f), V(-.104f,.076f,.073f),
                V(-.067f,.105f,.098f), V(-.028f,.126f,.115f), V(.025f,.138f,.124f),
                V(.079f,.139f,.123f), V(.133f,.117f,.103f), V(.167f,.074f,.070f),
                V(.181f,.005f,.010f)
            };

            public void Head()
            {
                bone = 30;
                int faceStart = Vertices.Count;
                if (pilot == 0)
                {
                    AsukaFace();
                    int hairStart = Vertices.Count;
                    int rigidEnd = AsukaHairstyle();
                    BakeFringeShadow(faceStart, hairStart, hairStart, rigidEnd);
                    return;
                }
                SculptFace();
                int faceEnd = Vertices.Count;
                foreach (int s in new[] { -1, 1 })
                {
                    // A peach inner ear and raised tragus read through the gap in the side locks.
                    Orb(HeadCenter + V(s * .134f, -.014f, -.008f), V(.019f, .033f, .020f), Skin);
                    Orb(HeadCenter + V(s * .148f, -.012f, -.007f), V(.005f, .020f, .012f), 0xecad9f);
                    Orb(HeadCenter + V(s * .151f, -.017f, .002f), V(.005f, .009f, .006f), 0xffd2b9);
                }
                HairCap();
                int fringeStart = Vertices.Count;
                HairStyle(out int fringeEnd);
                BakeFringeShadow(faceStart, faceEnd, fringeStart, fringeEnd);
            }

            private void BakeFringeShadow(int faceStart, int faceEnd, int fringeStart, int fringeEnd)
            {
                // A head-local light from above and to one side puts the shadow just past each
                // fringe tip. Only rigid bangs cast it, so it stays attached when long hair sways.
                const int size = 80;
                const float pixelsPerMetre = 200f;
                var depth = new float[size * size];
                Vector3 Project(Vector3 position)
                {
                    var p = position - HeadCenter;
                    return V((p.X - .18f*p.Z)*pixelsPerMetre + size*.5f,
                        (p.Y - .44f*p.Z)*pixelsPerMetre + size*.46f, p.Z);
                }
                for (int i = fringeStart; i < fringeEnd; i += 3)
                {
                    var a = Project(Vertices[i].Position);
                    var b = Project(Vertices[i+1].Position);
                    var c = Project(Vertices[i+2].Position);
                    var ab = b-a; var ac = c-a;
                    float area = ab.X*ac.Y - ac.X*ab.Y;
                    if (Math.Abs(area) < .00001f) continue;
                    int x0 = Math.Max(0, (int)Math.Ceiling(Math.Min(a.X, Math.Min(b.X,c.X))));
                    int x1 = Math.Min(size-1, (int)Math.Floor(Math.Max(a.X, Math.Max(b.X,c.X))));
                    int y0 = Math.Max(0, (int)Math.Ceiling(Math.Min(a.Y, Math.Min(b.Y,c.Y))));
                    int y1 = Math.Min(size-1, (int)Math.Floor(Math.Max(a.Y, Math.Max(b.Y,c.Y))));
                    for (int y = y0; y <= y1; y++)
                    for (int x = x0; x <= x1; x++)
                    {
                        float u = ((x-a.X)*ac.Y - (y-a.Y)*ac.X) / area;
                        float v = (ab.X*(y-a.Y) - ab.Y*(x-a.X)) / area;
                        if (u < 0 || v < 0 || u+v > 1) continue;
                        int index = y*size + x;
                        depth[index] = Math.Max(depth[index], a.Z + u*ab.Z + v*ac.Z);
                    }
                }
                for (int i = faceStart; i < faceEnd; i++)
                {
                    var p = Project(Vertices[i].Position);
                    if (p.Z < .025f || p.X < 0 || p.X >= size-1 || p.Y < 0 || p.Y >= size-1) continue;
                    int x = (int)p.X, y = (int)p.Y;
                    float dx = p.X - x, dy = p.Y - y;
                    float Contact(int offset)
                    {
                        float gap = depth[y*size + x + offset] - p.Z;
                        return gap > 0 ? Math.Clamp((.090f-gap)/.045f, 0f, 1f) : 0f;
                    }
                    float shadow = (1f-dy)*((1f-dx)*Contact(0) + dx*Contact(1))
                        + dy*((1f-dx)*Contact(size) + dx*Contact(size+1));
                    PaintUV[i] = new Vector2(0,shadow);
                }
            }

            private void SculptFace()
            {
                const int sides = 72, levels = 34;
                var previous = new Vertex[sides];
                var current = new Vertex[sides];
                byte tag = (byte)(100 + pilot);
                float lo = FaceProfile[0].X;
                float hi = FaceProfile[FaceProfile.Length - 1].X;
                for (int j = 0; j <= levels; j++)
                {
                    float y = lo + (hi - lo) * j / levels;
                    for (int i = 0; i < sides; i++)
                    {
                        float a = Tau * i / sides;
                        var p = SculptPoint(a, y);
                        var across = SculptPoint(a + .008f, y) - SculptPoint(a - .008f, y);
                        var vertical = SculptPoint(a, Math.Min(hi, y + .001f)) - SculptPoint(a, Math.Max(lo, y - .001f));
                        var normal = Vector3.Normalize(Vector3.Cross(across, vertical));
                        current[i] = new Vertex(HeadCenter + p, Skin, tag, default, normal);
                    }
                    for (int i = 0; i < sides; i++)
                    {
                        int k = (i + 1) % sides;
                        if (j == 0 || j == levels)
                        {
                            var n = j == 0 ? -Vector3.UnitY : Vector3.UnitY;
                            var centre = (current[0].Data.Position + current[sides / 2].Data.Position) * .5f;
                            Tri(new Vertex(centre, Skin, tag, default, n), current[i], current[k]);
                        }
                        if (j == 0) continue;
                        Tri(previous[i], previous[k], current[k]); Tri(previous[i], current[k], current[i]);
                    }
                    var swap = previous; previous = current; current = swap;
                }
            }

            private Vector3 SculptPoint(float angle, float y)
            {
                int k = 0;
                while (k + 2 < FaceProfile.Length && y > FaceProfile[k + 1].X) k++;
                var p = FaceProfile[k]; var q = FaceProfile[k + 1];
                float span = q.X - p.X, t = (y - p.X) / span;
                var before = FaceProfile[Math.Max(0, k - 1)];
                var after = FaceProfile[Math.Min(FaceProfile.Length - 1, k + 2)];
                var m = (q - before) * (span / (q.X - before.X));
                var n = (after - p) * (span / (after.X - p.X));
                var section = p + t * (m + t * (3f * (q - p) - 2f * m - n + t * (2f * (p - q) + m + n)));
                float jaw = Math.Max(0f, Math.Min(1f, -y / .149f));
                float shape = pilot == 2 ? .085f : pilot == 1 ? -.052f : pilot == 3 ? -.030f : 0f;
                float x = section.Y * (1f + jaw * shape) * Sin(angle);
                float front = Cos(angle);
                // Move the chin forward as the jaw narrows. A stack of concentric
                // sections recedes into the neck and loses its outline in front view.
                float z = section.Z * front + .079f * jaw * jaw;
                if (front > 0)
                {
                    float cheek = Math.Abs(x);
                    // The nasal bridge, cheekbones, eye sockets and lips share one surface.
                    float relief = .007f * FacialPlane(cheek - .077f, y + .013f, .046f, .038f)
                        - .006f * FacialPlane(cheek - .059f, y - .020f, .041f, .024f)
                        + .005f * FacialPlane(cheek - .056f, y - .050f, .048f, .019f)
                        + .013f * FacialPlane(x, y - .004f, .017f, .055f)
                        + .026f * FacialPlane(x, y + .034f, .017f, .018f)
                        + .008f * FacialPlane(x, y + .075f, .036f, .016f);
                    z += relief * front * front;
                }
                // The mouth sits close to the chin in the portraits. Shorten the
                // lower third progressively so the cheek and eye heights stay put.
                float chin = Math.Clamp((-y - .055f) / .094f, 0f, 1f);
                return V(x, y + .021f * chin * chin, z);
            }

            private static float FacialPlane(float x, float y, float width, float height)
            {
                x /= width; y /= height;
                return (float)Math.Exp(-x * x - y * y);
            }

            private void HairCap()
            {
                const int sides = 48, bands = 14;
                var last = new Vertex[sides + 1];
                var current = new Vertex[sides + 1];
                float part = pilot == 1 ? .23f : pilot == 3 ? -.28f : -.13f;
                for (int j = 0; j <= bands; j++)
                {
                    float t = j / (float)bands;
                    for (int i = 0; i <= sides; i++)
                    {
                        float a = (i / (float)sides - .5f) * Tau;
                        float frontal = Math.Max(0, Cos(a));
                        // Sweep the temples behind the ears and interrupt the edge into overlapping scallops.
                        float rim = 2.19f - 1.20f * frontal * frontal + .065f * Sin(9f*a + part);
                        float angle = .017f + (rim - .017f) * t;
                        var n = V(Sin(angle) * Sin(a), Cos(angle), Sin(angle) * Cos(a));
                        float ridges = 1f + .017f * Sin(12f*a + 2f*angle) * t;
                        var p = HeadCenter + V(.159f * n.X * ridges, .025f + .181f * n.Y,
                            -.003f + .150f * n.Z * ridges);
                        float y = p.Y - HeadCenter.Y;
                        if (y < FaceProfile[FaceProfile.Length - 1].X && y > .04f)
                        {
                            var scalp = SculptPoint(a, y);
                            var radial = new Vector2(p.X, p.Z - HeadCenter.Z);
                            float clearance = new Vector2(scalp.X, scalp.Z).Length() + .008f;
                            if (radial.Length() < clearance)
                            {
                                radial = Vector2.Normalize(radial) * clearance;
                                p.X = radial.X; p.Z = HeadCenter.Z + radial.Y;
                            }
                        }
                        float u = i / (float)sides + .045f * Sin(a) * Sin(angle + part) + .053f * Sin(a - part) * (1 - t);
                        var uv = new Vector2(.035f + .93f * u, .03f + .75f*t);
                        current[i] = Lit(p, n, style.Hair, bone, uv);
                    }
                    for (int i = 0; i < sides; i++)
                    {
                        int k = i + 1;
                        if (j == 0) Tri(new Vertex(HeadCenter + V(0,.207f,-.003f), style.Hair, bone, current[i].UV, Vector3.UnitY),
                            current[i], current[k]);
                        else { Tri(last[i], last[k], current[k]); Tri(last[i], current[k], current[i]); }
                    }
                    var swap = last; last = current; current = swap;
                }
            }

            // Flattened clusters share one continuous brush pattern from their roots to their fine tips.
            private void Lock(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float width, float thickness, int color, bool gloss,
                bool flexible = false)
            {
                const int count = 10;
                var rings = new Section[count];
                float length = Vector3.Distance(a, d);
                // Keep short wisps close to the cheek in a turn; longer tails retain their full delayed sway.
                float motion = Math.Min(1f, length / .68f);
                for (int i = 0; i < count; i++)
                {
                    float t = i / (float)(count - 1), u = 1 - t;
                    var point = a * (u * u * u) + b * (3 * u * u * t) + c * (3 * u * t * t) + d * (t * t * t);
                    float profile = .58f * u + Sin((float)Math.PI * t) * .61f + .009f;
                    byte flex = flexible ? (byte)(160 + Math.Round(t * t * 60 * motion)) : (byte)255;
                    rings[i] = Ring(point, width * profile, thickness * profile, flex);
                }
                float patch = .5f + .31f * Sin(a.X*51 + a.Z*73 + (gloss ? .8f : 0f));
                float span = Math.Clamp(width * 2.2f, .022f, .16f);
                Sweep(color, width < .015f ? 6 : 10, new Vector2(patch, span), rings);
            }

            // Angular positions run left to right on the scalp. The end latitude controls
            // where each tapered panel crosses the eyebrow; anchor them at a common part.
            private static readonly Vector3[][] FringeCuts =
            {
                new[] { V(-1.26f,2.05f,.34f), V(-.88f,1.70f,.31f), V(-.54f,1.45f,.27f),
                    V(-.09f,1.76f,.31f), V(.21f,1.52f,.24f), V(.49f,1.44f,.29f), V(.87f,1.76f,.32f), V(1.22f,2.07f,.34f) },
                new[] { V(-1.26f,2.10f,.37f), V(-.86f,1.83f,.36f), V(-.47f,1.56f,.30f),
                    V(-.11f,1.69f,.27f), V(.25f,1.46f,.32f), V(.62f,1.44f,.35f), V(1.08f,2.02f,.42f) },
                new[] { V(-1.19f,2.07f,.34f), V(-.86f,1.69f,.31f), V(-.54f,1.45f,.26f),
                    V(-.22f,1.65f,.26f), V(.08f,1.72f,.26f), V(.39f,1.48f,.27f), V(.72f,1.55f,.28f), V(1.10f,1.95f,.38f) },
                new[] { V(-1.24f,1.99f,.38f), V(-.92f,1.45f,.31f), V(-.54f,1.24f,.29f),
                    V(-.18f,1.56f,.35f), V(.19f,1.79f,.34f), V(.54f,1.58f,.27f), V(.88f,1.68f,.32f), V(1.22f,2.03f,.36f) }
            };

            private void Fringe()
            {
                var cuts = FringeCuts[pilot];
                float part = pilot == 1 ? .35f : pilot == 2 ? -.06f : pilot == 3 ? -.56f : -.20f;
                const int rows = 20, columns = 10;
                for (int piece = 0; piece < cuts.Length; piece++)
                {
                    var cut = cuts[piece];
                    var last = new Vertex[columns + 1]; var current = new Vertex[columns + 1];
                    float sweep = pilot == 1 ? .34f : pilot == 3 ? -.37f : -.19f;
                    for (int row = 0; row <= rows; row++)
                    {
                        float t = row / (float)rows;
                        float drift = Sin(t * (float)Math.PI);
                        float angle = cut.X + (1f-t) * (part - .55f*cut.X) + sweep * drift;
                        float release = Math.Clamp((t - .46f) / .54f, 0f, 1f);
                        float taper = 1 - release*release*(3 - 2*release);
                        for (int column = 0; column <= columns; column++)
                        {
                            float u = -Cos((float)Math.PI*column / columns);
                            float longitude = angle + u * cut.Z * (.016f + taper);
                            float latitude = .18f + (cut.Y - .18f) * t;
                            var n = V(Sin(latitude)*Sin(longitude), Cos(latitude), Sin(latitude)*Cos(longitude));
                            // Thin bent sheet. Its center sinks into the crown at its root,
                            // while the tip lifts just clear of the forehead.
                            float arc = Math.Max(0, 1f - u*u);
                            float lift = .001f + .006f*drift*arc + .0016f * Sin(piece*2.08f);
                            var pos = HeadCenter + V((.161f+lift)*n.X,.025f+(.183f+lift)*n.Y,
                                -.002f+(.153f+lift)*n.Z);
                            var across = V(Cos(longitude),0,-Sin(longitude));
                            var normal = Vector3.Normalize(n + across * (.20f*u));
                            float edge = (float)Math.Pow(Math.Abs(u), 15) * (.12f + t*.29f);
                            var uv = new Vector2(.5f + .12f*cut.X + .059f*u, .075f+.61f*t);
                            current[column] = new Vertex(pos, Shade(style.Hair, 1f-edge), bone, uv, normal);
                            if (row == 0 || column == 0) continue;
                            Tri(last[column-1],current[column-1],current[column]);
                            Tri(last[column-1],current[column],last[column]);
                        }
                        var swap = last; last = current; current = swap;
                    }
                }
            }

            private void HairStyle(out int fringeEnd)
            {
                var h = HeadCenter;
                Fringe();
                // Two parted, fine secondary bangs cross just ahead of the broad curtain.
                float gap = pilot == 1 ? .016f : pilot == 3 ? -.022f : .004f;
                for (int k = 0; k < 3; k++)
                {
                    float x = (k-1)*.084f + gap;
                    float side = k==0 ? -1 : 1;
                    var root = h + V(x*.54f-.011f,.176f,.065f);
                    var arch = h + V(x*.80f-.018f,.151f,.144f-.022f*Math.Abs(k-1));
                    var fold = h + V(x*.95f+.007f,.087f,.168f-.031f*Math.Abs(k-1));
                    var tip = h + V(x + side*.008f,.014f+.016f*Math.Abs(k-1),.155f-.033f*Math.Abs(k-1));
                    Lock(root,arch,fold,tip,.0047f,.0020f,style.Hair,false);
                }
                fringeEnd = Vertices.Count;
                for (int side = -1; side <= 1; side += 2)
                {
                    float s = side;
                    Lock(h + V(s * .079f, .139f, .071f), h + V(s * .133f, .113f, .105f),
                        h + V(s * .155f, -.046f, .104f), h + V(s * .111f, -.121f, .084f),
                        .024f, .008f, style.Hair, true);
                    // One fine piece clears the ear and curls away from the heavier side fringe.
                    Lock(h + V(s*.103f,.120f,.071f), h + V(s*.157f,.082f,.108f),
                        h + V(s*.143f,-.074f,.122f), h + V(s*.102f,-.134f,.088f),
                        .009f,.004f,style.HairLight,true,true);
                    if (pilot == 3)
                    {
                        for (int i = 0; i < 6; i++)
                        {
                            float t = i / 5f, angle = .98f + t * 2.05f;
                            float wisp = Sin(i * 2.15f + s);
                            var start = h + V(s*.110f*Sin(angle), .118f, .101f*Cos(angle));
                            var middle = h + V(s*.181f*Sin(angle), .065f, .146f*Cos(angle) - .002f);
                            var fold = h + V(s*.184f*Sin(angle), -.055f, .150f*Cos(angle)-.010f);
                            var end = h + V(s*.139f*Sin(angle)+.006f*wisp, -.104f-.028f*t+.010f*wisp,
                                .133f*Cos(angle)-.014f+.012f*wisp);
                            Lock(start,middle,fold,end,.042f,.015f,i == 5 ? style.HairShade : style.Hair,i == 1,true);
                            if (i == 2 || i == 4)
                                Lock(start,middle,fold+V(s*.018f,.016f,-.013f),end+V(s*.013f,.007f,-.068f),
                                    .011f,.004f,style.Hair,false,true);
                        }
                    }
                    else
                    {
                        // Misaki's lower layers cross the spine; Mashiro's tied bunches fan out from the ribbons.
                        bool tied = pilot == 2;
                        for (int i = 0; i < 7; i++)
                        {
                            float t = i / 6f, angle = 1.18f + 1.95f*t;
                            float wave = Sin(1.23f*i + .68f*s);
                            var root = h + (tied
                                ? V(s*(.108f + .020f*(1-t)), .036f+.016f*wave, -.036f-.033f*t)
                                : V(s*.125f*Sin(angle), .078f-.024f*t, .120f*Cos(angle)));
                            var anchor = tied
                                ? h + V(s*(.19f+.036f*(1-t)), .041f-.052f*t, -.136f-.025f*t)
                                : h + V(s*.160f*Sin(angle), -.069f-.018f*t, -.086f-.072f*t);
                            float x = tied ? .30f - .19f*t : .214f - .187f*t;
                            var fold = V(s*(x+.040f+.033f*wave), .274f+.071f*t+.037f*wave, -.017f-.25f*t);
                            var end = V(s*(x+.034f*Cos(i+s)), .117f+.084f*t+.039f*wave,
                                (tied ? -.31f : -.57f) - .078f*wave - .09f*t);
                            int tint = i == 5 ? style.HairShade : style.Hair;
                            Lock(root,anchor,fold,end,tied ? .041f : .048f,.015f,tint,false,true);
                            if (i == 1 || i == 4)
                                Lock(root,anchor+V(s*.019f,0,0),fold+V(s*.035f,.034f,-.018f),
                                    end+V(s*.039f,.012f,-.083f),.011f,.004f,style.Hair,false,true);
                        }
                        // Short graduated pieces conceal the crown-to-nape join while leaving gaps at the tips.
                        for (int i = 0; i < 3; i++)
                        {
                            float a = 1.19f + i*.52f;
                            Lock(h+V(s*.093f*Sin(a),.113f,.094f*Cos(a)),
                                h+V(s*.160f*Sin(a),.077f,.147f*Cos(a)),
                                h+V(s*.170f*Sin(a),-.057f,.157f*Cos(a)-.014f),
                                h+V(s*.146f*Sin(a),-.110f+.015f*i,.123f*Cos(a)-.079f),
                                .035f,.012f,style.Hair,i == 0,true);
                        }
                    }
                }
                if (pilot == 2)
                {
                    Bow(h + V(-.142f, .034f, -.030f), .040f);
                    Bow(h + V(.145f, .034f, -.030f), .040f);
                    Lock(h + V(.012f, .195f, -.019f), h + V(.050f, .258f, -.006f),
                        h + V(.081f, .240f, .044f), h + V(.069f, .214f, .067f),
                        .007f, .003f, style.Hair, false);
                }
                if (pilot == 3)
                {
                    for (int i = 0; i < 2; i++)
                        Braid(Pearl, .0055f, h + V(-.165f, .053f - i * .020f, .061f),
                            h + V(-.148f, .073f - i * .020f, .096f), h + V(-.111f, .090f - i * .020f, .130f));
                }
            }

            private void Bow(Vector3 c, float size)
            {
                int color = pilot == 2 ? style.Accent : Pearl;
                for (int s = -1; s <= 1; s += 2)
                {
                    float facing = c.X > 0 ? 1f : -1f;
                    var wing = V(.38f * facing, s * .91f, s * -.29f) * size;
                    var end = c + wing;
                    var span = V(.87f * facing, -.13f * s, .31f) * size * .39f;
                    var ridge = c + wing * .65f + V(.005f * facing, 0, .011f);
                    Quad(c, end - span, end + wing * .10f, ridge, color);
                    Quad(c, ridge, end + wing * .10f, end + span, Shade(color, .90f));
                    Strip(color, c, c + V(.015f, -.040f, -.026f) * s,
                        c + V(.025f * s, -size * .78f, -size * (s > 0 ? .68f : .93f)), size * .20f, size * .23f);
                }
                Orb(c, V(.014f, .015f, .016f), color);
            }
        }
    }
}
