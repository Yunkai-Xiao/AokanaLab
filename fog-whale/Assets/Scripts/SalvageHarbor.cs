using System;
using System.Collections.Generic;
using UnityEngine;

public sealed partial class SalvageHarbor : MonoBehaviour
{
    const int Layer=29;
    const float Deck=1.16f, Shelf=.75f, CargoZ=-.19f;
    static readonly float[] Lanes={-3.72f,-1.86f,0,1.86f,3.72f};
    readonly List<Mesh> meshes=new List<Mesh>();
    readonly List<Camera> sleepingCameras=new List<Camera>();
    readonly List<GameObject>[] loads={new List<GameObject>(),new List<GameObject>(),new List<GameObject>(),new List<GameObject>(),new List<GameObject>()};
    readonly Dictionary<int,Texture2D> portraits=new Dictionary<int,Texture2D>();
    readonly Mesh[] goods=new Mesh[10];
    GameObject world,hook,hookBlock,sling,previewGoods,slider,ballast,flag,birdFlock,pier,waterTrails,puff,splash;
    Transform ship;
    Camera lens;
    Material pigment,flat;
    Mesh waterMesh;
    Vector3[] waterBasis,waterEdit;
    float nextWave,heel,angle,spinSpeed,oscillation,dockStart=-1,sinkStart=-1,impactTime=-20;
    int sinkSide=1,offered=-1,previewSlot=-1,ballastSlot=2,wind;
    int previousW,previousH,stackCount;
    bool shown;
    struct Falling {public Transform thing;public float start;public Vector3 begin,goal;}
    readonly List<Falling> falling=new List<Falling>();

    public static int CargoKind(string id)
    {
        switch(id) {
            case "cup":return 1;
            case "watch":return 2;
            case "bell":return 3;
            case "compass":return 4;
            case "towPouch":case "coin":return 5;
            case "anchor":return 6;
            case "relicCase":case "chest":return 7;
            case "vase":return 8;
            case "crab":return 9;
            default:return 0;
        }
    }

    public void Show()
    {
        if(shown)return;
        if(world==null)BuildWorld();
        sleepingCameras.Clear();
        foreach(var c in Camera.allCameras)
            if(c!=lens && c.enabled && c.targetTexture==null){sleepingCameras.Add(c);c.enabled=false;}
        world.SetActive(true); shown=true;
        SizeCamera();
    }
    public void Hide()
    {
        if(!shown)return;
        shown=false;
        if(world!=null)world.SetActive(false);
        foreach(var c in sleepingCameras) if(c!=null)c.enabled=true;
        sleepingCameras.Clear();
    }
    void OnDisable(){Hide();}
    void OnDestroy()
    {
        Hide();
        foreach(var p in portraits.Values)if(p!=null)Destroy(p);
        foreach(var m in meshes)if(m!=null)Destroy(m);
        if(pigment!=null)Destroy(pigment);
        if(flat!=null)Destroy(flat);
        if(world!=null)Destroy(world);
    }

    GameObject Group(string name, Transform parent)
    {
        var g=new GameObject(name){layer=Layer};
        if(parent!=null)g.transform.SetParent(parent,false);
        return g;
    }
    Mesh Store(string label, HarborCraft shape)
    {
        var m=shape.Mesh(label);meshes.Add(m);return m;
    }
    GameObject Place(string name,Mesh mesh,Transform parent,Material surface=null)
    {
        var go=Group(name,parent);
        go.AddComponent<MeshFilter>().sharedMesh=mesh;
        var r=go.AddComponent<MeshRenderer>();
        r.sharedMaterial=surface!=null?surface:pigment;
        r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        r.receiveShadows=false;return go;
    }
    GameObject Finish(string name,HarborCraft form,Transform parent,Material surface=null)
        =>Place(name,Store(name,form),parent,surface);
    static Vector3 P(float x,float y,float z)=>new Vector3(x,y,z);
    static Color32 C(string hex)=>HarborCraft.Ink(hex);

    void BuildWorld()
    {
        world=Group("Tern Inlet | harbor",null);
        world.SetActive(false);
        var shader=Resources.Load<Shader>("Salvage/HarborPaint");
        pigment=new Material(shader){name="Painted wood and enamel"};
        flat=new Material(shader){name="Sky, water and atmospheric silhouettes"};
        flat.SetFloat("_Unlit",1);
        lens=Group("Diorama camera",world.transform).AddComponent<Camera>();
        lens.orthographic=true;lens.clearFlags=CameraClearFlags.SolidColor;
        lens.backgroundColor=C("EEE2C2"); lens.cullingMask=1<<Layer;lens.nearClipPlane=.1f;lens.farClipPlane=100;
        lens.allowHDR=false;lens.allowMSAA=true;
        lens.transform.localPosition=P(.74f,5.83f,-18);
        lens.transform.LookAt(P(0,2.23f,0));
        ship=Group("Tern | salvage lighter",world.transform).transform;
        for(int i=0;i<goods.Length;i++)goods[i]=Store("Salvage "+i,BuildGood(i));
        BuildBay();BuildShip();
    }

    void SizeCamera()
    {
        previousW=Screen.width;previousH=Screen.height;
        // The quay and boat are visible above the printed 535/810-high counter.
        lens.rect=new Rect(0,.338f,1,.662f);
        float aspect=Screen.width/(Screen.height*.662f);
        lens.orthographicSize=Mathf.Max(3.76f,8.5f/aspect);
    }
    Vector3 CargoPosition(int slot,int layer)=>P(Lanes[slot],Deck+.04f+layer*Shelf,CargoZ);
    public float GetSlotScreenX(int slot)
    {
        if(lens==null || slot<0||slot>4)return -1;
        return lens.WorldToScreenPoint(ship.TransformPoint(CargoPosition(slot,0))).x;
    }
    public int ScreenToSlot(Vector2 point)
    {
        if(!shown || sinkStart>=0 || !lens.pixelRect.Contains(point))return -1;
        int closest=0; float best=float.MaxValue;
        for(int i=0;i<5;i++){
            float delta=Mathf.Abs(point.x-GetSlotScreenX(i));
            if(delta<best){best=delta;closest=i;}
        }
        if(best>Mathf.Abs(GetSlotScreenX(1)-GetSlotScreenX(0))*.53f)return -1;
        var deckPixel=lens.WorldToScreenPoint(ship.TransformPoint(CargoPosition(closest,0)));
        float unit=lens.pixelHeight/(2*lens.orthographicSize);
        if(point.y<deckPixel.y-1.4f*unit || point.y>deckPixel.y+2.7f*unit)return -1;
        return closest;
    }

    public void ResetBoat()
    {
        if(world==null)BuildWorld();
        foreach(var list in loads){foreach(var go in list)if(go!=null)Destroy(go);list.Clear();}
        falling.Clear();heel=0;angle=0;spinSpeed=0;oscillation=0;stackCount=0;dockStart=-1;sinkStart=-1;
        impactTime=-20;ballastSlot=2;wind=0;ship.localPosition=Vector3.zero;ship.localRotation=Quaternion.identity;
        pier.transform.localPosition=P(8,0,0);ballast.transform.localPosition=P(Lanes[2],0,0);
        splash.SetActive(false);
        Preview(-1,-1);
    }
    public void SetCargo(int[] counts,float heelDegrees)
    {
        if(world==null)BuildWorld();
        heel=Mathf.Clamp(heelDegrees,-27,27);
        stackCount=0;
        for(int i=0;i<5;i++){
            int count=counts!=null&&counts.Length>i?Mathf.Clamp(counts[i],0,4):0;
            stackCount+=count;
            while(loads[i].Count<count)AddItem(i,7,false);
            while(loads[i].Count>count){
                int n=loads[i].Count-1;var go=loads[i][n];loads[i].RemoveAt(n);
                go.SetActive(false);Destroy(go);
            }
        }
    }
    public void SetBallast(int lane,int windDirection)
    {
        ballastSlot=Mathf.Clamp(lane,0,4);wind=windDirection;
    }
    public void Drop(int slot,string id)=>Drop(slot,CargoKind(id));
    public void Drop(int slot,int kind)
    {
        if(slot<0||slot>4)return;
        if(world==null)BuildWorld();
        AddItem(slot,Mathf.Clamp(kind,0,goods.Length-1),true);
        Preview(-1,-1);
    }
    void AddItem(int slot,int kind,bool animate)
    {
        int layer=loads[slot].Count;var target=CargoPosition(slot,layer);
        var g=Place("Recovered cargo",goods[kind],ship);
        loads[slot].Add(g);
        g.transform.localPosition=target;
        g.transform.localRotation=Quaternion.Euler(0,((slot+layer)%3-1)*9f,0);
        if(animate){
            Vector3 begin=target+Vector3.up*1.16f;
            if(previewGoods.activeSelf && previewSlot==slot)begin=ship.InverseTransformPoint(previewGoods.transform.position);
            g.transform.localPosition=begin;
            falling.Add(new Falling{thing=g.transform,start=Time.unscaledTime,begin=begin,goal=target});
            impactTime=Time.unscaledTime+.39f; oscillation=Mathf.Lerp(1f,-1f,slot/4f)*2.8f;
        }
    }
    public void Preview(int slot,string id)=>Preview(slot,CargoKind(id));
    public void Preview(int slot,int kind)
    {
        if(world==null)BuildWorld();
        if(slot==previewSlot&&kind==offered)return;
        previewSlot=slot;offered=kind;
        bool active=slot>=0&&slot<5 && kind>=0 && sinkStart<0&&dockStart<0;
        previewGoods.SetActive(active);
        sling.SetActive(active);
        if(active)previewGoods.GetComponent<MeshFilter>().sharedMesh=goods[Mathf.Clamp(kind,0,goods.Length-1)];
    }
    public void Capsize(int side)
    {
        if(world==null)BuildWorld();
        if(sinkStart>=0)return;
        sinkSide=side<0?-1:1;sinkStart=Time.unscaledTime;Preview(-1,-1);
    }
    public void Dock()
    {
        if(world==null)BuildWorld();
        if(dockStart>=0)return;
        dockStart=Time.unscaledTime;Preview(-1,-1);
    }

    void Update()
    {
        if(!shown)return;
        if(Screen.width!=previousW || Screen.height!=previousH)SizeCamera();
        float t=Time.unscaledTime,dt=Mathf.Min(Time.unscaledDeltaTime,.08f);
        float dock=dockStart<0?0:Mathf.SmoothStep(0,1,Mathf.Clamp01((t-dockStart)/1.8f));
        float sink=sinkStart<0?0:Mathf.SmoothStep(0,1,Mathf.Clamp01((t-sinkStart)/1.7f));
        angle=Mathf.SmoothDamp(angle,-heel,ref spinSpeed,.30f,75,dt);
        float impact=t-impactTime;
        float bounce=impact>=0?Mathf.Sin(impact*13)*Mathf.Exp(-impact*3.5f):0;
        float wave=Mathf.Sin(t*1.3f)*.59f+Mathf.Sin(t*.76f)*.19f;
        float rot=Mathf.Lerp(angle+(wave+bounce*oscillation)*(1-dock*.7f),-sinkSide*39f,sink);
        ship.localRotation=Quaternion.Euler(Mathf.Sin(t*1.04f)*.6f,0,rot);
        ship.localPosition=P(dock*.75f,-.02f*stackCount+Mathf.Sin(t*1.36f)*.039f-bounce*.065f-sink*.73f,dock*.09f);
        pier.transform.localPosition=P(Mathf.Lerp(8,0,dock),0,0);
        ballast.transform.localPosition=Vector3.Lerp(ballast.transform.localPosition,P(Lanes[ballastSlot],0,0),1-Mathf.Exp(-dt*9));
        flag.transform.localRotation=Quaternion.Euler(0,wind<0?180:0,Mathf.Sin(t*3.4f)*3);
        float lift=previewSlot>=0?CargoPosition(previewSlot,loads[previewSlot].Count).y+.73f:2.28f;
        Vector3 carriage=P(previewSlot>=0?Lanes[previewSlot]:-.62f,4.02f,.32f);
        slider.transform.localPosition=Vector3.Lerp(slider.transform.localPosition,carriage,1-Mathf.Exp(-dt*10));
        var v=slider.transform.localPosition;
        float yHook=lift+.65f+Mathf.Sin(t*1.6f)*.025f;
        const float blockHeight=3.92f;
        float length=Mathf.Max(.11f,blockHeight-yHook);
        hook.transform.localPosition=P(v.x,blockHeight-length*.5f,.24f);hook.transform.localScale=P(1,length,1);
        hookBlock.transform.localPosition=P(v.x,blockHeight-length,.24f);
        sling.transform.localPosition=P(v.x,lift,.24f);
        previewGoods.transform.localPosition=P(v.x,lift,.24f);
        previewGoods.transform.localRotation=Quaternion.Euler(0,Mathf.Sin(t*1.2f)*4,.9f*Mathf.Sin(t*1.7f));
        for(int i=falling.Count-1;i>=0;i--){
            var f=falling[i];if(f.thing==null || !f.thing.gameObject.activeSelf){falling.RemoveAt(i);continue;}
            float a=Mathf.Clamp01((t-f.start)/.40f);f.thing.localPosition=Vector3.Lerp(f.begin,f.goal,a*a);
            if(a>=1)falling.RemoveAt(i);
        }
        waterTrails.transform.localPosition=P(Mathf.Sin(t*.42f)*.21f,Mathf.Sin(t*.97f)*.022f,0);
        birdFlock.transform.localPosition=P(Mathf.Sin(t*.09f)*1.5f,Mathf.Sin(t*.35f)*.12f,0);
        puff.transform.localPosition=P(-.14f*Mathf.Sin(t*.6f),.08f*Mathf.Sin(t*1.2f),0);
        if(sinkStart>=0){
            float spray=Mathf.Clamp01((t-sinkStart-.32f)/1.22f);
            splash.SetActive(spray>0 && spray<1);
            float reach=Mathf.Sin(Mathf.PI*spray);
            splash.transform.localScale=P(sinkSide*(.4f+spray*.65f),.1f+reach*.93f,.6f+.5f*spray);
            splash.transform.localPosition=P(sinkSide*3.7f,.04f,0);
        }
        if(t>=nextWave) {AnimateWater(t);nextWave=t+.085f;}
    }

    public Texture CargoPortrait(string id)
    {
        if(world==null)BuildWorld();
        int k=CargoKind(id);
        if(portraits.TryGetValue(k,out var existing))return existing;
        var studio=Group("Cargo photograph",null);studio.transform.position=P(140,60,0);
        var subject=Place(id,goods[k],studio.transform);
        subject.transform.localRotation=Quaternion.Euler(0,-17,0);
        var cc=Group("Portrait camera",studio.transform).AddComponent<Camera>();
        cc.enabled=false;cc.orthographic=true;cc.orthographicSize=.51f;cc.aspect=1.35f;
        cc.nearClipPlane=.02f;cc.farClipPlane=6;cc.clearFlags=CameraClearFlags.SolidColor;cc.backgroundColor=Color.clear;
        cc.allowHDR=false;cc.cullingMask=1<<Layer;
        cc.transform.localPosition=P(.34f,.87f,-2.6f);cc.transform.LookAt(studio.transform.position+Vector3.up*.34f);
        var target=RenderTexture.GetTemporary(300,222,16,RenderTextureFormat.ARGB32);
        var previous=RenderTexture.active;
        cc.targetTexture=target;cc.Render();RenderTexture.active=target;
        var tex=new Texture2D(300,222,TextureFormat.RGBA32,false){name=id+" cargo plate",filterMode=FilterMode.Bilinear};
        tex.ReadPixels(new Rect(0,0,300,222),0,0);tex.Apply(false,true);
        cc.targetTexture=null;RenderTexture.active=previous;RenderTexture.ReleaseTemporary(target);studio.SetActive(false);Destroy(studio);
        portraits.Add(k,tex);return tex;
    }
}
