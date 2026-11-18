using System;
using System.Collections.Generic;
using System.Numerics;

namespace FC.Core
{
    /// <summary>Original cel-shaded practice pilots. Local +Z is forward; dimensions are in metres.</summary>
    public static partial class PracticeFlyer
    {
        private const int Pearl = 0xfffbef;
        private const int Seam = 0x29344b;
        private const int Skin = 0xffdec8;
        private const int Sole = 0x34405b;
        private const int Glow = 0x9bf3ee;

        private sealed class Style
        {
            public readonly int Suit, Panel, Accent, Hair, HairShade, HairLight;
            public Style(int suit, int panel, int accent, int hair, int shade, int light)
            {
                Suit = suit; Panel = panel; Accent = accent;
                Hair = hair; HairShade = shade; HairLight = light;
            }
        }

        private static readonly Style[] Styles =
        {
            new Style(0xd93a52, 0xfffaf3, 0xfbb396, 0xf39a9a, 0xb65d75, 0xffc0ae),
            new Style(0x272b40, 0x47475d, 0xe6eb60, 0x464364, 0x302d48, 0x70668b),
            new Style(0xfff7e9, 0xe8b74b, 0xffde78, 0xe5d7b9, 0xb3a18d, 0xffefd2),
            new Style(0xfbf4fb, 0xa982bd, 0xeb9cc4, 0xc58fa9, 0x976981, 0xe8b9c7)
        };

        public static CoastVertex[] Build() => Build(0);

        public static CoastVertex[] Build(int pilotIndex) => Build(pilotIndex, out _, out _);

        public static CoastVertex[] Build(int pilotIndex, out Vector2[] paintUv, out Vector3[] normals)
        {
            if (pilotIndex < 0 || pilotIndex >= Styles.Length)
                throw new ArgumentOutOfRangeException(nameof(pilotIndex));
            var model = new Figure(pilotIndex, Styles[pilotIndex]);
            if (pilotIndex == 0) model.AsukaBody();
            else model.FlightSuit();
            model.Head();
            paintUv = model.PaintUV.ToArray();
            normals = model.Normals.ToArray();
            return model.Vertices.ToArray();
        }

        // Neutral flight silhouette shared by both suit meshes and PilotRig.hlsl.
        private static Vector3 Shoulder(int side) => new Vector3(side * .162f, .211f, .274f);
        private static Vector3 Elbow(int side) => new Vector3(side * .213f, .111f, .066f);
        private static Vector3 Wrist(int side) => new Vector3(side * .209f, .027f, -.130f);
        private static Vector3 Hip(int side) => new Vector3(side * .091f, -.024f, -.152f);
        private static Vector3 Knee(int side) => new Vector3(side * .119f, -.158f, -.522f);
        private static Vector3 Ankle(int side) => new Vector3(side * .150f, -.095f, -.904f);

        // The trail starts at the luminous rail on the pilot's designated skate.
        // Match the knee, hip and body rotations in PilotRig.hlsl; a CPU sample can outlive its rendered frame.
        public static Vector3 ActiveHeel(int pilot, Vector4 body, Vector4 flow, Vector4 propulsion = default,
            Vector4 dynamics = default, Vector4 turn = default)
        {
            int side = pilot == 1 || pilot == 2 ? 1 : -1;
            float speed = Math.Min(body.X, 1), hipBank = dynamics.Y, slope = body.Z, brake = body.W;
            float dash = Math.Clamp((body.X - 1f) / .28f, 0, 1);
            dash = dash * dash * (3f - 2f*dash);
            float shift = (float)Math.Sin(flow.Z*.20f + pilot*1.3f) * (1f - .92f*speed);
            var hip = Hip(side);
            var knee = Knee(side);
            var light = new Vector3(side * .188f, -.082f, -1.020f);
            float bend = .20f*(1-speed) - .39f*speed - .05f*dash + brake*.66f
                + side*hipBank*.15f + slope*.08f - turn.W*.07f;
            var leg = knee + Vector3.Transform(light - knee, Matrix4x4.CreateRotationX(bend)) - hip;
            leg = Vector3.Transform(leg, Matrix4x4.CreateRotationX(.10f + .05f*slope + side*hipBank*.06f));
            leg = Vector3.Transform(leg, Matrix4x4.CreateRotationY(side*(.083f*speed - .22f*brake) + hipBank*.055f));
            var pivot = new Vector3(0, .035f, -.05f);
            var p = Vector3.Transform(hip + leg - pivot,
                Matrix4x4.CreateRotationX(-.82f * (1-speed) + .10f * speed + .20f * slope - .50f * brake - .17f*turn.W));
            return pivot + Vector3.Transform(p, Matrix4x4.CreateRotationZ(-hipBank * .55f + shift * .053f));
        }

        private sealed partial class Figure
        {
            public readonly List<CoastVertex> Vertices = new List<CoastVertex>(26000);
            public readonly List<Vector2> PaintUV = new List<Vector2>(26000);
            public readonly List<Vector3> Normals = new List<Vector3>(26000);
            private byte bone = 255;
            private readonly int pilot;
            private readonly Style style;
            public Figure(int pilotIndex, Style palette) { pilot = pilotIndex; style = palette; }

            public void FlightSuit()
            {
                JacketShell();
                Sweep(Seam, 18, Ring(V(0, .238f, .335f), .090f, .073f),
                    Ring(V(0, .275f, .379f), .082f, .070f));
                Sweep(Skin, 24, Ring(V(0, .258f, .359f), .055f, .052f, 31),
                    Ring(V(0, .292f, .391f), .048f, .047f, 31), Ring(V(0, .354f, .444f), .049f, .051f, 31));

                foreach (int side in new[] { -1, 1 })
                {
                    Arm(side);
                    Leg(side);
                    bone = 255;
                }
                var normal = Vector3.Normalize(V(0, .86f, -.51f));
                var mark = V(0, .255f, .156f);
                var spine = Vector3.Normalize(V(0, .51f, .86f));
                Badge(mark, spine, .069f, .086f, Seam);
                Badge(mark + normal * .002f, spine, .060f, .076f, Pearl);
                Badge(mark + normal * .004f, spine, .045f, .059f, 0xf39749);
                Badge(mark + normal * .006f, spine, .019f, .030f, 0xffe9a7);
                StandCollar();
                // Different team uniform cuts: split jacket tails, short racing fins, or skirt-panel tabs.
                for (int s = -1; s <= 1; s += 2)
                {
                    float flare = pilot == 1 ? .205f : pilot == 2 ? .251f : .193f;
                    float length = pilot == 1 ? -.35f : pilot == 2 ? -.39f : -.32f;
                    Strip(style.Panel, V(s * .105f, .067f, -.066f), V(s * .132f, .061f, -.192f),
                        V(s * flare, .076f, length), .052f, .064f);
                    Strip(style.Accent, V(s * .137f, .079f, -.104f), V(s * .156f, .075f, -.200f),
                        V(s * (flare + .012f), .083f, length + .018f), .009f, .014f);
                }
            }

            private void Badge(Vector3 c, Vector3 spine, float width, float length, int color)
            {
                Vector3 x = Vector3.UnitX * width, z = spine * length;
                Quad(c - z, c + x, c + z, c - x, color);
            }

            private void JacketShell()
            {
                // The lowered front of the waistband, arched lumbar panel and tapered neck
                // form one shell with the sleeves tucked into the shoulder sockets.
                FittedShell(style.Suit, 28,
                    Ring(V(0,-.073f,-.235f),.083f,.064f), Ring(V(0,-.056f,-.209f),.133f,.088f),
                    Ring(V(0,-.033f,-.164f),.155f,.103f), Ring(V(0,-.011f,-.117f),.150f,.098f),
                    Ring(V(0, .013f,-.059f),.125f,.087f), Ring(V(0, .042f, .008f),.112f,.079f),
                    Ring(V(0, .075f, .075f),.120f,.087f), Ring(V(0, .111f, .133f),.142f,.102f),
                    Ring(V(0, .150f, .198f),.162f,.111f), Ring(V(0, .186f, .250f),.176f,.108f),
                    Ring(V(0, .212f, .282f),.183f,.094f), Ring(V(0, .232f, .310f),.164f,.084f),
                    Ring(V(0, .247f, .335f),.117f,.074f), Ring(V(0, .264f, .365f),.078f,.062f));
            }

            private void StandCollar()
            {
                // Open the collar at the chin. Its lip follows the neck and falls towards the zip.
                var collar = V(0,.263f,.362f);
                var spine = Vector3.Normalize(V(0,.51f,.86f));
                var dorsal = Vector3.Normalize(V(0,.86f,-.51f));
                int binding = pilot == 2 ? 0x88c7de : style.Accent;
                int rim = style.Panel;
                Vector3 Point(float angle, float height)
                {
                    float rise = .052f + .015f*Cos(angle);
                    return collar + spine*(height*rise) + Vector3.UnitX*(Sin(angle)*(.083f-.006f*height))
                        + dorsal*(Cos(angle)*(.070f-.010f*height));
                }
                for (int i=0; i<24; i++)
                {
                    float a = -2.88f + 5.76f*i/24, b = -2.88f + 5.76f*(i+1)/24;
                    Quad(Point(a,0),Point(b,0),Point(b,.78f),Point(a,.78f),style.Suit);
                    Quad(Point(a,.78f),Point(b,.78f),Point(b,.88f),Point(a,.88f),binding);
                    Quad(Point(a,.88f),Point(b,.88f),Point(b,1),Point(a,1),rim);
                }
                var zip = new[] { V(0,-.063f,-.018f), V(0,-.026f,.049f), V(0,-.003f,.123f),
                    V(0,.017f,.185f), V(0,.053f,.258f), V(0,.094f,.308f),
                    V(0,.131f,.331f), V(0,.160f,.356f), V(0,.184f,.375f), Point(3.14f,.34f) };
                Braid(Seam,.0055f,zip);
                for (int i=0; i<zip.Length; i++) zip[i] -= dorsal*.003f;
                Braid(0xc0bdba,.0024f,zip);
                var slider = zip[7]-dorsal*.005f;
                Sweep(0xa4a3ac, 8, Ring(slider-spine*.012f,.006f,.004f),
                    Ring(slider,.008f,.005f),Ring(slider+spine*.009f,.005f,.004f));
            }

            // Use surface tangents for the normals, including the longitudinal taper.
            // Shared rings at elbows and knees stay watertight as their vertices articulate.
            private void FittedShell(int color, int sides, params Section[] rows)
            {
                int last = rows.Length - 1;
                var positions = new Vector3[rows.Length, sides];
                var vertices = new Vertex[rows.Length, sides];
                var across = Math.Abs(Vector3.Normalize(rows[1].Center - rows[0].Center).X) > .94f
                    ? Vector3.UnitZ : Vector3.UnitX;
                for (int i = 0; i <= last; i++)
                {
                    var tangent = Vector3.Normalize(rows[Math.Min(i+1,last)].Center - rows[Math.Max(i-1,0)].Center);
                    across = Vector3.Normalize(across - tangent * Vector3.Dot(tangent, across));
                    var up = Vector3.Cross(tangent, across);
                    for (int j = 0; j < sides; j++)
                    {
                        float angle = j * Tau / sides;
                        positions[i,j] = rows[i].Center + across * (Cos(angle) * rows[i].Width)
                            + up * (Sin(angle) * rows[i].Depth);
                    }
                }
                for (int i = 0; i <= last; i++)
                for (int j = 0; j < sides; j++)
                {
                    var around = positions[i,(j+1)%sides] - positions[i,(j+sides-1)%sides];
                    var along = positions[Math.Min(last,i+1),j] - positions[Math.Max(0,i-1),j];
                    vertices[i,j] = Lit(positions[i,j], Vector3.Normalize(Vector3.Cross(around,along)), color, rows[i].Flex);
                }
                for (int j = 0; j < sides; j++)
                {
                    int next = (j + 1) % sides;
                    var rootNormal = Vector3.Normalize(rows[0].Center - rows[1].Center);
                    var tipNormal = Vector3.Normalize(rows[last].Center - rows[last-1].Center);
                    Tri(Lit(rows[0].Center,rootNormal,color,rows[0].Flex),vertices[0,next],vertices[0,j]);
                    Tri(Lit(rows[last].Center,tipNormal,color,rows[last].Flex),vertices[last,j],vertices[last,next]);
                    for (int i = 1; i <= last; i++)
                    {
                        Tri(vertices[i-1,j], vertices[i-1,next], vertices[i,next]);
                        Tri(vertices[i-1,j], vertices[i,next], vertices[i,j]);
                    }
                }
            }

            private void Arm(int side)
            {
                bone = 10;
                float s = side;
                bool leading = side == (pilot == 1 || pilot == 3 ? -1 : 1);
                var shoulder = Shoulder(side);
                var elbow = Elbow(side);
                var wrist = Wrist(side);
                var dir = Vector3.Normalize(wrist - elbow);
                var upper = Vector3.Normalize(elbow-shoulder);
                var across = Vector3.Normalize(Vector3.Cross(Vector3.UnitY, dir));
                var top = Vector3.Normalize(Vector3.Cross(dir, across));
                FittedShell(style.Suit, 18,
                    Ring(shoulder-upper*.045f,.043f,.039f,10), Ring(shoulder,.067f,.062f,10),
                    Ring(shoulder+upper*.036f,.074f,.069f,10), Ring(Vector3.Lerp(shoulder,elbow,.40f),.061f,.058f,10),
                    Ring(Vector3.Lerp(shoulder,elbow,.60f),.056f,.053f,10), Ring(Vector3.Lerp(shoulder,elbow,.82f),.044f,.043f,10),
                    Ring(elbow,.041f,.040f,10), Ring(elbow+dir*.024f,.044f,.042f,11),
                    Ring(Vector3.Lerp(elbow,wrist,.28f),.050f,.046f,11), Ring(Vector3.Lerp(elbow,wrist,.47f),.047f,.039f,11),
                    Ring(Vector3.Lerp(elbow,wrist,.72f),.037f,.032f,11), Ring(wrist,.028f,.022f,11));
                bone = 11;
                Sweep(Seam, 14, Ring(wrist-dir*.015f,.032f,.025f), Ring(wrist+dir*.008f,.030f,.023f));
                var palm = wrist + dir * .074f;
                FittedShell(Seam, 16, Ring(wrist,.028f,.021f), Ring(wrist+dir*.026f,.034f,.023f),
                    Ring(palm-dir*.021f,.038f,.020f), Ring(palm,.032f,.017f));
                var handPatch = wrist+dir*.044f + top*.019f;
                Quad(handPatch-across*.023f-dir*.015f,handPatch+across*.022f-dir*.010f,
                    handPatch+across*.017f+dir*.016f,handPatch-across*.018f+dir*.014f,style.Panel);
                for (int i = 0; i < 4; i++)
                {
                    float spread = (i - 1.5f) * .016f;
                    float length = .060f - .008f * Math.Abs(i-1);
                    var knuckle = palm + across*spread - dir*(.004f*Math.Abs(i-1));
                    var middle = knuckle + dir*length*.55f + across*spread*.13f - top*.003f;
                    var tip = middle + dir*length*.45f + across*spread*.12f - top*(leading ? .007f : .015f);
                    Sweep(Skin, 8, Ring(knuckle,.0079f,.0086f), Ring(middle,.0071f,.0074f),
                        Ring(tip-dir*.005f,.0054f,.0056f), Ring(tip,.0027f,.0030f));
                }
                var thumb = wrist + dir*.029f - across*s*.024f;
                Sweep(Skin, 10, Ring(thumb,.011f,.011f), Ring(thumb+dir*.018f-across*s*.020f,.011f,.010f),
                    Ring(thumb+dir*.041f-across*s*.028f-top*.007f,.007f,.007f),
                    Ring(thumb+dir*.047f-across*s*.027f-top*.010f,.003f,.004f));
            }
            private void Leg(int side)
            {
                float s = side;
                bone = 20;
                var hip = Hip(side);
                var knee = Knee(side);
                var ankle = Ankle(side);
                var shin = Vector3.Normalize(ankle - knee);
                var thigh = Vector3.Normalize(knee-hip);
                FittedShell(style.Suit, 20, Ring(hip - thigh*.032f,.078f,.077f,20),
                    Ring(hip+thigh*.015f,.095f,.091f,20), Ring(Vector3.Lerp(hip,knee,.22f),.099f,.094f,20),
                    Ring(Vector3.Lerp(hip,knee,.39f),.092f,.088f,20), Ring(Vector3.Lerp(hip,knee,.59f),.078f,.079f,20),
                    Ring(Vector3.Lerp(hip,knee,.82f),.061f,.064f,20), Ring(knee,.054f,.056f,20),
                    Ring(knee+shin*.035f,.052f,.053f,21), Ring(Vector3.Lerp(knee,ankle,.23f),.063f,.062f,21),
                    Ring(Vector3.Lerp(knee,ankle,.37f),.069f,.064f,21), Ring(Vector3.Lerp(knee,ankle,.52f),.060f,.055f,21),
                    Ring(Vector3.Lerp(knee,ankle,.77f),.044f,.041f,21), Ring(ankle,.038f,.035f,21));
                bone = 21;
                var boot = Vector3.Lerp(knee, ankle, .59f);
                var heel = ankle + V(0, .016f, -.056f);
                var toe = ankle + V(s * .006f, -.117f, .033f);
                FittedShell(Pearl, 18, Ring(boot, .057f, .057f),
                    Ring(Vector3.Lerp(boot,ankle,.18f), .061f, .060f),
                    Ring(Vector3.Lerp(boot,ankle,.56f), .053f, .052f),
                    Ring(ankle, .059f, .055f), Ring(heel, .057f, .045f));
                Sweep(style.Accent, 12, Ring(boot, .061f, .062f), Ring(boot + shin * .022f, .059f, .061f));
                FittedShell(Pearl, 18, Ring(heel, .055f, .046f), Ring(Vector3.Lerp(heel,toe,.32f), .055f, .052f),
                    Ring(Vector3.Lerp(heel,toe,.62f), .060f, .051f), Ring(Vector3.Lerp(heel,toe,.88f), .054f, .037f),
                    Ring(toe, .045f, .026f));
                var sole = V(0, -.008f, -.035f);
                Sweep(Sole, 14, Ring(heel + sole, .063f, .034f),
                    Ring(Vector3.Lerp(heel, toe, .68f) + sole, .067f, .032f), Ring(toe + sole, .049f, .018f));
                // A fastener on the side bridges the boot upper and its anti-gravity rail.
                var lateral = Vector3.UnitX*s;
                var latch = Vector3.Lerp(boot,ankle,.63f) + lateral*.051f;
                Sweep(Sole, 16, Ring(latch,.021f,.019f), Ring(latch+lateral*.006f,.022f,.020f));
                Sweep(style.Accent, 16, Ring(latch+lateral*.006f,.014f,.013f), Ring(latch+lateral*.009f,.013f,.012f));
                var upperTrim = boot+lateral*.054f;
                Braid(style.Panel,.0045f,upperTrim,Vector3.Lerp(boot,ankle,.36f)+lateral*.058f,latch);
                var blade = heel + lateral*.042f;
                var baseEdge = blade + V(s*.011f,-.010f,-.046f);
                var finTip = blade + V(s*.029f,.043f,-.108f);
                var finRoot = blade + V(s*.012f,.040f,-.013f);
                Quad(blade, finRoot, finTip, baseEdge, Sole);
                Quad(blade+lateral*.002f, finRoot+lateral*.002f,
                    Vector3.Lerp(finTip,finRoot,.12f)+lateral*.002f, Vector3.Lerp(baseEdge,blade,.24f)+lateral*.002f,
                    style.Panel);
                Braid(Glow, .008f, heel + V(s * .038f, -.003f, -.060f),
                    Vector3.Lerp(heel, toe, .6f) + V(s * .041f, -.012f, -.062f), toe + V(s * .025f, -.014f, -.049f));
            }
        }
    }
}
