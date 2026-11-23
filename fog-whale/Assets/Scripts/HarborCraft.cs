using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Small flat-shaded meshes keep the diorama and its portrait miniatures identical.
internal sealed class HarborCraft
{
    readonly List<Vector3> vertices = new List<Vector3>();
    readonly List<Color32> paint = new List<Color32>();
    readonly List<int> triangles = new List<int>();

    public static Color32 Ink(string hex)
    {
        ColorUtility.TryParseHtmlString("#" + hex, out var c);
        return c;
    }

    public void Face(Vector3 a, Vector3 b, Vector3 c, Color32 color)
    {
        int k = vertices.Count;
        vertices.Add(a); vertices.Add(b); vertices.Add(c);
        paint.Add(color); paint.Add(color); paint.Add(color);
        triangles.Add(k); triangles.Add(k + 1); triangles.Add(k + 2);
    }

    public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Color32 color)
    {
        Face(a,b,c,color); Face(a,c,d,color);
    }

    public void Box(Vector3 p, Vector3 size, Color32 c)
    {
        var s = size * .5f;
        Vector3 v0=p+new Vector3(-s.x,-s.y,-s.z), v1=p+new Vector3(s.x,-s.y,-s.z);
        Vector3 v2=p+new Vector3(s.x,s.y,-s.z), v3=p+new Vector3(-s.x,s.y,-s.z);
        Vector3 v4=v0+Vector3.forward*size.z,v5=v1+Vector3.forward*size.z,v6=v2+Vector3.forward*size.z,v7=v3+Vector3.forward*size.z;
        Quad(v3,v2,v1,v0,c); Quad(v4,v5,v6,v7,c);
        Quad(v7,v6,v2,v3,c); Quad(v0,v1,v5,v4,c);
        Quad(v4,v7,v3,v0,c); Quad(v2,v6,v5,v1,c);
    }

    public void Rod(Vector3 a, Vector3 b, float radius, Color32 color, int sides=8)
    {
        Taper(a,b,radius,radius,color,sides);
    }

    public void Taper(Vector3 a, Vector3 b, float r0, float r1, Color32 c, int sides=12)
    {
        Vector3 axis=(b-a).normalized;
        if (axis.sqrMagnitude < .5f) return;
        Vector3 u=Vector3.Cross(axis,Mathf.Abs(axis.y) < .9f ? Vector3.up : Vector3.right).normalized;
        Vector3 v=Vector3.Cross(u,axis);
        for(int i=0;i<sides;i++)
        {
            float a0=2*Mathf.PI*i/sides,a1=2*Mathf.PI*(i+1)/sides;
            Vector3 e=u*Mathf.Cos(a0)+v*Mathf.Sin(a0), f=u*Mathf.Cos(a1)+v*Mathf.Sin(a1);
            Quad(a+e*r0,b+e*r1,b+f*r1,a+f*r0,c);
            Face(a,a+e*r0,a+f*r0,c);
            Face(b,b+f*r1,b+e*r1,c);
        }
    }

    public void Ellipsoid(Vector3 p, Vector3 radius, Color32 c,int sides=12,int rings=6)
    {
        for(int row=0;row<rings;row++)
        for(int col=0;col<sides;col++)
        {
            var a=SpherePoint(p,radius,col,row,sides,rings);
            var b=SpherePoint(p,radius,col+1,row,sides,rings);
            var d=SpherePoint(p,radius,col,row+1,sides,rings);
            var e=SpherePoint(p,radius,col+1,row+1,sides,rings);
            if(row==0) Face(a,d,e,c);
            else if(row==rings-1) Face(a,d,b,c);
            else Quad(a,d,e,b,c);
        }
    }

    static Vector3 SpherePoint(Vector3 p,Vector3 r,int x,int y,int sides,int rings)
    {
        float lon=x*2*Mathf.PI/sides, lat=(float)y/rings*Mathf.PI-Mathf.PI*.5f;
        float co=Mathf.Cos(lat);
        return p+Vector3.Scale(r,new Vector3(Mathf.Cos(lon)*co,Mathf.Sin(lat),Mathf.Sin(lon)*co));
    }

    public void Ring(Vector3 center,Vector3 norm,float radius,float tube,Color32 c,int steps=18)
    {
        Vector3 u=Vector3.Cross(norm,Mathf.Abs(norm.y)<.9f?Vector3.up:Vector3.right).normalized;
        Vector3 v=Vector3.Cross(norm,u).normalized;
        Vector3 prev=center+u*radius;
        for(int i=1;i<=steps;i++)
        {
            float th=i*2*Mathf.PI/steps;
            Vector3 next=center+radius*(Mathf.Cos(th)*u+Mathf.Sin(th)*v);
            Rod(prev,next,tube,c,5); prev=next;
        }
    }

    public Mesh Mesh(string name)
    {
        var m=new Mesh {name=name};
        if(vertices.Count>65535)m.indexFormat=IndexFormat.UInt32;
        m.SetVertices(vertices); m.SetTriangles(triangles,0); m.SetColors(paint); m.RecalculateNormals(); m.RecalculateBounds();
        return m;
    }
}

