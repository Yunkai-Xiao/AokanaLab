using System.Collections.Generic;
using UnityEngine;
namespace LastLift {
public sealed class Tailor {
    public static readonly int[] Colours={0xff6130,0x16d6e3,0x92d932,0xa178fa,0xff3e81,0xffbc24,0x458bff,0xf1ecdf};
    public static Color32 Tint(int v){return new Color32((byte)(v>>16),(byte)(v>>8),(byte)v,255);}
    public static Vector3 W(V p){return new Vector3(p.x,p.y,-p.z);}
    readonly Mesh mesh;
    readonly List<Vector3> vertices=new List<Vector3>(3200),normals=new List<Vector3>(3200);
    readonly List<Color32> paint=new List<Color32>(3200);
    readonly List<int> faces=new List<int>(9200);
    public readonly GameObject Obj;
    public readonly int id;
    static readonly float[] cs=new float[12],sn=new float[12];
    static Tailor(){for(int j=0;j<12;j++){cs[j]=Mathf.Cos(j*Mathf.PI/6);sn[j]=Mathf.Sin(j*Mathf.PI/6);}}
    public Tailor(int id, Material mat){
        this.id=id;
        Obj=new GameObject("Office / "+(id+1),typeof(MeshFilter),typeof(MeshRenderer));
        mesh=new Mesh();mesh.MarkDynamic();
        Obj.GetComponent<MeshFilter>().sharedMesh=mesh;
        Obj.GetComponent<MeshRenderer>().sharedMaterial=mat;
    }
    void Vertex(V v,V normal,int color){
        vertices.Add(W(v));normals.Add(W(normal));paint.Add(Tint(color));
    }
    void Tube(V a,V b,float r,float t,int color,float depth=1){
        V axis=(b-a).Unit;
        if(axis.Len<.2f)return;
        V x=V.Cross(axis,side);
        if(x.Len<.1f)x=V.Cross(axis,V.Up);
        if(x.Len<.1f)x=V.Cross(axis,new V(1,0,0));
        x=x.Unit;V z=V.Cross(x,axis).Unit;
        int start=vertices.Count;
        for(int j=0;j<12;j++){
            V d=x*(cs[j]*depth)+z*sn[j];
            V norm=(d+axis*((r-t)/Mathf.Max(.01f,(b-a).Len))).Unit;
            Vertex(a+d*r,norm,color);Vertex(b+d*t,norm,color);
            int i=start+j*2,k=start+((j+1)%12)*2;
            Tri(i,i+1,k);Tri(k,i+1,k+1);
            if(j>=1&&j<11){Tri(start,i,k);Tri(start+1,i+1,k+1);}
        }
    }
    void Tri(int x,int y,int z){faces.Add(x);faces.Add(y);faces.Add(z);}
    void Oval(V at,V up,float radius,float h,int colour,float d=1){
        Tube(at-up*h,at-up*(h*.57f),radius*.28f,radius*.855f,colour,d);
        Tube(at-up*(h*.57f),at+up*(h*.42f),radius*.855f,radius,colour,d);
        Tube(at+up*(h*.42f),at+up*(h*.86f),radius,radius*.71f,colour,d);
        Tube(at+up*(h*.86f),at+up*h,radius*.71f,radius*.34f,colour,d);
    }
    V side;
    static readonly int[] Hair={0x2b1613,0x131927,0x562612,0x252536,0x27151a,0xe0b262,0x332220,0x858994};
    static readonly int[] Skin={0xf3a16d,0xbc7047,0xf2c49b,0xa6674a,0xffbb8f,0xf1b38a,0xae6640,0xe9a67e};
    public void Fit(V[] b,V facing){
        Obj.SetActive(true);
        vertices.Clear();normals.Clear();paint.Clear();faces.Clear();
        V hip=b[0],chest=b[1],head=b[2],up=(chest-hip).Unit;
        side=(b[4]-b[3]).Unit;
        V f=V.Cross(side,up).Unit;
        if(f.Dot(facing)<0)f=f*-1;
        V neck=(head-chest).Unit;
        V front=(f-neck*f.Dot(neck)).Unit;
        int c=Colours[id],skin=Skin[id],hair=Hair[id];
        int cloth=0xeef0e9,denim=0x26354b,boot=0x211e28;
        if(id%2==1)denim=0x322b38;
        Tube(hip-up*.09f,hip+up*.105f,.195f,.177f,denim,.79f);
        Tube(hip+up*.052f,hip+up*.119f,.192f,.191f,boot,.79f);
        Tube(hip+up*.12f,chest,.181f,.261f,c,.737f);
        Tube(hip+up*.12f+f*.128f,chest+f*.154f,.03f,.111f,cloth,.43f);
        Tube(chest-up*.065f,chest+up*.062f,.256f,.149f,c,.74f);
        Tube(chest,head,.102f,.087f,skin);
        Tube(chest,chest+up*.084f,.159f,.124f,cloth,.92f);
        Tube(chest+f*.17f,b[13],.025f,.044f,0x1b2538,.5f);
        Tube(chest+f*.18f-up*.02f,chest+f*.18f+up*.033f,.036f,.05f,denim);
        Tube(chest-f*.197f-up*.13f,chest-f*.196f-up*.043f,.075f,.076f,0xfbf6e5,.19f);
        Tube(chest-f*.214f-up*.111f,chest-f*.214f-up*.089f,.053f,.053f,denim,.19f);
        V chin=head+front*.032f;
        Oval(chin,neck,.166f,.206f,skin,1.02f);
        Oval(head+neck*.089f-front*.018f,neck,.193f,.162f,hair,1.05f);
        Tube(head+neck*.135f+front*.115f-side*.131f,head+neck*.109f+front*.178f+side*.094f,.058f,.031f,hair);
        if(id%3==1)Oval(head-front*.18f+neck*.165f,neck,.101f,.105f,hair);
        if(id%4==2)Tube(head+neck*.13f+front*.034f,head+neck*.275f-front*.052f,.148f,.061f,hair);
        if(id%3==0)Tube(chin+front*.12f-neck*.095f,chin+front*.125f-neck*.049f,.084f,.08f,hair,.56f);
        Tube(chin+front*.146f-neck*.026f,chin+front*.204f-neck*.048f,.035f,.026f,skin);
        for(int k=0;k<2;k++){
            float s=k*2-1;
            V eye=chin+front*.151f+side*(s*.069f)+neck*.012f;
            Oval(eye,neck,.029f,.022f,0x171625);
            Tube(eye+neck*.024f-side*(s*.037f),eye+neck*.043f+side*(s*.038f),.012f,.018f,hair);
            if(id%2==1)Tube(eye-front*.004f-neck*.035f,eye+neck*.04f,.078f,.078f,0x182637,.27f);
            Oval(head+side*(s*.159f),neck,.038f,.056f,skin);
            V a=b[3+k],elbow=b[5+k],hand=b[7+k],knee=b[9+k],shoe=b[11+k];
            V sleeve=V.Mix(a,elbow,.77f),wrist=V.Mix(elbow,hand,.8f);
            Oval(a,up,.123f,.108f,c);
            Tube(a,sleeve,.118f,.09f,cloth);
            Tube(V.Mix(a,elbow,.58f),sleeve,.106f,.108f,c);
            Tube(sleeve,elbow,.087f,.077f,skin);
            Tube(elbow,hand,.081f,.051f,skin);
            Tube(wrist,V.Mix(elbow,hand,.90f),.065f,.065f,boot);
            Oval(hand,(hand-elbow).Unit,.079f,.102f,skin);
            Tube(hip+side*(s*.112f),knee,.114f,.086f,denim);
            Tube(knee,shoe,.091f,.066f,denim);
            Tube(V.Mix(knee,shoe,.83f),V.Mix(knee,shoe,.96f),.075f,.075f,c);
            Oval(shoe+f*.05f,V.Up,.096f,.078f,boot,1.72f);
            Tube(shoe-V.Up*.069f+f*.05f,shoe-V.Up*.046f+f*.05f,.096f,.102f,0x48434b,1.68f);
        }
        mesh.Clear();mesh.SetVertices(vertices);mesh.SetNormals(normals);mesh.SetColors(paint);mesh.SetTriangles(faces,0);
    }
}
}
