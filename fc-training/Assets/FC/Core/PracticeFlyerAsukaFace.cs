using System;
using System.Numerics;

namespace FC.Core
{
    public static partial class PracticeFlyer
    {
        private sealed partial class Figure
        {
            // Height, half-width, front plane and rear plane in head-local metres.
            // The mandible recedes towards the ears while the point of the chin stays forward.
            private static readonly Vector4[] AsukaSkull =
            {
                new Vector4(-.130f,.004f,.078f,.075f),
                new Vector4(-.125f,.024f,.087f,.052f),
                new Vector4(-.115f,.046f,.096f,.023f),
                new Vector4(-.097f,.071f,.101f,-.020f),
                new Vector4(-.073f,.094f,.112f,-.053f),
                new Vector4(-.044f,.111f,.113f,-.085f),
                new Vector4(-.015f,.124f,.115f,-.108f),
                new Vector4( .016f,.130f,.116f,-.122f),
                new Vector4( .048f,.133f,.118f,-.128f),
                new Vector4( .078f,.134f,.119f,-.128f),
                new Vector4( .109f,.119f,.108f,-.119f),
                new Vector4( .140f,.085f,.081f,-.094f),
                new Vector4( .160f,.042f,.040f,-.056f),
                new Vector4( .168f,.005f,.000f,-.009f)
            };

            private static Vector4 AsukaSection(float y)
            {
                int last = AsukaSkull.Length - 1;
                int k = 0;
                while (k < last - 1 && AsukaSkull[k+1].X < y) k++;
                var a = AsukaSkull[k]; var b = AsukaSkull[k+1];
                var previous = AsukaSkull[Math.Max(0,k-1)];
                var next = AsukaSkull[Math.Min(last,k+2)];
                float t = Math.Clamp((y-a.X)/(b.X-a.X),0f,1f);
                float u = 1f-t;
                var from = (b-previous)*((b.X-a.X)/(b.X-previous.X));
                var to = (next-a)*((b.X-a.X)/(next.X-a.X));
                return a*(u*u*(1f+2f*t)) + b*(t*t*(3f-2f*t)) + from*(t*u*u) - to*(t*t*u);
            }

            private static float AsukaFront(Vector4 row, float x, float y)
            {
                float radius = Math.Min(1f,Math.Abs(x)/row.Y);
                float middle = (row.Z+row.W)*.5f;
                // The portrait has a broad forward facial plane that falls away sharply at the temples.
                float arch = (float)Math.Sqrt(Math.Max(0,1f-radius*radius));
                float z = middle + (row.Z-middle)*arch*(1f + .26f*radius*radius);
                float side = Math.Abs(x);
                float nose = .011f*FacialPlane(x,y-.008f,.015f,.050f)
                    + .019f*FacialPlane(x,y+.021f,.014f,.034f)
                    + .019f*FacialPlane(x,y+.034f,.015f,.014f)
                    + .006f*FacialPlane(side-.013f,y+.038f,.008f,.007f);
                float cheeks = .008f*FacialPlane(side-.076f,y+.020f,.037f,.027f)
                    - .005f*FacialPlane(side-.087f,y+.065f,.025f,.019f);
                float orbit = -.010f*FacialPlane(side-.060f,y-.015f,.040f,.020f)
                    + .006f*FacialPlane(side-.060f,y-.045f,.044f,.016f);
                float mouthLine = -.067f + .006f*Math.Min(1f,side*side/(.026f*.026f));
                float lips = .0045f*FacialPlane(x,y+.057f,.028f,.011f)
                    + .0055f*FacialPlane(x,y+.078f,.021f,.010f)
                    - .0025f*FacialPlane(x,y-mouthLine,.026f,.006f)
                    + .004f*FacialPlane(x,y+.105f,.035f,.020f);
                return z + arch * (nose + cheeks + orbit + lips);
            }

            private void AsukaFace()
            {
                const int sides = 80, levels = 60;
                var points = new Vector3[levels+1,sides];
                var mesh = new Vertex[levels+1,sides];
                for (int j=0; j<=levels; j++)
                {
                    float y = -.130f + .298f*j/levels;
                    var row = AsukaSection(y);
                    float middle = (row.Z+row.W)*.5f;
                    for (int i=0; i<sides; i++)
                    {
                        float angle = Tau*i/sides;
                        float x = row.Y*Sin(angle);
                        float z = Cos(angle) >= 0 ? AsukaFront(row,x,y) : middle+(middle-row.W)*Cos(angle);
                        points[j,i] = HeadCenter + V(x,y,z);
                    }
                }
                for (int j=0; j<=levels; j++)
                for (int i=0; i<sides; i++)
                {
                    var across = points[j,(i+1)%sides]-points[j,(i+sides-1)%sides];
                    var up = points[Math.Min(levels,j+1),i]-points[Math.Max(0,j-1),i];
                    var n = Vector3.Normalize(Vector3.Cross(across,up));
                    mesh[j,i] = new Vertex(points[j,i],Skin,100,default,n);
                }
                for (int i=0; i<sides; i++)
                {
                    int next = (i+1)%sides;
                    for (int j=1; j<=levels; j++)
                    {
                        Tri(mesh[j-1,i],mesh[j-1,next],mesh[j,next]);
                        Tri(mesh[j-1,i],mesh[j,next],mesh[j,i]);
                    }
                    var chin = (points[0,0]+points[0,sides/2])*.5f;
                    var crown = (points[levels,0]+points[levels,sides/2])*.5f;
                    Tri(new Vertex(chin,Skin,100,default,-Vector3.UnitY),mesh[0,next],mesh[0,i]);
                    Tri(new Vertex(crown,Skin,100,default,Vector3.UnitY),mesh[levels,i],mesh[levels,next]);
                }
                for (int side=-1; side<=1; side+=2)
                {
                    AsukaEye(side);
                    AsukaEar(side);
                }
            }

            // The curved ocular surface lies inside the hollow of the orbit. Its upper and
            // lower transitions rise into lid folds. The iris and blinking lashes follow this surface.
            private void AsukaEye(int side)
            {
                const int columns = 22, rows = 12;
                var grid = new Vertex[rows+1,columns+1];
                Vector3 Point(float u, float v)
                {
                    float arc = Sin((float)Math.PI*u);
                    float x = side*(.025f+.083f*u);
                    float corners = .014f+.006f*u;
                    float top = corners + .020f*arc;
                    float bottom = corners - .018f*arc;
                    float y = bottom+(top-bottom)*v;
                    float depth = AsukaFront(AsukaSection(y),x,y);
                    float cornea = arc*(.0075f*Sin((float)Math.PI*v)+.0020f);
                    float fold = .002f*arc*FacialPlane(0,v-.88f,1f,.10f);
                    return HeadCenter + V(x,y,depth+.00025f+cornea+fold);
                }
                for (int j=0; j<=rows; j++)
                for (int i=0; i<=columns; i++)
                {
                    float u = .012f+.976f*i/columns, v = j/(float)rows;
                    var du = Point(u+.001f,v)-Point(u-.001f,v);
                    var dv = Point(u,v+.001f)-Point(u,v-.001f);
                    var n = Vector3.Normalize(Vector3.Cross(du,dv)*side);
                    grid[j,i] = new Vertex(Point(u,v),Skin,100,default,n);
                    if (j==0 || i==0) continue;
                    Tri(grid[j-1,i-1],grid[j-1,i],grid[j,i]);
                    Tri(grid[j-1,i-1],grid[j,i],grid[j,i-1]);
                }
            }

            private void AsukaEar(int side)
            {
                // Concentric, non-circular folds form the helix, bowl and tragus as a single cup.
                const int samples = 24;
                float[] scale = { .04f,.27f,.57f,.76f,.91f,1f,.94f };
                float[] ridge = { .008f,.008f,.005f,.012f,.015f,.010f,.000f };
                int[] color = { 0xe8aa9c,0xe9ada4,0xe3a193,0xf2bdb1,0xffdbca,0xf8c8b9,0xf4b6aa };
                var previous = new Vertex[samples];
                var current = new Vertex[samples];
                for (int row=0; row<scale.Length; row++)
                {
                    for (int i=0; i<samples; i++)
                    {
                        float angle = Tau*i/samples;
                        float y = (.027f+.003f*Sin(angle))*Sin(angle)*scale[row];
                        float z = .014f*Cos(angle)*scale[row] - .19f*y;
                        var p = HeadCenter + V(side*(.124f+ridge[row]+.07f*y),y-.008f,z+.004f);
                        var n = Vector3.Normalize(V(side*(row==6?.24f:1f),.36f*Sin(angle),.36f*Cos(angle)));
                        current[i] = new Vertex(p,color[row],30,default,n);
                    }
                    if (row>0) for (int i=0;i<samples;i++)
                    {
                        int n=(i+1)%samples;
                        Tri(previous[i],previous[n],current[n]); Tri(previous[i],current[n],current[i]);
                    }
                    var swap=previous;previous=current;current=swap;
                }
            }
        }
    }
}
