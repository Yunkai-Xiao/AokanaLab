using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace FirstCheque
{
    // This scenery is assembled in room-local coordinates. Interaction targets and people
    // are owned by the game, so the entire tabletop above y=1.25 stays available to them.
    public static class StudioWorld
    {
        public static void Build(Transform parent, string site)
        {
            var room = new GameObject("Miniature · " + site);
            room.transform.SetParent(parent, false);
            var b = new RoomModel(room.transform);
            if(site=="yard"){b.FreightYard();b.Finish(site);return;}
            b.Architecture(site);
            switch (site)
            {
                case "night": b.Bakery(); break;
                case "clear": b.Lab(); break;
                case "class": b.School(); break;
                default: b.Office(); break;
            }
            b.Finish(site);
        }
    }

    internal class StudioMeshOwner : MonoBehaviour
    {
        internal readonly List<Mesh> meshes = new List<Mesh>();
        void OnDestroy() { foreach (var mesh in meshes) if (mesh != null) Destroy(mesh); }
    }

    internal sealed partial class RoomModel
    {
        const string Wood="#925d3b", Honey="#b48050", DarkWood="#603e2f", Brass="#ceaa60", Ink="#293e38",
            Cream="#ede1be", Pale="#f5eace", Sage="#849377", Pine="#486b57", Iron="#526865", Copper="#ac6c43",
            Rust="#aa5b42", Aqua="#79a6a2", Stone="#aeab92", Blue="#58767d";
        struct Face { public Vector3 a,b,c; public Face(Vector3 a, Vector3 b, Vector3 c) {this.a=a;this.b=b;this.c=c;} }
        readonly Dictionary<string,List<Face>> groups=new Dictionary<string,List<Face>>();
        static readonly Dictionary<string,Material> paints=new Dictionary<string,Material>();
        readonly Transform root;
        Matrix4x4 tr=Matrix4x4.identity;
        internal RoomModel(Transform root) {this.root=root;}
        static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
        static Color Paint(string hex) {Color c; return ColorUtility.TryParseHtmlString(hex,out c)?c:Color.white;}
        // A local group makes wall-mounted and rotated assemblies as easy to draw as furniture.
        void At(float x,float y,float z,float yaw,Action draw)
        {
            var save=tr; tr=tr*Matrix4x4.TRS(V(x,y,z),Quaternion.Euler(0,yaw,0),Vector3.one);
            draw(); tr=save;
        }
        void Tri(string color,Vector3 a,Vector3 b,Vector3 c)
        {
            if(!groups.TryGetValue(color,out var g)){g=new List<Face>();groups.Add(color,g);}
            g.Add(new Face(tr.MultiplyPoint3x4(a),tr.MultiplyPoint3x4(b),tr.MultiplyPoint3x4(c)));
        }
        void Quad(string color,Vector3 a,Vector3 b,Vector3 c,Vector3 d){Tri(color,a,b,c);Tri(color,a,c,d);}
        void Box(float x,float y,float z,float w,float h,float d,string col,float yaw=0)
        {
            Shape(V(x,y,z),V(w,h,d),Quaternion.Euler(0,yaw,0),col,0);
        }
        void Slab(float x,float y,float z,float w,float h,float d,string col,float chamfer=.035f)
        {Shape(V(x,y,z),V(w,h,d),Quaternion.identity,col,chamfer);}
        // Octagonal plan cut from a solid board. Winding faces outwards on all sides.
        void Shape(Vector3 p,Vector3 size,Quaternion rot,string col,float cut)
        {
            float a=size.x*.5f,b=size.y*.5f,c=size.z*.5f;
            cut=Mathf.Min(cut,a*.45f,c*.45f);
            Vector2[] rim=cut<=0?new[]{new Vector2(-a,-c),new Vector2(-a,c),new Vector2(a,c),new Vector2(a,-c)}:
                new[]{new Vector2(-a+cut,-c),new Vector2(-a,-c+cut),new Vector2(-a,c-cut),new Vector2(-a+cut,c),
                new Vector2(a-cut,c),new Vector2(a,c-cut),new Vector2(a,-c+cut),new Vector2(a-cut,-c)};
            var top=new Vector3[rim.Length];var bot=new Vector3[rim.Length];
            for(int i=0;i<rim.Length;i++){top[i]=p+rot*V(rim[i].x,b,rim[i].y);bot[i]=p+rot*V(rim[i].x,-b,rim[i].y);}
            for(int i=0;i<rim.Length;i++){int j=(i+1)%rim.Length;Quad(col,bot[i],bot[j],top[j],top[i]);}
            for(int i=1;i<rim.Length-1;i++){Tri(col,top[0],top[i],top[i+1]);Tri(col,bot[0],bot[i+1],bot[i]);}
        }
        void Beam(Vector3 a,Vector3 b,float width,float depth,string col)
        {Shape((a+b)*.5f,V(width,(b-a).magnitude,depth),Quaternion.FromToRotation(Vector3.up,b-a),col,0);}
        // Stacked frusta also form wheels, ceramic pots, bread and faceted metal tanks.
        void Lathe(Vector3 at,Quaternion rot,float[] y,float[] r,float zRatio,string col,int sides=12)
        {
            Vector3 Ring(int n,int i)
            {float s=i*(Mathf.PI*2/sides);return at+rot*V(Mathf.Sin(s)*r[n],y[n],Mathf.Cos(s)*r[n]*zRatio);}
            int last=y.Length-1;
            for(int i=0;i<sides;i++){
                int j=(i+1)%sides;
                for(int n=0;n<last;n++)Quad(col,Ring(n,i),Ring(n,j),Ring(n+1,j),Ring(n+1,i));
                Tri(col,at+rot*V(0,y[last],0),Ring(last,i),Ring(last,j));
                Tri(col,at+rot*V(0,y[0],0),Ring(0,j),Ring(0,i));
            }
        }
        void Spool(float x,float y,float z,float radius,float height,string color,int sides=12)
        {Lathe(V(x,y,z),Quaternion.identity,new[]{0f,height},new[]{radius,radius},1,color,sides);}
        void Tube(Vector3 a,Vector3 b,float radius,string col,int sides=8)
        {Lathe(a,Quaternion.FromToRotation(Vector3.up,b-a),new[]{0f,(b-a).magnitude},new[]{radius,radius},1,col,sides);}
        void Oval(Vector3 p,Vector3 s,string col,float rotZ=0,int sides=12)
        {Lathe(p,Quaternion.Euler(0,0,rotZ),new[]{-s.y*.5f,-s.y*.34f,0f,s.y*.34f,s.y*.5f},
            new[]{s.x*.10f,s.x*.39f,s.x*.5f,s.x*.39f,s.x*.10f},s.z/s.x,col,sides);}
        internal void Architecture(string site)
        {
            bool bakery=site=="night", lab=site=="clear", school=site=="class";
            string wall=bakery?"#e5bd8e":lab?"#aac3b2":school?"#c3c5ab":"#d4c6a8";
            string panel=bakery?"#a55f45":lab?"#557e78":school?"#747f68":"#66806a";
            string plinth=bakery?"#76584a":lab?"#3e625f":school?"#545c56":"#435e4d";
            Slab(0,-.46f,0,8.66f,.28f,6.68f,Ink,.21f);
            Slab(0,-.305f,0,8.57f,.085f,6.59f,Brass,.19f);
            Slab(0,-.19f,0,8.48f,.19f,6.50f,plinth,.17f);
            Slab(0,-.066f,0,8.37f,.09f,6.39f,DarkWood,.13f);
            if(lab || bakery){
                string[] tiles=lab?new[]{"#aea997","#b8b39f","#b5b09e"}:new[]{"#b28361","#bf9270","#b98c68"};
                for(int i=0;i<12;i++)for(int k=0;k<9;k++)Box(-3.80f+i*.69f,-.008f,-2.78f+k*.69f,.681f,.046f,.68f,tiles[(i+2*k)%3]);
            }else{
                string[] floor=school?new[]{"#a7815c","#b18c68","#a88161","#b49a74"}:new[]{"#ad875c","#bd9a72","#aa825b","#bc946a"};
                for(int z=0;z<17;z++){float pos=-4.13f;int col=z;while(pos<4.12f){
                    float length=Mathf.Min(4.13f-pos,col==z?1.0f+(z%3)*.75f:2.55f);
                    Box(pos+length/2,-.003f,-2.98f+z*.366f,length-.012f,.04f,.356f,floor[col%4]);pos+=length;col++;}}
            }
            // Genuine window aperture with a tiny street scene on the other side.
            float wx=.56f,ww=3.52f,wy=1.38f,wh=1.77f,top=3.54f;
            float x1=wx-ww*.5f,x2=wx+ww*.5f;
            Box((-4.12f+x1)/2,top/2,3.12f,x1+4.12f,top,.15f,wall);
            Box((4.14f+x2)/2,top/2,3.12f,4.14f-x2,top,.15f,wall);
            Box(wx,wy*.5f,3.12f,ww,wy,.15f,wall);
            Box(wx,(top+wy+wh)*.5f,3.12f,ww,top-wy-wh,.15f,wall);
            Box(-4.14f,top*.5f,.02f,.15f,top,6.28f,wall);
            Box(0,top+.02f,3.12f,8.45f,.12f,.20f,DarkWood);
            Box(-4.14f,top+.02f,0,.21f,.12f,6.39f,DarkWood);
            Box(0,.49f,3.019f,8.27f,.98f,.055f,panel);
            Box(-4.043f,.49f,.01f,.055f,.98f,6.25f,panel);
            for(int i=0;i<16;i++)Box(-4.04f+i*.53f,.5f,2.982f,.029f,.93f,.027f,plinth);
            for(int i=0;i<12;i++)Box(-4.003f,.5f,-2.99f+i*.53f,.026f,.93f,.029f,plinth);
            Box(0,1.01f,3.005f,8.28f,.08f,.109f,Honey);
            Box(-4.01f,1.01f,.01f,.109f,.08f,6.25f,Honey);
            Box(0,.09f,2.99f,8.3f,.15f,.11f,DarkWood);Box(-4,.09f,0,.11f,.15f,6.3f,DarkWood);
            Box(-4.12f,1.76f,-3.12f,.19f,3.57f,.16f,DarkWood);
            Box(4.12f,1.76f,3.12f,.17f,3.57f,.2f,DarkWood);
            string sky=bakery?"#dca78d":school?"#63788c":lab?"#a1bdc1":"#aec4b3";
            string skyline=bakery?"#a79283":school?"#576e77":lab?"#87a39e":"#8a9c91";
            Box(wx,2.28f,3.45f,ww+.23f,2.1f,.04f,sky);
            Tube(V(wx+1.14f,wy+1.38f,3.404f),V(wx+1.14f,wy+1.38f,3.393f),school?.11f:.17f,school?"#e2d6a0":"#e1ce9f",20);
            for(int i=0;i<8;i++){
                float bx=x1+i*.49f+.17f, h=.53f+((i*7)%4)*.18f;
                Box(bx,wy+h*.5f,3.37f,.43f,h,.06f,skyline);
                Box(bx,wy+h,3.36f,.455f,.032f,.08f,school?"#526679":Iron);
                for(int t=0;t<3;t++)for(int j=0;j<2;j++){
                    if(.19f+t*.22f<h)Box(bx-.105f+j*.17f,wy+.13f+.22f*t,3.325f,.068f,.083f,.02f,
                        school && (i+j+t)%3!=0?"#d5af72":bakery?"#e1bc83":"#b9c9b7");
                }
            }
            Box(wx,wy-.006f,2.97f,ww+.28f,.10f,.34f,Honey);
            Box(wx,wy+wh,3.04f,ww+.12f,.10f,.17f,DarkWood);
            for(int k=0;k<5;k++)Box(x1+ww*k/4,wy+wh*.5f,3.04f,k==0||k==4?.105f:.055f,wh,.14f,DarkWood);
            Box(wx,wy+wh*.67f,3.035f,ww,.054f,.15f,DarkWood);
            // Natural border and tiny inlaid brass tacks on the cutaway sides.
            Box(0,.018f,-3.11f,8.27f,.055f,.085f,Honey);Box(4.10f,.018f,0,.085f,.055f,6.23f,Honey);
            for(int i=0;i<7;i++)Spool(-3.65f+i*1.2f,.047f,-3.11f,.018f,.008f,Brass,8);
        }
        internal void Finish(string site)
        {
            foreach(var g in groups) {
                var go=new GameObject("Enamel "+g.Key);go.transform.SetParent(root,false);
                var v=new List<Vector3>(g.Value.Count*3);var n=new List<Vector3>(g.Value.Count*3);
                var idx=new List<int>(g.Value.Count*3);
                foreach(var f in g.Value){var normal=Vector3.Cross(f.b-f.a,f.c-f.a).normalized;
                    int first=v.Count; v.Add(f.a);v.Add(f.b);v.Add(f.c);n.Add(normal);n.Add(normal);n.Add(normal);
                    idx.Add(first);idx.Add(first+1);idx.Add(first+2);}
                var mesh=new Mesh {name="Miniature "+g.Key};
                if(v.Count>65535)mesh.indexFormat=IndexFormat.UInt32;
                mesh.SetVertices(v);mesh.SetNormals(n);mesh.SetTriangles(idx,0);mesh.RecalculateBounds();
                go.AddComponent<MeshFilter>().sharedMesh=mesh;
                if(!paints.TryGetValue(g.Key,out var mat)){
                    var shader=Shader.Find("Standard")??Shader.Find("Legacy Shaders/Diffuse")??Shader.Find("Sprites/Default");
                    mat=new Material(shader){name="Studio "+g.Key,color=Paint(g.Key)};
                    if(mat.HasProperty("_Glossiness"))mat.SetFloat("_Glossiness",g.Key==Brass?.47f:.20f);
                    paints[g.Key]=mat;
                }
                go.AddComponent<MeshRenderer>().sharedMaterial=mat;
                var owner=root.GetComponent<StudioMeshOwner>()??root.gameObject.AddComponent<StudioMeshOwner>();owner.meshes.Add(mesh);
            }
        }
    }
}
