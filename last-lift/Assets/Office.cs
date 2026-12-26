using UnityEngine;
namespace LastLift {
public sealed class Office {
    public readonly Camera Lens;
    readonly GameObject[] doors=new GameObject[2];
    readonly Tailor[] staff=new Tailor[8],echoes=new Tailor[8];
    readonly Transform[] shade=new Transform[8],mirror=new Transform[8];
    readonly Material[] skin=new Material[3];
    readonly Mesh quad;
    readonly Shader surface;
    readonly Vector3 center;
    const float Eye=9.6f,Standoff=14.4f,Pixels=88f,Sill=460,Height=4.29f;
    readonly Material[] reflection=new Material[8];
    readonly Material light;
    static Vector3 W(V p){return Tailor.W(p);}
    Material Surface(Texture tex,Color tint,int queue){
        Material m=new Material(surface);m.mainTexture=tex;m.color=tint;m.renderQueue=queue;return m;
    }
    GameObject Panel(Material m,Vector3 p,Quaternion q,float w,float h){
        GameObject go=new GameObject("Lobby",typeof(MeshFilter),typeof(MeshRenderer));
        go.GetComponent<MeshFilter>().sharedMesh=quad;go.GetComponent<MeshRenderer>().sharedMaterial=m;
        go.transform.SetPositionAndRotation(p,q);go.transform.localScale=new Vector3(w,h,1);
        return go;
    }
    public Office(Camera cam){
        Lens=cam;cam.orthographic=false;
        cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=new Color(.015f,.025f,.04f);
        // Off-axis perspective keeps the door posts vertical and the sill aligned with the lobby.
        center=new Vector3(0,Eye,-Standoff);
        cam.transform.SetPositionAndRotation(center,Quaternion.identity);
        float angle=2*Mathf.Rad2Deg*Mathf.Atan(405/(Standoff*Pixels));
        var perspective=Matrix4x4.Perspective(angle,16f/9,.12f,75);
        perspective.m12=(Sill-Pixels*Eye-405)/405;
        cam.projectionMatrix=perspective;
        quad=new Mesh();
        quad.vertices=new[]{new Vector3(-.5f,-.5f),new Vector3(.5f,-.5f),new Vector3(.5f,.5f),new Vector3(-.5f,.5f)};
        quad.uv=new[]{new Vector2(0,0),new Vector2(1,0),new Vector2(1,1),new Vector2(0,1)};
        quad.triangles=new[]{0,1,2,0,2,3};
        surface=Resources.Load<Shader>("Surface");
        BuildRoom();
        Texture2D metal=new Texture2D(256,256,TextureFormat.RGBA32,false);
        System.Random r=new System.Random(17);
        for(int x=0;x<256;x++)for(int y=0;y<256;y++){
            float a=x/256f,v=.21f+.21f*Mathf.Sin(a*3.14f)+.09f*Mathf.Sin(a*17)+.05f*(float)r.NextDouble();
            v+=.23f*Mathf.Exp(-Mathf.Pow((a-.28f)*15,2))+.18f*y/255f;
            if(x<4||x>252)v=.105f;
            if(x==7||x==248||y==12||y==241)v=.89f;
            if(y>116&&y<123)v=(x+y)%36<18?.24f:.8f;
            metal.SetPixel(x,y,new Color(v,v*.71f,v*.43f));
        }
        metal.Apply();metal.wrapMode=TextureWrapMode.Clamp;
        for(int i=0;i<2;i++)doors[i]=Panel(Finish(metal,4),Vector3.zero,Quaternion.identity,Match.HalfCab,Height);
        var blob=new Texture2D(64,64,TextureFormat.RGBA32,false);
        for(int x=0;x<64;x++)for(int y=0;y<64;y++){
            float f=Mathf.Clamp01(1-new Vector2(x-31.5f,y-31.5f).sqrMagnitude/992);
            blob.SetPixel(x,y,new Color(1,1,1,f*f));
        }
        blob.Apply();
        for(int i=0;i<3;i++){
            skin[i]=new Material(Resources.Load<Shader>("Lift"));
            skin[i].SetFloat("_Echo",i);
            skin[i].renderQueue=i==0?2000:2600;
        }
        var dark=Surface(blob,new Color(.02f,.01f,.024f,.81f),1700);
        light=Surface(Texture2D.whiteTexture,new Color(.34f,1,.84f,.95f),1701);
        Panel(light,new Vector3(0,.01f,.025f),Quaternion.Euler(90,0,0),Match.HalfCab*2,.065f);
        for(int i=0;i<8;i++){
            staff[i]=new Tailor(i,skin[0]);echoes[i]=new Tailor(i,skin[1]);
            shade[i]=Panel(dark,Vector3.zero,Quaternion.Euler(90,0,0),1.6f,.97f).transform;
            Color c=Tailor.Tint(Tailor.Colours[i]);c.a=.27f;
            reflection[i]=Surface(blob,c,1650);
            mirror[i]=Panel(reflection[i],Vector3.zero,Quaternion.Euler(90,0,0),.98f,2.48f).transform;
        }
    }
    Material Finish(Texture tex,int part){
        Material m=new Material(Resources.Load<Shader>("Cabin"));m.mainTexture=tex;
        m.SetFloat("_Part",part);m.renderQueue=1100+part;return m;
    }
    void BuildRoom(){
        const float width=Match.HalfCab,depth=Match.Depth;
        var art=Resources.Load<Texture2D>("Lobby");
        // The backdrop starts behind the playable, depth-tested car. Align the
        // painted jambs at the door plane and leave the floor clear of the old sill.
        float scale=2*width/.311f;
        float y=2*(.483f-.5f)*scale*9/16-Eye;
        Panel(Surface(art,Color.white,1000),new Vector3(0,y,Standoff),Quaternion.identity,2*scale,2*scale*9/16);
        Panel(Finish(art,0),new Vector3(0,0,depth*.5f),Quaternion.Euler(90,0,0),2*width,depth);
        float back=Eye-(Eye-Height)*(1+depth/Standoff);
        Panel(Finish(art,1),new Vector3(0,back*.5f,depth),Quaternion.identity,width*2,back);
        var wall=Finish(art,2);
        foreach(int sign in new[]{-1,1}){
            Mesh face=new Mesh();
            float x=width*sign;
            face.vertices=new[]{new Vector3(x,0,0),new Vector3(x,0,depth),new Vector3(x,back,depth),new Vector3(x,Height,0)};
            face.uv=quad.uv;face.triangles=quad.triangles;
            var obj=new GameObject("Cabin return",typeof(MeshFilter),typeof(MeshRenderer));
            obj.GetComponent<MeshFilter>().sharedMesh=face;
            obj.GetComponent<MeshRenderer>().sharedMaterial=wall;
        }
        Panel(Finish(art,3),new Vector3(0,Height+.475f,-.015f),Quaternion.identity,width*2+.13f,.96f);
    }
    public void Layout(){
        float a=Screen.width/(float)Screen.height;
        float w=Mathf.Min(1,16f/9/a),h=Mathf.Min(1,a*9/16);
        Lens.rect=new Rect((1-w)/2,(1-h)/2,w,h);
    }
    public void Draw(Match m,bool menu,float shake,int players){
        Layout();
        float gap=menu?1:m.Door;
        light.color=gap<.5f?new Color(1,.18f,.03f):new Color(.29f,1,.84f);
        Lens.transform.position=center+new Vector3(Mathf.Sin(Time.time*122),Mathf.Cos(Time.time*104),0)*shake*.029f;
        for(int i=0;i<2;i++){
            float width=(1-gap)*Match.HalfCab;
            doors[i].SetActive(width>.01f);
            doors[i].transform.position=new Vector3((i*2-1)*(Match.HalfCab-width*.5f),Height*.5f,0);
            doors[i].transform.localScale=new Vector3(width,Height,1);
        }
        for(int i=0;i<8;i++){
            bool visible=i<m.A.Length;
            shade[i].gameObject.SetActive(visible);mirror[i].gameObject.SetActive(visible);
            if(!visible)staff[i].Obj.SetActive(false);
            else{
                Pawn p=m.A[i];V[] bones=p.Rig.B;
                staff[i].Fit(bones,p.Face);
                V foot=p.Down>0?V.Mix(bones[0],bones[1],.45f).Flat:p.P.Flat;
                shade[i].position=W(foot)+Vector3.up*.014f;
                shade[i].localScale=new Vector3(p.Down>0?2.4f:1.44f,.96f,1);
                mirror[i].position=W(foot+new V(0,.008f,.61f));
            }
            if(!visible||m.Past==null||m.T==0||m.T>=Match.End)echoes[i].Obj.SetActive(false);
            else{
                var g=m.Ghost(i);
                echoes[i].Obj.GetComponent<MeshRenderer>().sharedMaterial=skin[i<players?2:1];
                echoes[i].Fit(g.Bones,g.Face);
            }
        }
    }
}
}
