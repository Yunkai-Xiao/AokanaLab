using System;
using UnityEngine;
using Afterimage;
using ScreenCanvas=Afterimage.Canvas;

public sealed class VaultTable : MonoBehaviour {
    Session table;
    ScreenLayer layer;
    AudioSource sound;
    AudioClip[] clicks;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot(){
        if(FindAnyObjectByType<VaultTable>()==null){
            var go=Camera.main!=null?Camera.main.gameObject:new GameObject("Afterimage",typeof(Camera),typeof(AudioListener));
            go.AddComponent<VaultTable>();
        }
    }
    void Awake(){
        Application.targetFrameRate=60;
        Camera cam=GetComponent<Camera>();
        if(cam!=null){cam.clearFlags=CameraClearFlags.SolidColor;cam.backgroundColor=Color.black;}
        layer=new ScreenLayer();
        table=new Session(Environment.TickCount);
        sound=gameObject.AddComponent<AudioSource>();
        clicks=new AudioClip[4];
        int[] tones={145,525,395,785};
        for(int k=0;k<4;k++){
            float[] samples=new float[k==3?13700:5300];
            for(int i=0;i<samples.Length;i++){
                float t=i/44100f;
                samples[i]=.17f*Mathf.Sin(2*Mathf.PI*tones[k]*t)*Mathf.Exp(-24*t);
            }
            clicks[k]=AudioClip.Create("vault"+k,samples.Length,1,44100,false);
            clicks[k].SetData(samples,0);
        }
        table.Beep=k=>sound.PlayOneShot(clicks[k]);
    }
    void Update(){table.Tick(Time.unscaledTime);}
    void OnGUI(){
        Event e=Event.current;
        if(e.type==EventType.KeyDown){
            int key=(int)e.keyCode-(int)KeyCode.Alpha0;
            table.Key(key>=0&&key<=9?key.ToString():e.keyCode.ToString(),Time.unscaledTime);
            e.Use();return;
        }
        bool click=e.type==EventType.MouseDown&&e.button==0;
        if(e.type!=EventType.Repaint&&!click)return;
        float s=Mathf.Min(Screen.width/1440f,Screen.height/810f);
        if(s<=0)return;
        Vector2 offset=new Vector2((Screen.width-1440*s)*.5f,(Screen.height-810*s)*.5f);
        Vector2 m=(e.mousePosition-offset)/s;
        var matrix=GUI.matrix;
        GUI.matrix=Matrix4x4.TRS(offset,Quaternion.identity,new Vector3(s,s,1));
        GUI.BeginGroup(new Rect(0,0,1440,810));
        table.Draw(layer,Time.unscaledTime,m.x,m.y,click);
        GUI.EndGroup();GUI.matrix=matrix;
        if(click)e.Use();
    }
    sealed class ScreenLayer : ScreenCanvas {
        readonly Texture2D art=Resources.Load<Texture2D>("Vault");
        readonly Font font=Font.CreateDynamicFontFromOSFont(new[]{"Microsoft YaHei","Microsoft YaHei UI","SimHei","Arial"},24);
        GUIStyle label;
        static Color RGB(int c,float a=1){
            return new Color((c>>16)/255f,((c>>8)&255)/255f,(c&255)/255f,a);
        }
        public override void Image(float x,float y,float w,float h){
            GUI.DrawTexture(new Rect(x,y,w,h),art,ScaleMode.ScaleAndCrop);
        }
        public override void Box(float x,float y,float w,float h,int col,float a){
            GUI.color=RGB(col,a);
            GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=Color.white;
        }
        public override void Line(float x,float y,float u,float v,float w,int col,float a){
            var saved=GUI.matrix;
            GUIUtility.RotateAroundPivot(Mathf.Atan2(v-y,u-x)*Mathf.Rad2Deg,new Vector2(x,y));
            Box(x,y-w*.5f,Vector2.Distance(new Vector2(x,y),new Vector2(u,v)),w,col,a);
            GUI.matrix=saved;
        }
        public override void Text(string text,float x,float y,float w,float h,int size,int col,int align,bool bold){
            if(label==null)label=new GUIStyle{font=font,wordWrap=false,richText=false};
            label.fontSize=size;label.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;
            label.alignment=align==1?TextAnchor.MiddleCenter:align==2?TextAnchor.MiddleRight:TextAnchor.MiddleLeft;
            label.normal.textColor=RGB(col);
            GUI.Label(new Rect(x,y,w,h),text,label);
        }
    }
}
