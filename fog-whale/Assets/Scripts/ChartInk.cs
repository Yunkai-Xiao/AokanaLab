using UnityEngine;
using System.Collections.Generic;

public abstract class ChartInk : MonoBehaviour
{
    protected const float W = 1440, H = 810;
    protected static readonly Color Ink = C("#1B363C"), Jade = C("#35645F"), Red = C("#A1432D"), Paper = C("#F1E7CA"), Gold = C("#D6B36C"), Muted = C("#58645A"), Pale = C("#FBF2D9"), Rule = C("#ADAC91");
    protected static Color C(string hex) { ColorUtility.TryParseHtmlString(hex, out var c); return c; }
    protected static Color Fade(Color c,float alpha) { c.a=alpha; return c; }
    protected Vector2 pointer;
    protected float scale;
    protected Font serif, sans;
    readonly Dictionary<string,Texture2D> plates = new Dictionary<string,Texture2D>();
    readonly Dictionary<(Font,int,TextAnchor,bool),GUIStyle> styles = new Dictionary<(Font,int,TextAnchor,bool),GUIStyle>();
    protected void SetupInk(bool loadPlates=true)
    {
        serif=Resources.Load<Font>("Type/FieldSerif"); sans=Resources.Load<Font>("Type/FieldSans");
        if(loadPlates)foreach(var asset in Resources.LoadAll<Texture2D>("Art")) plates[asset.name]=asset;
    }
    protected void BeginSheet()
    {
        GUI.matrix=Matrix4x4.identity;
        scale=Mathf.Min(Screen.width/W, Screen.height/H);
        var offset=new Vector2((Screen.width-W*scale)/2,(Screen.height-H*scale)/2);
        pointer=(Event.current.mousePosition-offset)/scale;
        GUI.matrix=Matrix4x4.TRS(offset,Quaternion.identity,new Vector3(scale,scale,1));
    }
    protected static Rect R(float x,float y,float width,float height) => new Rect(x,y,width,height);
    protected void Block(Rect r,Color c)
    {
        GUI.color=c;GUI.DrawTexture(r,Texture2D.whiteTexture);GUI.color=Color.white;
    }
    protected void Frame(Rect r,Color c,float w=1)
    {
        Block(R(r.x,r.y,r.width,w),c);Block(R(r.x,r.yMax-w,r.width,w),c);
        Block(R(r.x,r.y,w,r.height),c);Block(R(r.xMax-w,r.y,w,r.height),c);
    }
    protected void Stroke(float x,float y,float x2,float y2,Color c,float width=1)
    {
        var d=new Vector2(x2-x,y2-y); var saved=GUI.matrix;
        GUI.matrix=saved*Matrix4x4.TRS(new Vector3(x,y,0),Quaternion.Euler(0,0,Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg),Vector3.one);
        Block(R(0,-width*.5f,d.magnitude,width),c); GUI.matrix=saved;
    }
    protected void Ring(Vector2 p,float radius,Color c,float weight=1,int n=40)
    {
        Vector2 prev=p+Vector2.right*radius;
        for(int j=1;j<=n;j++){float t=j*2*Mathf.PI/n;var next=p+new Vector2(Mathf.Cos(t),Mathf.Sin(t))*radius;Stroke(prev.x,prev.y,next.x,next.y,c,weight);prev=next;}
    }
    protected void Type(Rect r,string s,int size,Color color,bool book=false,TextAnchor anchor=TextAnchor.MiddleLeft,bool wrap=false)
    {
        Font font=book?serif:sans;
        var key=(font,size,anchor,wrap);
        if(!styles.TryGetValue(key,out var style)) {
            style=new GUIStyle{font=font,fontSize=size,alignment=anchor,wordWrap=wrap,clipping=TextClipping.Clip,richText=false};
            styles[key]=style;
        }
        style.normal.textColor=color;
        GUI.Label(r,s,style);
    }
    protected void Picture(Rect r,string name,ScaleMode mode=ScaleMode.ScaleToFit, float alpha=1)
    {
        if(!plates.TryGetValue(name,out var tex)) return;
        GUI.color=new Color(1,1,1,alpha);GUI.DrawTexture(r,tex,mode,true);GUI.color=Color.white;
    }
    protected bool Hit(Rect r,int mouse=0)
    {
        var e=Event.current;
        if(e.type!=EventType.MouseUp || e.button!=mouse || !r.Contains(pointer))return false;
        e.Use();return true;
    }
    protected bool PaperButton(Rect r,string label,bool dark=true)
    {
        var hot=r.Contains(pointer);
        var bg=dark?(hot?Jade:Ink):(hot?Pale:Paper);
        Block(R(r.x+3,r.y+4,r.width,r.height),Fade(Ink,.21f));Block(r,bg);Frame(r,Ink);
        Type(R(r.x+16,r.y,r.width-42,r.height),label,20,dark?Pale:Ink,true);
        var col=dark?Gold:Red; float x=r.xMax-23, y=r.center.y;
        Stroke(x-8,y,x+4,y,col,2);Stroke(x-1,y-5,x+4,y,col,2);Stroke(x-1,y+5,x+4,y,col,2);
        return Hit(r);
    }
    protected void PaperSheet()
    {
        Block(R(0,0,W,H),Paper);
        if(plates.TryGetValue("Tooth",out var grain)){GUI.color=Color.white;GUI.DrawTextureWithTexCoords(R(0,0,W,H),grain,R(0,0,W/256,H/256));}
    }
}
